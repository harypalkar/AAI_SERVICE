using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

[Serializable]
[DesignerCategory("code")]
[HelpKeyword("vs.data.DataSet")]
[XmlRoot("RegDataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
[ToolboxItem(true)]
public class RegDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void PvRegRowChangeEventHandler(object sender, PvRegRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void J_RegRowChangeEventHandler(object sender, J_RegRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void IRRowChangeEventHandler(object sender, IRRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void InvestRowChangeEventHandler(object sender, InvestRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class PvRegDataTable : TypedTableBase<PvRegRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnC1;

		private DataColumn columnC2;

		private DataColumn columnC3;

		private DataColumn columnC4;

		private DataColumn columnC5;

		private DataColumn columnC6;

		private DataColumn columnC7;

		private DataColumn columnC8;

		private DataColumn columnC9;

		private DataColumn columnC10;

		private DataColumn columnC11;

		private DataColumn columnC12;

		private DataColumn columnC13;

		private DataColumn columnC14;

		private DataColumn columnC15;

		private DataColumn columnC16;

		private DataColumn columnC17;

		private DataColumn columnC18;

		private DataColumn columnC19;

		private DataColumn columnC20;

		private DataColumn columnC21;

		private DataColumn columnC22;

		private DataColumn columnC23;

		private DataColumn columnC24;

		private DataColumn columnC25;

		private DataColumn columnC26;

		private DataColumn columnC27;

		private DataColumn columnC28;

		private DataColumn columnC29;

		private DataColumn columnC30;

		private DataColumn columnC31;

		private DataColumn columnC32;

		private DataColumn columnC33;

		private DataColumn columnC34;

		private DataColumn columnC35;

		private DataColumn columnC36;

		private DataColumn columnC37;

		private DataColumn columnC38;

		private DataColumn columnC39;

		private DataColumn columnC40;

		private DataColumn columnC41;

		private DataColumn columnH1;

		private DataColumn columnH2;

		private DataColumn columnH3;

		private DataColumn columnH4;

		private DataColumn columnH5;

		private DataColumn columnH6;

		private DataColumn columnH7;

		private DataColumn columnH8;

		private DataColumn columnH9;

		private DataColumn columnH10;

		private DataColumn columnH11;

		private DataColumn columnH12;

		private DataColumn columnH13;

		private DataColumn columnH14;

		private DataColumn columnH15;

		private DataColumn columnH16;

		private DataColumn columnH17;

		private DataColumn columnH18;

		private DataColumn columnH19;

		private DataColumn columnH20;

		private DataColumn columnH21;

		private DataColumn columnH22;

		private DataColumn columnH23;

		private DataColumn columnH24;

		private DataColumn columnH25;

		private DataColumn columnC60;

		private DataColumn columnC61;

		private DataColumn columnC62;

		private DataColumn columnC63;

		private DataColumn columnC64;

		private DataColumn columnC65;

		private DataColumn columnC66;

		private DataColumn columnC67;

		private DataColumn columnC68;

		private DataColumn columnC69;

		private DataColumn columnC70;

		private DataColumn columnC71;

		private DataColumn columnC72;

		private DataColumn columnC73;

		private DataColumn columnC74;

		private DataColumn columnC42;

		private DataColumn columnC43;

		private DataColumn columnK1;

		private DataColumn columnK2;

		private DataColumn columnK3;

		private DataColumn columnK4;

		private DataColumn columnK5;

		private DataColumn columnK6;

		private DataColumn columnK7;

		private DataColumn columnK8;

		private DataColumn columnK9;

		private DataColumn columnK10;

		private DataColumn columnK11;

		private DataColumn columnK12;

		private DataColumn columnK13;

		private DataColumn columnK14;

		private DataColumn columnK15;

		private DataColumn columnK16;

		private DataColumn columnK17;

		private DataColumn columnK18;

		private DataColumn columnK19;

		private DataColumn columnK20;

		private DataColumn columnK21;

		private DataColumn columnK22;

		private DataColumn columnK23;

		private DataColumn columnK24;

		private DataColumn columnK25;

		private DataColumn columnK26;

		private DataColumn columnK27;

		private DataColumn columnK28;

		private DataColumn columnK29;

		private DataColumn columnK30;

		private DataColumn columnK31;

		private DataColumn columnK32;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C1Column => columnC1;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C2Column => columnC2;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C3Column => columnC3;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C4Column => columnC4;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C5Column => columnC5;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C6Column => columnC6;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C7Column => columnC7;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C8Column => columnC8;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C9Column => columnC9;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C10Column => columnC10;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C11Column => columnC11;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C12Column => columnC12;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C13Column => columnC13;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C14Column => columnC14;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C15Column => columnC15;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C16Column => columnC16;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C17Column => columnC17;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C18Column => columnC18;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C19Column => columnC19;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C20Column => columnC20;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C21Column => columnC21;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C22Column => columnC22;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C23Column => columnC23;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C24Column => columnC24;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C25Column => columnC25;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C26Column => columnC26;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C27Column => columnC27;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C28Column => columnC28;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C29Column => columnC29;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C30Column => columnC30;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C31Column => columnC31;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C32Column => columnC32;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C33Column => columnC33;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C34Column => columnC34;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C35Column => columnC35;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C36Column => columnC36;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C37Column => columnC37;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C38Column => columnC38;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C39Column => columnC39;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C40Column => columnC40;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C41Column => columnC41;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn H1Column => columnH1;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn H2Column => columnH2;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn H3Column => columnH3;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn H4Column => columnH4;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn H5Column => columnH5;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn H6Column => columnH6;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn H7Column => columnH7;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn H8Column => columnH8;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn H9Column => columnH9;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn H10Column => columnH10;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn H11Column => columnH11;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn H12Column => columnH12;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn H13Column => columnH13;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn H14Column => columnH14;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn H15Column => columnH15;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn H16Column => columnH16;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn H17Column => columnH17;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn H18Column => columnH18;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn H19Column => columnH19;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn H20Column => columnH20;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn H21Column => columnH21;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn H22Column => columnH22;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn H23Column => columnH23;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn H24Column => columnH24;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn H25Column => columnH25;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C60Column => columnC60;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C61Column => columnC61;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C62Column => columnC62;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C63Column => columnC63;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C64Column => columnC64;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C65Column => columnC65;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C66Column => columnC66;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C67Column => columnC67;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C68Column => columnC68;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C69Column => columnC69;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C70Column => columnC70;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C71Column => columnC71;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C72Column => columnC72;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn C73Column => columnC73;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C74Column => columnC74;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C42Column => columnC42;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C43Column => columnC43;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K1Column => columnK1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K2Column => columnK2;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K3Column => columnK3;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K4Column => columnK4;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K5Column => columnK5;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K6Column => columnK6;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K7Column => columnK7;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn K8Column => columnK8;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn K9Column => columnK9;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K10Column => columnK10;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K11Column => columnK11;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn K12Column => columnK12;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn K13Column => columnK13;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn K14Column => columnK14;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K15Column => columnK15;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn K16Column => columnK16;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K17Column => columnK17;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K18Column => columnK18;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K19Column => columnK19;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K20Column => columnK20;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K21Column => columnK21;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn K22Column => columnK22;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K23Column => columnK23;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn K24Column => columnK24;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K25Column => columnK25;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn K26Column => columnK26;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn K27Column => columnK27;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K28Column => columnK28;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K29Column => columnK29;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn K30Column => columnK30;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn K31Column => columnK31;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn K32Column => columnK32;

		[DebuggerNonUserCode]
		[Browsable(false)]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public PvRegRow this[int index] => (PvRegRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event PvRegRowChangeEventHandler PvRegRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event PvRegRowChangeEventHandler PvRegRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event PvRegRowChangeEventHandler PvRegRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event PvRegRowChangeEventHandler PvRegRowDeleted;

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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public PvRegDataTable()
		{
			__ENCAddToList(this);
			TableName = "PvReg";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PvRegDataTable(DataTable table)
		{
			__ENCAddToList(this);
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (Operators.CompareString(table.Locale.ToString(), table.DataSet.Locale.ToString(), false) != 0)
			{
				Locale = table.Locale;
			}
			if (Operators.CompareString(table.Namespace, table.DataSet.Namespace, false) != 0)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected PvRegDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void AddPvRegRow(PvRegRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PvRegRow AddPvRegRow(string C1, string C2, string C3, string C4, string C5, string C6, string C7, string C8, string C9, string C10, string C11, string C12, string C13, string C14, string C15, string C16, string C17, string C18, string C19, string C20, string C21, string C22, string C23, string C24, string C25, string C26, string C27, string C28, string C29, string C30, string C31, string C32, string C33, string C34, string C35, string C36, string C37, string C38, string C39, string C40, string C41, string H1, string H2, string H3, string H4, string H5, string H6, string H7, string H8, string H9, string H10, string H11, string H12, string H13, string H14, string H15, string H16, string H17, string H18, string H19, string H20, string H21, string H22, string H23, string H24, string H25, string C60, string C61, string C62, string C63, string C64, string C65, string C66, string C67, string C68, string C69, string C70, string C71, string C72, string C73, string C74, string C42, string C43, string K1, string K2, string K3, string K4, string K5, string K6, string K7, string K8, string K9, string K10, string K11, string K12, string K13, string K14, string K15, string K16, string K17, string K18, string K19, string K20, string K21, string K22, string K23, string K24, string K25, string K26, string K27, string K28, string K29, string K30, string K31, string K32)
		{
			PvRegRow pvRegRow = (PvRegRow)NewRow();
			object[] itemArray = new object[115]
			{
				C1, C2, C3, C4, C5, C6, C7, C8, C9, C10,
				C11, C12, C13, C14, C15, C16, C17, C18, C19, C20,
				C21, C22, C23, C24, C25, C26, C27, C28, C29, C30,
				C31, C32, C33, C34, C35, C36, C37, C38, C39, C40,
				C41, H1, H2, H3, H4, H5, H6, H7, H8, H9,
				H10, H11, H12, H13, H14, H15, H16, H17, H18, H19,
				H20, H21, H22, H23, H24, H25, C60, C61, C62, C63,
				C64, C65, C66, C67, C68, C69, C70, C71, C72, C73,
				C74, C42, C43, K1, K2, K3, K4, K5, K6, K7,
				K8, K9, K10, K11, K12, K13, K14, K15, K16, K17,
				K18, K19, K20, K21, K22, K23, K24, K25, K26, K27,
				K28, K29, K30, K31, K32
			};
			pvRegRow.ItemArray = itemArray;
			Rows.Add(pvRegRow);
			return pvRegRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			PvRegDataTable pvRegDataTable = (PvRegDataTable)base.Clone();
			pvRegDataTable.InitVars();
			return pvRegDataTable;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new PvRegDataTable();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnC1 = base.Columns["C1"];
			columnC2 = base.Columns["C2"];
			columnC3 = base.Columns["C3"];
			columnC4 = base.Columns["C4"];
			columnC5 = base.Columns["C5"];
			columnC6 = base.Columns["C6"];
			columnC7 = base.Columns["C7"];
			columnC8 = base.Columns["C8"];
			columnC9 = base.Columns["C9"];
			columnC10 = base.Columns["C10"];
			columnC11 = base.Columns["C11"];
			columnC12 = base.Columns["C12"];
			columnC13 = base.Columns["C13"];
			columnC14 = base.Columns["C14"];
			columnC15 = base.Columns["C15"];
			columnC16 = base.Columns["C16"];
			columnC17 = base.Columns["C17"];
			columnC18 = base.Columns["C18"];
			columnC19 = base.Columns["C19"];
			columnC20 = base.Columns["C20"];
			columnC21 = base.Columns["C21"];
			columnC22 = base.Columns["C22"];
			columnC23 = base.Columns["C23"];
			columnC24 = base.Columns["C24"];
			columnC25 = base.Columns["C25"];
			columnC26 = base.Columns["C26"];
			columnC27 = base.Columns["C27"];
			columnC28 = base.Columns["C28"];
			columnC29 = base.Columns["C29"];
			columnC30 = base.Columns["C30"];
			columnC31 = base.Columns["C31"];
			columnC32 = base.Columns["C32"];
			columnC33 = base.Columns["C33"];
			columnC34 = base.Columns["C34"];
			columnC35 = base.Columns["C35"];
			columnC36 = base.Columns["C36"];
			columnC37 = base.Columns["C37"];
			columnC38 = base.Columns["C38"];
			columnC39 = base.Columns["C39"];
			columnC40 = base.Columns["C40"];
			columnC41 = base.Columns["C41"];
			columnH1 = base.Columns["H1"];
			columnH2 = base.Columns["H2"];
			columnH3 = base.Columns["H3"];
			columnH4 = base.Columns["H4"];
			columnH5 = base.Columns["H5"];
			columnH6 = base.Columns["H6"];
			columnH7 = base.Columns["H7"];
			columnH8 = base.Columns["H8"];
			columnH9 = base.Columns["H9"];
			columnH10 = base.Columns["H10"];
			columnH11 = base.Columns["H11"];
			columnH12 = base.Columns["H12"];
			columnH13 = base.Columns["H13"];
			columnH14 = base.Columns["H14"];
			columnH15 = base.Columns["H15"];
			columnH16 = base.Columns["H16"];
			columnH17 = base.Columns["H17"];
			columnH18 = base.Columns["H18"];
			columnH19 = base.Columns["H19"];
			columnH20 = base.Columns["H20"];
			columnH21 = base.Columns["H21"];
			columnH22 = base.Columns["H22"];
			columnH23 = base.Columns["H23"];
			columnH24 = base.Columns["H24"];
			columnH25 = base.Columns["H25"];
			columnC60 = base.Columns["C60"];
			columnC61 = base.Columns["C61"];
			columnC62 = base.Columns["C62"];
			columnC63 = base.Columns["C63"];
			columnC64 = base.Columns["C64"];
			columnC65 = base.Columns["C65"];
			columnC66 = base.Columns["C66"];
			columnC67 = base.Columns["C67"];
			columnC68 = base.Columns["C68"];
			columnC69 = base.Columns["C69"];
			columnC70 = base.Columns["C70"];
			columnC71 = base.Columns["C71"];
			columnC72 = base.Columns["C72"];
			columnC73 = base.Columns["C73"];
			columnC74 = base.Columns["C74"];
			columnC42 = base.Columns["C42"];
			columnC43 = base.Columns["C43"];
			columnK1 = base.Columns["K1"];
			columnK2 = base.Columns["K2"];
			columnK3 = base.Columns["K3"];
			columnK4 = base.Columns["K4"];
			columnK5 = base.Columns["K5"];
			columnK6 = base.Columns["K6"];
			columnK7 = base.Columns["K7"];
			columnK8 = base.Columns["K8"];
			columnK9 = base.Columns["K9"];
			columnK10 = base.Columns["K10"];
			columnK11 = base.Columns["K11"];
			columnK12 = base.Columns["K12"];
			columnK13 = base.Columns["K13"];
			columnK14 = base.Columns["K14"];
			columnK15 = base.Columns["K15"];
			columnK16 = base.Columns["K16"];
			columnK17 = base.Columns["K17"];
			columnK18 = base.Columns["K18"];
			columnK19 = base.Columns["K19"];
			columnK20 = base.Columns["K20"];
			columnK21 = base.Columns["K21"];
			columnK22 = base.Columns["K22"];
			columnK23 = base.Columns["K23"];
			columnK24 = base.Columns["K24"];
			columnK25 = base.Columns["K25"];
			columnK26 = base.Columns["K26"];
			columnK27 = base.Columns["K27"];
			columnK28 = base.Columns["K28"];
			columnK29 = base.Columns["K29"];
			columnK30 = base.Columns["K30"];
			columnK31 = base.Columns["K31"];
			columnK32 = base.Columns["K32"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnC1 = new DataColumn("C1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC1);
			columnC2 = new DataColumn("C2", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC2);
			columnC3 = new DataColumn("C3", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC3);
			columnC4 = new DataColumn("C4", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC4);
			columnC5 = new DataColumn("C5", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC5);
			columnC6 = new DataColumn("C6", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC6);
			columnC7 = new DataColumn("C7", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC7);
			columnC8 = new DataColumn("C8", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC8);
			columnC9 = new DataColumn("C9", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC9);
			columnC10 = new DataColumn("C10", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC10);
			columnC11 = new DataColumn("C11", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC11);
			columnC12 = new DataColumn("C12", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC12);
			columnC13 = new DataColumn("C13", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC13);
			columnC14 = new DataColumn("C14", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC14);
			columnC15 = new DataColumn("C15", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC15);
			columnC16 = new DataColumn("C16", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC16);
			columnC17 = new DataColumn("C17", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC17);
			columnC18 = new DataColumn("C18", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC18);
			columnC19 = new DataColumn("C19", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC19);
			columnC20 = new DataColumn("C20", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC20);
			columnC21 = new DataColumn("C21", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC21);
			columnC22 = new DataColumn("C22", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC22);
			columnC23 = new DataColumn("C23", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC23);
			columnC24 = new DataColumn("C24", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC24);
			columnC25 = new DataColumn("C25", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC25);
			columnC26 = new DataColumn("C26", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC26);
			columnC27 = new DataColumn("C27", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC27);
			columnC28 = new DataColumn("C28", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC28);
			columnC29 = new DataColumn("C29", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC29);
			columnC30 = new DataColumn("C30", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC30);
			columnC31 = new DataColumn("C31", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC31);
			columnC32 = new DataColumn("C32", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC32);
			columnC33 = new DataColumn("C33", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC33);
			columnC34 = new DataColumn("C34", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC34);
			columnC35 = new DataColumn("C35", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC35);
			columnC36 = new DataColumn("C36", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC36);
			columnC37 = new DataColumn("C37", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC37);
			columnC38 = new DataColumn("C38", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC38);
			columnC39 = new DataColumn("C39", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC39);
			columnC40 = new DataColumn("C40", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC40);
			columnC41 = new DataColumn("C41", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC41);
			columnH1 = new DataColumn("H1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH1);
			columnH2 = new DataColumn("H2", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH2);
			columnH3 = new DataColumn("H3", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH3);
			columnH4 = new DataColumn("H4", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH4);
			columnH5 = new DataColumn("H5", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH5);
			columnH6 = new DataColumn("H6", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH6);
			columnH7 = new DataColumn("H7", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH7);
			columnH8 = new DataColumn("H8", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH8);
			columnH9 = new DataColumn("H9", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH9);
			columnH10 = new DataColumn("H10", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH10);
			columnH11 = new DataColumn("H11", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH11);
			columnH12 = new DataColumn("H12", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH12);
			columnH13 = new DataColumn("H13", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH13);
			columnH14 = new DataColumn("H14", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH14);
			columnH15 = new DataColumn("H15", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH15);
			columnH16 = new DataColumn("H16", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH16);
			columnH17 = new DataColumn("H17", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH17);
			columnH18 = new DataColumn("H18", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH18);
			columnH19 = new DataColumn("H19", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH19);
			columnH20 = new DataColumn("H20", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH20);
			columnH21 = new DataColumn("H21", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH21);
			columnH22 = new DataColumn("H22", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH22);
			columnH23 = new DataColumn("H23", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH23);
			columnH24 = new DataColumn("H24", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH24);
			columnH25 = new DataColumn("H25", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnH25);
			columnC60 = new DataColumn("C60", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC60);
			columnC61 = new DataColumn("C61", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC61);
			columnC62 = new DataColumn("C62", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC62);
			columnC63 = new DataColumn("C63", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC63);
			columnC64 = new DataColumn("C64", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC64);
			columnC65 = new DataColumn("C65", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC65);
			columnC66 = new DataColumn("C66", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC66);
			columnC67 = new DataColumn("C67", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC67);
			columnC68 = new DataColumn("C68", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC68);
			columnC69 = new DataColumn("C69", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC69);
			columnC70 = new DataColumn("C70", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC70);
			columnC71 = new DataColumn("C71", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC71);
			columnC72 = new DataColumn("C72", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC72);
			columnC73 = new DataColumn("C73", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC73);
			columnC74 = new DataColumn("C74", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC74);
			columnC42 = new DataColumn("C42", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC42);
			columnC43 = new DataColumn("C43", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnC43);
			columnK1 = new DataColumn("K1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK1);
			columnK2 = new DataColumn("K2", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK2);
			columnK3 = new DataColumn("K3", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK3);
			columnK4 = new DataColumn("K4", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK4);
			columnK5 = new DataColumn("K5", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK5);
			columnK6 = new DataColumn("K6", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK6);
			columnK7 = new DataColumn("K7", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK7);
			columnK8 = new DataColumn("K8", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK8);
			columnK9 = new DataColumn("K9", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK9);
			columnK10 = new DataColumn("K10", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK10);
			columnK11 = new DataColumn("K11", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK11);
			columnK12 = new DataColumn("K12", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK12);
			columnK13 = new DataColumn("K13", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK13);
			columnK14 = new DataColumn("K14", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK14);
			columnK15 = new DataColumn("K15", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK15);
			columnK16 = new DataColumn("K16", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK16);
			columnK17 = new DataColumn("K17", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK17);
			columnK18 = new DataColumn("K18", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK18);
			columnK19 = new DataColumn("K19", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK19);
			columnK20 = new DataColumn("K20", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK20);
			columnK21 = new DataColumn("K21", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK21);
			columnK22 = new DataColumn("K22", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK22);
			columnK23 = new DataColumn("K23", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK23);
			columnK24 = new DataColumn("K24", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK24);
			columnK25 = new DataColumn("K25", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK25);
			columnK26 = new DataColumn("K26", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK26);
			columnK27 = new DataColumn("K27", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK27);
			columnK28 = new DataColumn("K28", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK28);
			columnK29 = new DataColumn("K29", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK29);
			columnK30 = new DataColumn("K30", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK30);
			columnK31 = new DataColumn("K31", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK31);
			columnK32 = new DataColumn("K32", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnK32);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PvRegRow NewPvRegRow()
		{
			return (PvRegRow)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new PvRegRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(PvRegRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (PvRegRowChanged != null)
			{
				PvRegRowChanged?.Invoke(this, new PvRegRowChangeEvent((PvRegRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (PvRegRowChanging != null)
			{
				PvRegRowChanging?.Invoke(this, new PvRegRowChangeEvent((PvRegRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (PvRegRowDeleted != null)
			{
				PvRegRowDeleted?.Invoke(this, new PvRegRowChangeEvent((PvRegRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (PvRegRowDeleting != null)
			{
				PvRegRowDeleting?.Invoke(this, new PvRegRowChangeEvent((PvRegRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void RemovePvRegRow(PvRegRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			RegDataSet regDataSet = new RegDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			decimal num = 0m;
			xmlSchemaAny.MinOccurs = num;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			num = 1m;
			xmlSchemaAny2.MinOccurs = num;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = regDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "PvRegDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = regDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while ((memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte()) ? true : false)
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class J_RegDataTable : TypedTableBase<J_RegRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnId;

		private DataColumn columnMemId;

		private DataColumn columnJSrno;

		private DataColumn columnMClass;

		private DataColumn columnMemName;

		private DataColumn columnRAddress;

		private DataColumn columnISrno;

		private DataColumn columnPAddress;

		private DataColumn columnMemName1;

		private DataColumn columnMemName2;

		private DataColumn columnMemName3;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn IdColumn => columnId;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemIdColumn => columnMemId;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn JSrnoColumn => columnJSrno;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MClassColumn => columnMClass;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MemNameColumn => columnMemName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RAddressColumn => columnRAddress;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ISrnoColumn => columnISrno;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn PAddressColumn => columnPAddress;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemName1Column => columnMemName1;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemName2Column => columnMemName2;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MemName3Column => columnMemName3;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public J_RegRow this[int index] => (J_RegRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event J_RegRowChangeEventHandler J_RegRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event J_RegRowChangeEventHandler J_RegRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event J_RegRowChangeEventHandler J_RegRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event J_RegRowChangeEventHandler J_RegRowDeleted;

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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public J_RegDataTable()
		{
			__ENCAddToList(this);
			TableName = "J Reg";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal J_RegDataTable(DataTable table)
		{
			__ENCAddToList(this);
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (Operators.CompareString(table.Locale.ToString(), table.DataSet.Locale.ToString(), false) != 0)
			{
				Locale = table.Locale;
			}
			if (Operators.CompareString(table.Namespace, table.DataSet.Namespace, false) != 0)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected J_RegDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddJ_RegRow(J_RegRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public J_RegRow AddJ_RegRow(string Id, string MemId, string JSrno, string MClass, string MemName, string RAddress, string ISrno, string PAddress, string MemName1, string MemName2, string MemName3)
		{
			J_RegRow j_RegRow = (J_RegRow)NewRow();
			object[] itemArray = new object[11]
			{
				Id, MemId, JSrno, MClass, MemName, RAddress, ISrno, PAddress, MemName1, MemName2,
				MemName3
			};
			j_RegRow.ItemArray = itemArray;
			Rows.Add(j_RegRow);
			return j_RegRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			J_RegDataTable j_RegDataTable = (J_RegDataTable)base.Clone();
			j_RegDataTable.InitVars();
			return j_RegDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new J_RegDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnId = base.Columns["Id"];
			columnMemId = base.Columns["MemId"];
			columnJSrno = base.Columns["JSrno"];
			columnMClass = base.Columns["MClass"];
			columnMemName = base.Columns["MemName"];
			columnRAddress = base.Columns["RAddress"];
			columnISrno = base.Columns["ISrno"];
			columnPAddress = base.Columns["PAddress"];
			columnMemName1 = base.Columns["MemName1"];
			columnMemName2 = base.Columns["MemName2"];
			columnMemName3 = base.Columns["MemName3"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnId = new DataColumn("Id", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnId);
			columnMemId = new DataColumn("MemId", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemId);
			columnJSrno = new DataColumn("JSrno", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnJSrno);
			columnMClass = new DataColumn("MClass", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMClass);
			columnMemName = new DataColumn("MemName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName);
			columnRAddress = new DataColumn("RAddress", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRAddress);
			columnISrno = new DataColumn("ISrno", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnISrno);
			columnPAddress = new DataColumn("PAddress", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPAddress);
			columnMemName1 = new DataColumn("MemName1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName1);
			columnMemName2 = new DataColumn("MemName2", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName2);
			columnMemName3 = new DataColumn("MemName3", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName3);
			columnId.AllowDBNull = false;
			columnMemId.AllowDBNull = false;
			columnJSrno.AllowDBNull = false;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public J_RegRow NewJ_RegRow()
		{
			return (J_RegRow)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new J_RegRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(J_RegRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (J_RegRowChanged != null)
			{
				J_RegRowChanged?.Invoke(this, new J_RegRowChangeEvent((J_RegRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (J_RegRowChanging != null)
			{
				J_RegRowChanging?.Invoke(this, new J_RegRowChangeEvent((J_RegRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (J_RegRowDeleted != null)
			{
				J_RegRowDeleted?.Invoke(this, new J_RegRowChangeEvent((J_RegRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (J_RegRowDeleting != null)
			{
				J_RegRowDeleting?.Invoke(this, new J_RegRowChangeEvent((J_RegRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void RemoveJ_RegRow(J_RegRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			RegDataSet regDataSet = new RegDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			decimal num = 0m;
			xmlSchemaAny.MinOccurs = num;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			num = 1m;
			xmlSchemaAny2.MinOccurs = num;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = regDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "J_RegDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = regDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while ((memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte()) ? true : false)
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class IRDataTable : TypedTableBase<IRRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnDC1;

		private DataColumn columnDC2;

		private DataColumn columnDC3;

		private DataColumn columnDC4;

		private DataColumn columnDC5;

		private DataColumn columnDC6;

		private DataColumn columnDC7;

		private DataColumn columnDC8;

		private DataColumn columnDC9;

		private DataColumn columnDC10;

		private DataColumn columnDC11;

		private DataColumn columnDC12;

		private DataColumn columnDC13;

		private DataColumn columnDC14;

		private DataColumn columnDC15;

		private DataColumn columnDC16;

		private DataColumn columnDC17;

		private DataColumn columnDC18;

		private DataColumn columnDC19;

		private DataColumn columnDC20;

		private DataColumn columnDC21;

		private DataColumn columnDC22;

		private DataColumn columnDC23;

		private DataColumn columnDC24;

		private DataColumn columnDC25;

		private DataColumn columnDC26;

		private DataColumn columnDC27;

		private DataColumn columnDC28;

		private DataColumn columnDC29;

		private DataColumn columnDC30;

		private DataColumn columnDC31;

		private DataColumn columnDC32;

		private DataColumn columnDC33;

		private DataColumn columnDC34;

		private DataColumn columnDC35;

		private DataColumn columnDC36;

		private DataColumn columnDC37;

		private DataColumn columnDC38;

		private DataColumn columnDC39;

		private DataColumn columnDC40;

		private DataColumn columnDC41;

		private DataColumn columnDC42;

		private DataColumn columnDC43;

		private DataColumn columnDC44;

		private DataColumn columnDC45;

		private DataColumn columnDC46;

		private DataColumn columnDC47;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC1Column => columnDC1;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC2Column => columnDC2;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC3Column => columnDC3;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC4Column => columnDC4;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC5Column => columnDC5;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC6Column => columnDC6;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC7Column => columnDC7;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC8Column => columnDC8;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC9Column => columnDC9;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC10Column => columnDC10;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC11Column => columnDC11;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC12Column => columnDC12;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC13Column => columnDC13;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC14Column => columnDC14;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC15Column => columnDC15;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC16Column => columnDC16;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC17Column => columnDC17;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC18Column => columnDC18;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC19Column => columnDC19;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC20Column => columnDC20;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC21Column => columnDC21;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC22Column => columnDC22;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC23Column => columnDC23;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC24Column => columnDC24;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC25Column => columnDC25;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC26Column => columnDC26;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC27Column => columnDC27;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC28Column => columnDC28;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC29Column => columnDC29;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC30Column => columnDC30;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC31Column => columnDC31;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC32Column => columnDC32;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC33Column => columnDC33;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC34Column => columnDC34;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC35Column => columnDC35;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC36Column => columnDC36;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC37Column => columnDC37;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC38Column => columnDC38;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC39Column => columnDC39;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC40Column => columnDC40;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC41Column => columnDC41;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC42Column => columnDC42;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC43Column => columnDC43;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC44Column => columnDC44;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC45Column => columnDC45;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC46Column => columnDC46;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC47Column => columnDC47;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		[DebuggerNonUserCode]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public IRRow this[int index] => (IRRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event IRRowChangeEventHandler IRRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event IRRowChangeEventHandler IRRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event IRRowChangeEventHandler IRRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event IRRowChangeEventHandler IRRowDeleted;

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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public IRDataTable()
		{
			__ENCAddToList(this);
			TableName = "IR";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal IRDataTable(DataTable table)
		{
			__ENCAddToList(this);
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (Operators.CompareString(table.Locale.ToString(), table.DataSet.Locale.ToString(), false) != 0)
			{
				Locale = table.Locale;
			}
			if (Operators.CompareString(table.Namespace, table.DataSet.Namespace, false) != 0)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected IRDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddIRRow(IRRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public IRRow AddIRRow(string DC1, string DC2, string DC3, string DC4, string DC5, string DC6, string DC7, string DC8, string DC9, string DC10, string DC11, string DC12, string DC13, string DC14, string DC15, string DC16, string DC17, string DC18, string DC19, string DC20, string DC21, string DC22, string DC23, string DC24, string DC25, string DC26, string DC27, string DC28, string DC29, string DC30, string DC31, string DC32, string DC33, string DC34, string DC35, string DC36, string DC37, string DC38, string DC39, string DC40, string DC41, string DC42, string DC43, string DC44, string DC45, string DC46, string DC47)
		{
			IRRow iRRow = (IRRow)NewRow();
			object[] itemArray = new object[47]
			{
				DC1, DC2, DC3, DC4, DC5, DC6, DC7, DC8, DC9, DC10,
				DC11, DC12, DC13, DC14, DC15, DC16, DC17, DC18, DC19, DC20,
				DC21, DC22, DC23, DC24, DC25, DC26, DC27, DC28, DC29, DC30,
				DC31, DC32, DC33, DC34, DC35, DC36, DC37, DC38, DC39, DC40,
				DC41, DC42, DC43, DC44, DC45, DC46, DC47
			};
			iRRow.ItemArray = itemArray;
			Rows.Add(iRRow);
			return iRRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			IRDataTable iRDataTable = (IRDataTable)base.Clone();
			iRDataTable.InitVars();
			return iRDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new IRDataTable();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnDC1 = base.Columns["DC1"];
			columnDC2 = base.Columns["DC2"];
			columnDC3 = base.Columns["DC3"];
			columnDC4 = base.Columns["DC4"];
			columnDC5 = base.Columns["DC5"];
			columnDC6 = base.Columns["DC6"];
			columnDC7 = base.Columns["DC7"];
			columnDC8 = base.Columns["DC8"];
			columnDC9 = base.Columns["DC9"];
			columnDC10 = base.Columns["DC10"];
			columnDC11 = base.Columns["DC11"];
			columnDC12 = base.Columns["DC12"];
			columnDC13 = base.Columns["DC13"];
			columnDC14 = base.Columns["DC14"];
			columnDC15 = base.Columns["DC15"];
			columnDC16 = base.Columns["DC16"];
			columnDC17 = base.Columns["DC17"];
			columnDC18 = base.Columns["DC18"];
			columnDC19 = base.Columns["DC19"];
			columnDC20 = base.Columns["DC20"];
			columnDC21 = base.Columns["DC21"];
			columnDC22 = base.Columns["DC22"];
			columnDC23 = base.Columns["DC23"];
			columnDC24 = base.Columns["DC24"];
			columnDC25 = base.Columns["DC25"];
			columnDC26 = base.Columns["DC26"];
			columnDC27 = base.Columns["DC27"];
			columnDC28 = base.Columns["DC28"];
			columnDC29 = base.Columns["DC29"];
			columnDC30 = base.Columns["DC30"];
			columnDC31 = base.Columns["DC31"];
			columnDC32 = base.Columns["DC32"];
			columnDC33 = base.Columns["DC33"];
			columnDC34 = base.Columns["DC34"];
			columnDC35 = base.Columns["DC35"];
			columnDC36 = base.Columns["DC36"];
			columnDC37 = base.Columns["DC37"];
			columnDC38 = base.Columns["DC38"];
			columnDC39 = base.Columns["DC39"];
			columnDC40 = base.Columns["DC40"];
			columnDC41 = base.Columns["DC41"];
			columnDC42 = base.Columns["DC42"];
			columnDC43 = base.Columns["DC43"];
			columnDC44 = base.Columns["DC44"];
			columnDC45 = base.Columns["DC45"];
			columnDC46 = base.Columns["DC46"];
			columnDC47 = base.Columns["DC47"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnDC1 = new DataColumn("DC1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC1);
			columnDC2 = new DataColumn("DC2", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC2);
			columnDC3 = new DataColumn("DC3", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC3);
			columnDC4 = new DataColumn("DC4", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC4);
			columnDC5 = new DataColumn("DC5", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC5);
			columnDC6 = new DataColumn("DC6", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC6);
			columnDC7 = new DataColumn("DC7", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC7);
			columnDC8 = new DataColumn("DC8", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC8);
			columnDC9 = new DataColumn("DC9", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC9);
			columnDC10 = new DataColumn("DC10", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC10);
			columnDC11 = new DataColumn("DC11", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC11);
			columnDC12 = new DataColumn("DC12", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC12);
			columnDC13 = new DataColumn("DC13", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC13);
			columnDC14 = new DataColumn("DC14", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC14);
			columnDC15 = new DataColumn("DC15", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC15);
			columnDC16 = new DataColumn("DC16", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC16);
			columnDC17 = new DataColumn("DC17", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC17);
			columnDC18 = new DataColumn("DC18", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC18);
			columnDC19 = new DataColumn("DC19", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC19);
			columnDC20 = new DataColumn("DC20", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC20);
			columnDC21 = new DataColumn("DC21", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC21);
			columnDC22 = new DataColumn("DC22", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC22);
			columnDC23 = new DataColumn("DC23", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC23);
			columnDC24 = new DataColumn("DC24", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC24);
			columnDC25 = new DataColumn("DC25", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC25);
			columnDC26 = new DataColumn("DC26", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC26);
			columnDC27 = new DataColumn("DC27", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC27);
			columnDC28 = new DataColumn("DC28", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC28);
			columnDC29 = new DataColumn("DC29", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC29);
			columnDC30 = new DataColumn("DC30", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC30);
			columnDC31 = new DataColumn("DC31", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC31);
			columnDC32 = new DataColumn("DC32", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC32);
			columnDC33 = new DataColumn("DC33", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC33);
			columnDC34 = new DataColumn("DC34", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC34);
			columnDC35 = new DataColumn("DC35", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC35);
			columnDC36 = new DataColumn("DC36", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC36);
			columnDC37 = new DataColumn("DC37", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC37);
			columnDC38 = new DataColumn("DC38", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC38);
			columnDC39 = new DataColumn("DC39", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC39);
			columnDC40 = new DataColumn("DC40", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC40);
			columnDC41 = new DataColumn("DC41", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC41);
			columnDC42 = new DataColumn("DC42", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC42);
			columnDC43 = new DataColumn("DC43", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC43);
			columnDC44 = new DataColumn("DC44", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC44);
			columnDC45 = new DataColumn("DC45", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC45);
			columnDC46 = new DataColumn("DC46", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC46);
			columnDC47 = new DataColumn("DC47", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDC47);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public IRRow NewIRRow()
		{
			return (IRRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new IRRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(IRRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (IRRowChanged != null)
			{
				IRRowChanged?.Invoke(this, new IRRowChangeEvent((IRRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (IRRowChanging != null)
			{
				IRRowChanging?.Invoke(this, new IRRowChangeEvent((IRRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (IRRowDeleted != null)
			{
				IRRowDeleted?.Invoke(this, new IRRowChangeEvent((IRRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (IRRowDeleting != null)
			{
				IRRowDeleting?.Invoke(this, new IRRowChangeEvent((IRRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void RemoveIRRow(IRRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			RegDataSet regDataSet = new RegDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			decimal num = 0m;
			xmlSchemaAny.MinOccurs = num;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			num = 1m;
			xmlSchemaAny2.MinOccurs = num;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = regDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "IRDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = regDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while ((memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte()) ? true : false)
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class InvestDataTable : TypedTableBase<InvestRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnInvSrno;

		private DataColumn columnPurDate;

		private DataColumn columnPurNo;

		private DataColumn columnPurPart;

		private DataColumn columnPurPrice;

		private DataColumn columnPurTotal;

		private DataColumn columnSaleDate;

		private DataColumn columnSaleNo;

		private DataColumn columnSalePart;

		private DataColumn columnSalePrice;

		private DataColumn columnSaleTotal;

		private DataColumn columnIntDate;

		private DataColumn columnIntEarned;

		private DataColumn columnIntAccrued;

		private DataColumn columnIntTax;

		private DataColumn columnIntTotal;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn InvSrnoColumn => columnInvSrno;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn PurDateColumn => columnPurDate;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn PurNoColumn => columnPurNo;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn PurPartColumn => columnPurPart;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn PurPriceColumn => columnPurPrice;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PurTotalColumn => columnPurTotal;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SaleDateColumn => columnSaleDate;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SaleNoColumn => columnSaleNo;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SalePartColumn => columnSalePart;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SalePriceColumn => columnSalePrice;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SaleTotalColumn => columnSaleTotal;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn IntDateColumn => columnIntDate;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn IntEarnedColumn => columnIntEarned;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn IntAccruedColumn => columnIntAccrued;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn IntTaxColumn => columnIntTax;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IntTotalColumn => columnIntTotal;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public InvestRow this[int index] => (InvestRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event InvestRowChangeEventHandler InvestRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event InvestRowChangeEventHandler InvestRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event InvestRowChangeEventHandler InvestRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event InvestRowChangeEventHandler InvestRowDeleted;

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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public InvestDataTable()
		{
			__ENCAddToList(this);
			TableName = "Invest";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal InvestDataTable(DataTable table)
		{
			__ENCAddToList(this);
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (Operators.CompareString(table.Locale.ToString(), table.DataSet.Locale.ToString(), false) != 0)
			{
				Locale = table.Locale;
			}
			if (Operators.CompareString(table.Namespace, table.DataSet.Namespace, false) != 0)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected InvestDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void AddInvestRow(InvestRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public InvestRow AddInvestRow(string InvSrno, string PurDate, string PurNo, string PurPart, string PurPrice, string PurTotal, string SaleDate, string SaleNo, string SalePart, string SalePrice, string SaleTotal, string IntDate, string IntEarned, string IntAccrued, string IntTax, string IntTotal)
		{
			InvestRow investRow = (InvestRow)NewRow();
			object[] itemArray = new object[16]
			{
				InvSrno, PurDate, PurNo, PurPart, PurPrice, PurTotal, SaleDate, SaleNo, SalePart, SalePrice,
				SaleTotal, IntDate, IntEarned, IntAccrued, IntTax, IntTotal
			};
			investRow.ItemArray = itemArray;
			Rows.Add(investRow);
			return investRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			InvestDataTable investDataTable = (InvestDataTable)base.Clone();
			investDataTable.InitVars();
			return investDataTable;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new InvestDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnInvSrno = base.Columns["InvSrno"];
			columnPurDate = base.Columns["PurDate"];
			columnPurNo = base.Columns["PurNo"];
			columnPurPart = base.Columns["PurPart"];
			columnPurPrice = base.Columns["PurPrice"];
			columnPurTotal = base.Columns["PurTotal"];
			columnSaleDate = base.Columns["SaleDate"];
			columnSaleNo = base.Columns["SaleNo"];
			columnSalePart = base.Columns["SalePart"];
			columnSalePrice = base.Columns["SalePrice"];
			columnSaleTotal = base.Columns["SaleTotal"];
			columnIntDate = base.Columns["IntDate"];
			columnIntEarned = base.Columns["IntEarned"];
			columnIntAccrued = base.Columns["IntAccrued"];
			columnIntTax = base.Columns["IntTax"];
			columnIntTotal = base.Columns["IntTotal"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnInvSrno = new DataColumn("InvSrno", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnInvSrno);
			columnPurDate = new DataColumn("PurDate", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPurDate);
			columnPurNo = new DataColumn("PurNo", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPurNo);
			columnPurPart = new DataColumn("PurPart", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPurPart);
			columnPurPrice = new DataColumn("PurPrice", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPurPrice);
			columnPurTotal = new DataColumn("PurTotal", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPurTotal);
			columnSaleDate = new DataColumn("SaleDate", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSaleDate);
			columnSaleNo = new DataColumn("SaleNo", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSaleNo);
			columnSalePart = new DataColumn("SalePart", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSalePart);
			columnSalePrice = new DataColumn("SalePrice", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSalePrice);
			columnSaleTotal = new DataColumn("SaleTotal", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSaleTotal);
			columnIntDate = new DataColumn("IntDate", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnIntDate);
			columnIntEarned = new DataColumn("IntEarned", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnIntEarned);
			columnIntAccrued = new DataColumn("IntAccrued", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnIntAccrued);
			columnIntTax = new DataColumn("IntTax", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnIntTax);
			columnIntTotal = new DataColumn("IntTotal", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnIntTotal);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public InvestRow NewInvestRow()
		{
			return (InvestRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new InvestRow(builder);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(InvestRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (InvestRowChanged != null)
			{
				InvestRowChanged?.Invoke(this, new InvestRowChangeEvent((InvestRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (InvestRowChanging != null)
			{
				InvestRowChanging?.Invoke(this, new InvestRowChangeEvent((InvestRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (InvestRowDeleted != null)
			{
				InvestRowDeleted?.Invoke(this, new InvestRowChangeEvent((InvestRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (InvestRowDeleting != null)
			{
				InvestRowDeleting?.Invoke(this, new InvestRowChangeEvent((InvestRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void RemoveInvestRow(InvestRow row)
		{
			Rows.Remove(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			RegDataSet regDataSet = new RegDataSet();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			decimal num = 0m;
			xmlSchemaAny.MinOccurs = num;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			num = 1m;
			xmlSchemaAny2.MinOccurs = num;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = regDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "InvestDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = regDataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while ((memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte()) ? true : false)
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	public class PvRegRow : DataRow
	{
		private PvRegDataTable tablePvReg;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C1
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C1' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C1Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C2
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C2Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C2' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C2Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C3
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C3Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C3' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C3Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C4
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C4Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C4' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C4Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C5
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C5Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C5' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C5Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C6
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C6Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C6' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C6Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C7
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C7Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C7' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C7Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C8
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C8Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C8' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C8Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C9
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C9Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C9' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C9Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C10
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C10Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C10' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C10Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C11
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C11Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C11' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C11Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C12
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C12Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C12' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C12Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C13
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C13Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C13' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C13Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C14
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C14Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C14' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C14Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C15
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C15Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C15' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C15Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C16
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C16Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C16' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C16Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C17
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C17Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C17' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C17Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C18
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C18Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C18' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C18Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C19
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C19Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C19' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C19Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C20
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C20Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C20' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C20Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C21
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C21Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C21' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C21Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C22
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C22Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C22' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C22Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C23
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C23Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C23' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C23Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C24
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C24Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C24' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C24Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C25
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C25Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C25' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C25Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C26
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C26Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C26' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C26Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C27
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C27Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C27' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C27Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C28
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C28Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C28' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C28Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C29
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C29Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C29' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C29Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C30
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C30Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C30' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C30Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C31
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C31Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C31' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C31Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C32
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C32Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C32' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C32Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C33
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C33Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C33' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C33Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C34
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C34Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C34' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C34Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C35
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C35Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C35' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C35Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C36
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C36Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C36' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C36Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C37
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C37Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C37' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C37Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C38
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C38Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C38' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C38Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C39
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C39Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C39' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C39Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C40
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C40Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C40' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C40Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C41
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C41Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C41' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C41Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string H1
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H1' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H1Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string H2
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H2Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H2' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H2Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string H3
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H3Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H3' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H3Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string H4
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H4Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H4' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H4Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string H5
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H5Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H5' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H5Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string H6
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H6Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H6' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H6Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string H7
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H7Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H7' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H7Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string H8
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H8Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H8' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H8Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string H9
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H9Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H9' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H9Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string H10
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H10Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H10' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H10Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string H11
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H11Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H11' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H11Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string H12
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H12Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H12' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H12Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string H13
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H13Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H13' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H13Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string H14
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H14Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H14' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H14Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string H15
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H15Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H15' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H15Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string H16
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H16Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H16' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H16Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string H17
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H17Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H17' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H17Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string H18
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H18Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H18' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H18Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string H19
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H19Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H19' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H19Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string H20
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H20Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H20' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H20Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string H21
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H21Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H21' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H21Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string H22
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H22Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H22' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H22Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string H23
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H23Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H23' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H23Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string H24
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H24Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H24' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H24Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string H25
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.H25Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'H25' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.H25Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C60
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C60Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C60' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C60Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C61
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C61Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C61' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C61Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C62
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C62Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C62' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C62Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C63
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C63Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C63' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C63Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C64
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C64Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C64' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C64Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C65
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C65Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C65' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C65Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C66
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C66Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C66' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C66Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C67
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C67Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C67' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C67Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C68
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C68Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C68' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C68Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C69
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C69Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C69' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C69Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C70
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C70Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C70' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C70Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C71
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C71Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C71' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C71Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C72
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C72Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C72' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C72Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C73
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C73Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C73' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C73Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string C74
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C74Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C74' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C74Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C42
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C42Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C42' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C42Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string C43
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.C43Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C43' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.C43Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string K1
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K1' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string K2
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K2Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K2' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K2Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string K3
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K3Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K3' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K3Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string K4
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K4Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K4' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K4Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string K5
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K5Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K5' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K5Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string K6
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K6Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K6' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K6Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string K7
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K7Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K7' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K7Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string K8
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K8Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K8' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K8Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string K9
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K9Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K9' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K9Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string K10
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K10Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K10' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K10Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string K11
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K11Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K11' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K11Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string K12
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K12Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K12' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K12Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string K13
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K13Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K13' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K13Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string K14
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K14Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K14' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K14Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string K15
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K15Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K15' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K15Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string K16
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K16Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K16' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K16Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string K17
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K17Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K17' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K17Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string K18
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K18Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K18' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K18Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string K19
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K19Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K19' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K19Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string K20
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K20Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K20' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K20Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string K21
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K21Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K21' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K21Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string K22
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K22Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K22' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K22Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string K23
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K23Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K23' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K23Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string K24
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K24Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K24' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K24Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string K25
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K25Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K25' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K25Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string K26
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K26Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K26' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K26Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string K27
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K27Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K27' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K27Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string K28
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K28Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K28' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K28Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string K29
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K29Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K29' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K29Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string K30
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K30Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K30' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K30Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string K31
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K31Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K31' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K31Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string K32
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablePvReg.K32Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'K32' in table 'PvReg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablePvReg.K32Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal PvRegRow(DataRowBuilder rb)
			: base(rb)
		{
			tablePvReg = (PvRegDataTable)Table;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC1Null()
		{
			return IsNull(tablePvReg.C1Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC1Null()
		{
			this[tablePvReg.C1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC2Null()
		{
			return IsNull(tablePvReg.C2Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC2Null()
		{
			this[tablePvReg.C2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC3Null()
		{
			return IsNull(tablePvReg.C3Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC3Null()
		{
			this[tablePvReg.C3Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC4Null()
		{
			return IsNull(tablePvReg.C4Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC4Null()
		{
			this[tablePvReg.C4Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC5Null()
		{
			return IsNull(tablePvReg.C5Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC5Null()
		{
			this[tablePvReg.C5Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC6Null()
		{
			return IsNull(tablePvReg.C6Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC6Null()
		{
			this[tablePvReg.C6Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC7Null()
		{
			return IsNull(tablePvReg.C7Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC7Null()
		{
			this[tablePvReg.C7Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC8Null()
		{
			return IsNull(tablePvReg.C8Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC8Null()
		{
			this[tablePvReg.C8Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC9Null()
		{
			return IsNull(tablePvReg.C9Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC9Null()
		{
			this[tablePvReg.C9Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC10Null()
		{
			return IsNull(tablePvReg.C10Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC10Null()
		{
			this[tablePvReg.C10Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC11Null()
		{
			return IsNull(tablePvReg.C11Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC11Null()
		{
			this[tablePvReg.C11Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC12Null()
		{
			return IsNull(tablePvReg.C12Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC12Null()
		{
			this[tablePvReg.C12Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC13Null()
		{
			return IsNull(tablePvReg.C13Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC13Null()
		{
			this[tablePvReg.C13Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC14Null()
		{
			return IsNull(tablePvReg.C14Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC14Null()
		{
			this[tablePvReg.C14Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC15Null()
		{
			return IsNull(tablePvReg.C15Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC15Null()
		{
			this[tablePvReg.C15Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC16Null()
		{
			return IsNull(tablePvReg.C16Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC16Null()
		{
			this[tablePvReg.C16Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC17Null()
		{
			return IsNull(tablePvReg.C17Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC17Null()
		{
			this[tablePvReg.C17Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC18Null()
		{
			return IsNull(tablePvReg.C18Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC18Null()
		{
			this[tablePvReg.C18Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC19Null()
		{
			return IsNull(tablePvReg.C19Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC19Null()
		{
			this[tablePvReg.C19Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC20Null()
		{
			return IsNull(tablePvReg.C20Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC20Null()
		{
			this[tablePvReg.C20Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC21Null()
		{
			return IsNull(tablePvReg.C21Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC21Null()
		{
			this[tablePvReg.C21Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC22Null()
		{
			return IsNull(tablePvReg.C22Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC22Null()
		{
			this[tablePvReg.C22Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC23Null()
		{
			return IsNull(tablePvReg.C23Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC23Null()
		{
			this[tablePvReg.C23Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC24Null()
		{
			return IsNull(tablePvReg.C24Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC24Null()
		{
			this[tablePvReg.C24Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC25Null()
		{
			return IsNull(tablePvReg.C25Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC25Null()
		{
			this[tablePvReg.C25Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC26Null()
		{
			return IsNull(tablePvReg.C26Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC26Null()
		{
			this[tablePvReg.C26Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC27Null()
		{
			return IsNull(tablePvReg.C27Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC27Null()
		{
			this[tablePvReg.C27Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC28Null()
		{
			return IsNull(tablePvReg.C28Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC28Null()
		{
			this[tablePvReg.C28Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC29Null()
		{
			return IsNull(tablePvReg.C29Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC29Null()
		{
			this[tablePvReg.C29Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC30Null()
		{
			return IsNull(tablePvReg.C30Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC30Null()
		{
			this[tablePvReg.C30Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC31Null()
		{
			return IsNull(tablePvReg.C31Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC31Null()
		{
			this[tablePvReg.C31Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC32Null()
		{
			return IsNull(tablePvReg.C32Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC32Null()
		{
			this[tablePvReg.C32Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC33Null()
		{
			return IsNull(tablePvReg.C33Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC33Null()
		{
			this[tablePvReg.C33Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC34Null()
		{
			return IsNull(tablePvReg.C34Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC34Null()
		{
			this[tablePvReg.C34Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC35Null()
		{
			return IsNull(tablePvReg.C35Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC35Null()
		{
			this[tablePvReg.C35Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC36Null()
		{
			return IsNull(tablePvReg.C36Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC36Null()
		{
			this[tablePvReg.C36Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC37Null()
		{
			return IsNull(tablePvReg.C37Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC37Null()
		{
			this[tablePvReg.C37Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC38Null()
		{
			return IsNull(tablePvReg.C38Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC38Null()
		{
			this[tablePvReg.C38Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC39Null()
		{
			return IsNull(tablePvReg.C39Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC39Null()
		{
			this[tablePvReg.C39Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC40Null()
		{
			return IsNull(tablePvReg.C40Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC40Null()
		{
			this[tablePvReg.C40Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC41Null()
		{
			return IsNull(tablePvReg.C41Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC41Null()
		{
			this[tablePvReg.C41Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsH1Null()
		{
			return IsNull(tablePvReg.H1Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetH1Null()
		{
			this[tablePvReg.H1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsH2Null()
		{
			return IsNull(tablePvReg.H2Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetH2Null()
		{
			this[tablePvReg.H2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsH3Null()
		{
			return IsNull(tablePvReg.H3Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetH3Null()
		{
			this[tablePvReg.H3Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsH4Null()
		{
			return IsNull(tablePvReg.H4Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetH4Null()
		{
			this[tablePvReg.H4Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsH5Null()
		{
			return IsNull(tablePvReg.H5Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetH5Null()
		{
			this[tablePvReg.H5Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsH6Null()
		{
			return IsNull(tablePvReg.H6Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetH6Null()
		{
			this[tablePvReg.H6Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsH7Null()
		{
			return IsNull(tablePvReg.H7Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetH7Null()
		{
			this[tablePvReg.H7Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsH8Null()
		{
			return IsNull(tablePvReg.H8Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetH8Null()
		{
			this[tablePvReg.H8Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsH9Null()
		{
			return IsNull(tablePvReg.H9Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetH9Null()
		{
			this[tablePvReg.H9Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsH10Null()
		{
			return IsNull(tablePvReg.H10Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetH10Null()
		{
			this[tablePvReg.H10Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsH11Null()
		{
			return IsNull(tablePvReg.H11Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetH11Null()
		{
			this[tablePvReg.H11Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsH12Null()
		{
			return IsNull(tablePvReg.H12Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetH12Null()
		{
			this[tablePvReg.H12Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsH13Null()
		{
			return IsNull(tablePvReg.H13Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetH13Null()
		{
			this[tablePvReg.H13Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsH14Null()
		{
			return IsNull(tablePvReg.H14Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetH14Null()
		{
			this[tablePvReg.H14Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsH15Null()
		{
			return IsNull(tablePvReg.H15Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetH15Null()
		{
			this[tablePvReg.H15Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsH16Null()
		{
			return IsNull(tablePvReg.H16Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetH16Null()
		{
			this[tablePvReg.H16Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsH17Null()
		{
			return IsNull(tablePvReg.H17Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetH17Null()
		{
			this[tablePvReg.H17Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsH18Null()
		{
			return IsNull(tablePvReg.H18Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetH18Null()
		{
			this[tablePvReg.H18Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsH19Null()
		{
			return IsNull(tablePvReg.H19Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetH19Null()
		{
			this[tablePvReg.H19Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsH20Null()
		{
			return IsNull(tablePvReg.H20Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetH20Null()
		{
			this[tablePvReg.H20Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsH21Null()
		{
			return IsNull(tablePvReg.H21Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetH21Null()
		{
			this[tablePvReg.H21Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsH22Null()
		{
			return IsNull(tablePvReg.H22Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetH22Null()
		{
			this[tablePvReg.H22Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsH23Null()
		{
			return IsNull(tablePvReg.H23Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetH23Null()
		{
			this[tablePvReg.H23Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsH24Null()
		{
			return IsNull(tablePvReg.H24Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetH24Null()
		{
			this[tablePvReg.H24Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsH25Null()
		{
			return IsNull(tablePvReg.H25Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetH25Null()
		{
			this[tablePvReg.H25Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC60Null()
		{
			return IsNull(tablePvReg.C60Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC60Null()
		{
			this[tablePvReg.C60Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC61Null()
		{
			return IsNull(tablePvReg.C61Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC61Null()
		{
			this[tablePvReg.C61Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC62Null()
		{
			return IsNull(tablePvReg.C62Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC62Null()
		{
			this[tablePvReg.C62Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC63Null()
		{
			return IsNull(tablePvReg.C63Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC63Null()
		{
			this[tablePvReg.C63Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC64Null()
		{
			return IsNull(tablePvReg.C64Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC64Null()
		{
			this[tablePvReg.C64Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC65Null()
		{
			return IsNull(tablePvReg.C65Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC65Null()
		{
			this[tablePvReg.C65Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC66Null()
		{
			return IsNull(tablePvReg.C66Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC66Null()
		{
			this[tablePvReg.C66Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC67Null()
		{
			return IsNull(tablePvReg.C67Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC67Null()
		{
			this[tablePvReg.C67Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC68Null()
		{
			return IsNull(tablePvReg.C68Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC68Null()
		{
			this[tablePvReg.C68Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC69Null()
		{
			return IsNull(tablePvReg.C69Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC69Null()
		{
			this[tablePvReg.C69Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC70Null()
		{
			return IsNull(tablePvReg.C70Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC70Null()
		{
			this[tablePvReg.C70Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC71Null()
		{
			return IsNull(tablePvReg.C71Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC71Null()
		{
			this[tablePvReg.C71Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC72Null()
		{
			return IsNull(tablePvReg.C72Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC72Null()
		{
			this[tablePvReg.C72Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsC73Null()
		{
			return IsNull(tablePvReg.C73Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC73Null()
		{
			this[tablePvReg.C73Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC74Null()
		{
			return IsNull(tablePvReg.C74Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC74Null()
		{
			this[tablePvReg.C74Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC42Null()
		{
			return IsNull(tablePvReg.C42Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetC42Null()
		{
			this[tablePvReg.C42Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsC43Null()
		{
			return IsNull(tablePvReg.C43Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC43Null()
		{
			this[tablePvReg.C43Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsK1Null()
		{
			return IsNull(tablePvReg.K1Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK1Null()
		{
			this[tablePvReg.K1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsK2Null()
		{
			return IsNull(tablePvReg.K2Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetK2Null()
		{
			this[tablePvReg.K2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsK3Null()
		{
			return IsNull(tablePvReg.K3Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetK3Null()
		{
			this[tablePvReg.K3Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsK4Null()
		{
			return IsNull(tablePvReg.K4Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK4Null()
		{
			this[tablePvReg.K4Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsK5Null()
		{
			return IsNull(tablePvReg.K5Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK5Null()
		{
			this[tablePvReg.K5Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsK6Null()
		{
			return IsNull(tablePvReg.K6Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK6Null()
		{
			this[tablePvReg.K6Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsK7Null()
		{
			return IsNull(tablePvReg.K7Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetK7Null()
		{
			this[tablePvReg.K7Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsK8Null()
		{
			return IsNull(tablePvReg.K8Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetK8Null()
		{
			this[tablePvReg.K8Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsK9Null()
		{
			return IsNull(tablePvReg.K9Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK9Null()
		{
			this[tablePvReg.K9Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsK10Null()
		{
			return IsNull(tablePvReg.K10Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK10Null()
		{
			this[tablePvReg.K10Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsK11Null()
		{
			return IsNull(tablePvReg.K11Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK11Null()
		{
			this[tablePvReg.K11Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsK12Null()
		{
			return IsNull(tablePvReg.K12Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetK12Null()
		{
			this[tablePvReg.K12Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsK13Null()
		{
			return IsNull(tablePvReg.K13Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetK13Null()
		{
			this[tablePvReg.K13Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsK14Null()
		{
			return IsNull(tablePvReg.K14Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetK14Null()
		{
			this[tablePvReg.K14Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsK15Null()
		{
			return IsNull(tablePvReg.K15Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetK15Null()
		{
			this[tablePvReg.K15Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsK16Null()
		{
			return IsNull(tablePvReg.K16Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK16Null()
		{
			this[tablePvReg.K16Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsK17Null()
		{
			return IsNull(tablePvReg.K17Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK17Null()
		{
			this[tablePvReg.K17Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsK18Null()
		{
			return IsNull(tablePvReg.K18Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetK18Null()
		{
			this[tablePvReg.K18Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsK19Null()
		{
			return IsNull(tablePvReg.K19Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetK19Null()
		{
			this[tablePvReg.K19Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsK20Null()
		{
			return IsNull(tablePvReg.K20Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK20Null()
		{
			this[tablePvReg.K20Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsK21Null()
		{
			return IsNull(tablePvReg.K21Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetK21Null()
		{
			this[tablePvReg.K21Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsK22Null()
		{
			return IsNull(tablePvReg.K22Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK22Null()
		{
			this[tablePvReg.K22Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsK23Null()
		{
			return IsNull(tablePvReg.K23Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK23Null()
		{
			this[tablePvReg.K23Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsK24Null()
		{
			return IsNull(tablePvReg.K24Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK24Null()
		{
			this[tablePvReg.K24Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsK25Null()
		{
			return IsNull(tablePvReg.K25Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK25Null()
		{
			this[tablePvReg.K25Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsK26Null()
		{
			return IsNull(tablePvReg.K26Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetK26Null()
		{
			this[tablePvReg.K26Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsK27Null()
		{
			return IsNull(tablePvReg.K27Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK27Null()
		{
			this[tablePvReg.K27Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsK28Null()
		{
			return IsNull(tablePvReg.K28Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK28Null()
		{
			this[tablePvReg.K28Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsK29Null()
		{
			return IsNull(tablePvReg.K29Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK29Null()
		{
			this[tablePvReg.K29Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsK30Null()
		{
			return IsNull(tablePvReg.K30Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK30Null()
		{
			this[tablePvReg.K30Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsK31Null()
		{
			return IsNull(tablePvReg.K31Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetK31Null()
		{
			this[tablePvReg.K31Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsK32Null()
		{
			return IsNull(tablePvReg.K32Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetK32Null()
		{
			this[tablePvReg.K32Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class J_RegRow : DataRow
	{
		private J_RegDataTable tableJ_Reg;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Id
		{
			get
			{
				return Conversions.ToString(this[tableJ_Reg.IdColumn]);
			}
			set
			{
				this[tableJ_Reg.IdColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MemId
		{
			get
			{
				return Conversions.ToString(this[tableJ_Reg.MemIdColumn]);
			}
			set
			{
				this[tableJ_Reg.MemIdColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string JSrno
		{
			get
			{
				return Conversions.ToString(this[tableJ_Reg.JSrnoColumn]);
			}
			set
			{
				this[tableJ_Reg.JSrnoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string MClass
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableJ_Reg.MClassColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MClass' in table 'J Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableJ_Reg.MClassColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MemName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableJ_Reg.MemNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName' in table 'J Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableJ_Reg.MemNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RAddress
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableJ_Reg.RAddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'RAddress' in table 'J Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableJ_Reg.RAddressColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ISrno
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableJ_Reg.ISrnoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ISrno' in table 'J Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableJ_Reg.ISrnoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string PAddress
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableJ_Reg.PAddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PAddress' in table 'J Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableJ_Reg.PAddressColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string MemName1
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableJ_Reg.MemName1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName1' in table 'J Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableJ_Reg.MemName1Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string MemName2
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableJ_Reg.MemName2Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName2' in table 'J Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableJ_Reg.MemName2Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string MemName3
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableJ_Reg.MemName3Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName3' in table 'J Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableJ_Reg.MemName3Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal J_RegRow(DataRowBuilder rb)
			: base(rb)
		{
			tableJ_Reg = (J_RegDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMClassNull()
		{
			return IsNull(tableJ_Reg.MClassColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMClassNull()
		{
			this[tableJ_Reg.MClassColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemNameNull()
		{
			return IsNull(tableJ_Reg.MemNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemNameNull()
		{
			this[tableJ_Reg.MemNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsRAddressNull()
		{
			return IsNull(tableJ_Reg.RAddressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRAddressNull()
		{
			this[tableJ_Reg.RAddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsISrnoNull()
		{
			return IsNull(tableJ_Reg.ISrnoColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetISrnoNull()
		{
			this[tableJ_Reg.ISrnoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPAddressNull()
		{
			return IsNull(tableJ_Reg.PAddressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPAddressNull()
		{
			this[tableJ_Reg.PAddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemName1Null()
		{
			return IsNull(tableJ_Reg.MemName1Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemName1Null()
		{
			this[tableJ_Reg.MemName1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemName2Null()
		{
			return IsNull(tableJ_Reg.MemName2Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetMemName2Null()
		{
			this[tableJ_Reg.MemName2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemName3Null()
		{
			return IsNull(tableJ_Reg.MemName3Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemName3Null()
		{
			this[tableJ_Reg.MemName3Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class IRRow : DataRow
	{
		private IRDataTable tableIR;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC1
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC1' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DC2
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC2Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC2' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC2Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC3
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC3Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC3' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC3Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC4
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC4Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC4' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC4Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC5
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC5Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC5' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC5Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DC6
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC6Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC6' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC6Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC7
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC7Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC7' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC7Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DC8
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC8Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC8' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC8Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC9
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC9Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC9' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC9Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC10
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC10Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC10' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC10Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DC11
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC11Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC11' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC11Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DC12
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC12Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC12' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC12Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DC13
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC13Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC13' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC13Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC14
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC14Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC14' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC14Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC15
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC15Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC15' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC15Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC16
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC16Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC16' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC16Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC17
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC17Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC17' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC17Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC18
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC18Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC18' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC18Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DC19
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC19Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC19' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC19Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC20
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC20Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC20' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC20Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC21
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC21Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC21' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC21Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DC22
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC22Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC22' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC22Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC23
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC23Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC23' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC23Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DC24
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC24Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC24' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC24Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DC25
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC25Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC25' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC25Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC26
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC26Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC26' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC26Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC27
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC27Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC27' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC27Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC28
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC28Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC28' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC28Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC29
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC29Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC29' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC29Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC30
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC30Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC30' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC30Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC31
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC31Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC31' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC31Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DC32
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC32Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC32' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC32Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DC33
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC33Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC33' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC33Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DC34
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC34Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC34' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC34Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC35
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC35Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC35' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC35Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC36
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC36Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC36' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC36Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DC37
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC37Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC37' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC37Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC38
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC38Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC38' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC38Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC39
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC39Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC39' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC39Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC40
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC40Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC40' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC40Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC41
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC41Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC41' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC41Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC42
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC42Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC42' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC42Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DC43
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC43Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC43' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC43Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DC44
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC44Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC44' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC44Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC45
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC45Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC45' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC45Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC46
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC46Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC46' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC46Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DC47
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableIR.DC47Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DC47' in table 'IR' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableIR.DC47Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal IRRow(DataRowBuilder rb)
			: base(rb)
		{
			tableIR = (IRDataTable)Table;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC1Null()
		{
			return IsNull(tableIR.DC1Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC1Null()
		{
			this[tableIR.DC1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC2Null()
		{
			return IsNull(tableIR.DC2Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC2Null()
		{
			this[tableIR.DC2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC3Null()
		{
			return IsNull(tableIR.DC3Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC3Null()
		{
			this[tableIR.DC3Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC4Null()
		{
			return IsNull(tableIR.DC4Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC4Null()
		{
			this[tableIR.DC4Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC5Null()
		{
			return IsNull(tableIR.DC5Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC5Null()
		{
			this[tableIR.DC5Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC6Null()
		{
			return IsNull(tableIR.DC6Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC6Null()
		{
			this[tableIR.DC6Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC7Null()
		{
			return IsNull(tableIR.DC7Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC7Null()
		{
			this[tableIR.DC7Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC8Null()
		{
			return IsNull(tableIR.DC8Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC8Null()
		{
			this[tableIR.DC8Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC9Null()
		{
			return IsNull(tableIR.DC9Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC9Null()
		{
			this[tableIR.DC9Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC10Null()
		{
			return IsNull(tableIR.DC10Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC10Null()
		{
			this[tableIR.DC10Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC11Null()
		{
			return IsNull(tableIR.DC11Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC11Null()
		{
			this[tableIR.DC11Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC12Null()
		{
			return IsNull(tableIR.DC12Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC12Null()
		{
			this[tableIR.DC12Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC13Null()
		{
			return IsNull(tableIR.DC13Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC13Null()
		{
			this[tableIR.DC13Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC14Null()
		{
			return IsNull(tableIR.DC14Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC14Null()
		{
			this[tableIR.DC14Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC15Null()
		{
			return IsNull(tableIR.DC15Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC15Null()
		{
			this[tableIR.DC15Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC16Null()
		{
			return IsNull(tableIR.DC16Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC16Null()
		{
			this[tableIR.DC16Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC17Null()
		{
			return IsNull(tableIR.DC17Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC17Null()
		{
			this[tableIR.DC17Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC18Null()
		{
			return IsNull(tableIR.DC18Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC18Null()
		{
			this[tableIR.DC18Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC19Null()
		{
			return IsNull(tableIR.DC19Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC19Null()
		{
			this[tableIR.DC19Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC20Null()
		{
			return IsNull(tableIR.DC20Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC20Null()
		{
			this[tableIR.DC20Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC21Null()
		{
			return IsNull(tableIR.DC21Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC21Null()
		{
			this[tableIR.DC21Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC22Null()
		{
			return IsNull(tableIR.DC22Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC22Null()
		{
			this[tableIR.DC22Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC23Null()
		{
			return IsNull(tableIR.DC23Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC23Null()
		{
			this[tableIR.DC23Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC24Null()
		{
			return IsNull(tableIR.DC24Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC24Null()
		{
			this[tableIR.DC24Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC25Null()
		{
			return IsNull(tableIR.DC25Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC25Null()
		{
			this[tableIR.DC25Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC26Null()
		{
			return IsNull(tableIR.DC26Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC26Null()
		{
			this[tableIR.DC26Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC27Null()
		{
			return IsNull(tableIR.DC27Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC27Null()
		{
			this[tableIR.DC27Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC28Null()
		{
			return IsNull(tableIR.DC28Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC28Null()
		{
			this[tableIR.DC28Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC29Null()
		{
			return IsNull(tableIR.DC29Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC29Null()
		{
			this[tableIR.DC29Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC30Null()
		{
			return IsNull(tableIR.DC30Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC30Null()
		{
			this[tableIR.DC30Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC31Null()
		{
			return IsNull(tableIR.DC31Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC31Null()
		{
			this[tableIR.DC31Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC32Null()
		{
			return IsNull(tableIR.DC32Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC32Null()
		{
			this[tableIR.DC32Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC33Null()
		{
			return IsNull(tableIR.DC33Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC33Null()
		{
			this[tableIR.DC33Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC34Null()
		{
			return IsNull(tableIR.DC34Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC34Null()
		{
			this[tableIR.DC34Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC35Null()
		{
			return IsNull(tableIR.DC35Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC35Null()
		{
			this[tableIR.DC35Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC36Null()
		{
			return IsNull(tableIR.DC36Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC36Null()
		{
			this[tableIR.DC36Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC37Null()
		{
			return IsNull(tableIR.DC37Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC37Null()
		{
			this[tableIR.DC37Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC38Null()
		{
			return IsNull(tableIR.DC38Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC38Null()
		{
			this[tableIR.DC38Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC39Null()
		{
			return IsNull(tableIR.DC39Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC39Null()
		{
			this[tableIR.DC39Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC40Null()
		{
			return IsNull(tableIR.DC40Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC40Null()
		{
			this[tableIR.DC40Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC41Null()
		{
			return IsNull(tableIR.DC41Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC41Null()
		{
			this[tableIR.DC41Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC42Null()
		{
			return IsNull(tableIR.DC42Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC42Null()
		{
			this[tableIR.DC42Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC43Null()
		{
			return IsNull(tableIR.DC43Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC43Null()
		{
			this[tableIR.DC43Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC44Null()
		{
			return IsNull(tableIR.DC44Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC44Null()
		{
			this[tableIR.DC44Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC45Null()
		{
			return IsNull(tableIR.DC45Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC45Null()
		{
			this[tableIR.DC45Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC46Null()
		{
			return IsNull(tableIR.DC46Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC46Null()
		{
			this[tableIR.DC46Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC47Null()
		{
			return IsNull(tableIR.DC47Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC47Null()
		{
			this[tableIR.DC47Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class InvestRow : DataRow
	{
		private InvestDataTable tableInvest;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string InvSrno
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableInvest.InvSrnoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'InvSrno' in table 'Invest' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableInvest.InvSrnoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PurDate
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableInvest.PurDateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PurDate' in table 'Invest' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableInvest.PurDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PurNo
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableInvest.PurNoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PurNo' in table 'Invest' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableInvest.PurNoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string PurPart
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableInvest.PurPartColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PurPart' in table 'Invest' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableInvest.PurPartColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PurPrice
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableInvest.PurPriceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PurPrice' in table 'Invest' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableInvest.PurPriceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PurTotal
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableInvest.PurTotalColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PurTotal' in table 'Invest' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableInvest.PurTotalColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SaleDate
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableInvest.SaleDateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SaleDate' in table 'Invest' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableInvest.SaleDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SaleNo
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableInvest.SaleNoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SaleNo' in table 'Invest' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableInvest.SaleNoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SalePart
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableInvest.SalePartColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SalePart' in table 'Invest' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableInvest.SalePartColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string SalePrice
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableInvest.SalePriceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SalePrice' in table 'Invest' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableInvest.SalePriceColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string SaleTotal
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableInvest.SaleTotalColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SaleTotal' in table 'Invest' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableInvest.SaleTotalColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string IntDate
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableInvest.IntDateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'IntDate' in table 'Invest' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableInvest.IntDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string IntEarned
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableInvest.IntEarnedColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'IntEarned' in table 'Invest' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableInvest.IntEarnedColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string IntAccrued
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableInvest.IntAccruedColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'IntAccrued' in table 'Invest' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableInvest.IntAccruedColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string IntTax
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableInvest.IntTaxColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'IntTax' in table 'Invest' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableInvest.IntTaxColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string IntTotal
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableInvest.IntTotalColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'IntTotal' in table 'Invest' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableInvest.IntTotalColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal InvestRow(DataRowBuilder rb)
			: base(rb)
		{
			tableInvest = (InvestDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsInvSrnoNull()
		{
			return IsNull(tableInvest.InvSrnoColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetInvSrnoNull()
		{
			this[tableInvest.InvSrnoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPurDateNull()
		{
			return IsNull(tableInvest.PurDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPurDateNull()
		{
			this[tableInvest.PurDateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPurNoNull()
		{
			return IsNull(tableInvest.PurNoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPurNoNull()
		{
			this[tableInvest.PurNoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPurPartNull()
		{
			return IsNull(tableInvest.PurPartColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPurPartNull()
		{
			this[tableInvest.PurPartColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPurPriceNull()
		{
			return IsNull(tableInvest.PurPriceColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetPurPriceNull()
		{
			this[tableInvest.PurPriceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPurTotalNull()
		{
			return IsNull(tableInvest.PurTotalColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetPurTotalNull()
		{
			this[tableInvest.PurTotalColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSaleDateNull()
		{
			return IsNull(tableInvest.SaleDateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSaleDateNull()
		{
			this[tableInvest.SaleDateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSaleNoNull()
		{
			return IsNull(tableInvest.SaleNoColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSaleNoNull()
		{
			this[tableInvest.SaleNoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSalePartNull()
		{
			return IsNull(tableInvest.SalePartColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSalePartNull()
		{
			this[tableInvest.SalePartColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSalePriceNull()
		{
			return IsNull(tableInvest.SalePriceColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSalePriceNull()
		{
			this[tableInvest.SalePriceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSaleTotalNull()
		{
			return IsNull(tableInvest.SaleTotalColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSaleTotalNull()
		{
			this[tableInvest.SaleTotalColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsIntDateNull()
		{
			return IsNull(tableInvest.IntDateColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetIntDateNull()
		{
			this[tableInvest.IntDateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsIntEarnedNull()
		{
			return IsNull(tableInvest.IntEarnedColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetIntEarnedNull()
		{
			this[tableInvest.IntEarnedColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsIntAccruedNull()
		{
			return IsNull(tableInvest.IntAccruedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIntAccruedNull()
		{
			this[tableInvest.IntAccruedColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsIntTaxNull()
		{
			return IsNull(tableInvest.IntTaxColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIntTaxNull()
		{
			this[tableInvest.IntTaxColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsIntTotalNull()
		{
			return IsNull(tableInvest.IntTotalColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIntTotalNull()
		{
			this[tableInvest.IntTotalColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class PvRegRowChangeEvent : EventArgs
	{
		private PvRegRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public PvRegRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public PvRegRowChangeEvent(PvRegRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class J_RegRowChangeEvent : EventArgs
	{
		private J_RegRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public J_RegRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public J_RegRowChangeEvent(J_RegRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class IRRowChangeEvent : EventArgs
	{
		private IRRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public IRRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public IRRowChangeEvent(IRRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class InvestRowChangeEvent : EventArgs
	{
		private InvestRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public InvestRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public InvestRowChangeEvent(InvestRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private PvRegDataTable tablePvReg;

	private J_RegDataTable tableJ_Reg;

	private IRDataTable tableIR;

	private InvestDataTable tableInvest;

	private SchemaSerializationMode _schemaSerializationMode;

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Browsable(false)]
	public PvRegDataTable PvReg => tablePvReg;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(false)]
	[DebuggerNonUserCode]
	public J_RegDataTable J_Reg => tableJ_Reg;

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Browsable(false)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public IRDataTable IR => tableIR;

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public InvestDataTable Invest => tableInvest;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[Browsable(true)]
	public override SchemaSerializationMode SchemaSerializationMode
	{
		get
		{
			return _schemaSerializationMode;
		}
		set
		{
			_schemaSerializationMode = value;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	public new DataTableCollection Tables => base.Tables;

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[DebuggerNonUserCode]
	public new DataRelationCollection Relations => base.Relations;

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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	public RegDataSet()
	{
		__ENCAddToList(this);
		_schemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		BeginInit();
		InitClass();
		CollectionChangeEventHandler value = SchemaChanged;
		base.Tables.CollectionChanged += value;
		base.Relations.CollectionChanged += value;
		EndInit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected RegDataSet(SerializationInfo info, StreamingContext context)
		: base(info, context, ConstructSchema: false)
	{
		__ENCAddToList(this);
		_schemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		if (IsBinarySerialized(info, context))
		{
			InitVars(initTable: false);
			CollectionChangeEventHandler value = SchemaChanged;
			Tables.CollectionChanged += value;
			Relations.CollectionChanged += value;
			return;
		}
		string s = Conversions.ToString(info.GetValue("XmlSchema", typeof(string)));
		if (DetermineSchemaSerializationMode(info, context) == SchemaSerializationMode.IncludeSchema)
		{
			DataSet dataSet = new DataSet();
			dataSet.ReadXmlSchema(new XmlTextReader(new StringReader(s)));
			if (dataSet.Tables["PvReg"] != null)
			{
				base.Tables.Add(new PvRegDataTable(dataSet.Tables["PvReg"]));
			}
			if (dataSet.Tables["J Reg"] != null)
			{
				base.Tables.Add(new J_RegDataTable(dataSet.Tables["J Reg"]));
			}
			if (dataSet.Tables["IR"] != null)
			{
				base.Tables.Add(new IRDataTable(dataSet.Tables["IR"]));
			}
			if (dataSet.Tables["Invest"] != null)
			{
				base.Tables.Add(new InvestDataTable(dataSet.Tables["Invest"]));
			}
			DataSetName = dataSet.DataSetName;
			Prefix = dataSet.Prefix;
			Namespace = dataSet.Namespace;
			Locale = dataSet.Locale;
			CaseSensitive = dataSet.CaseSensitive;
			EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXmlSchema(new XmlTextReader(new StringReader(s)));
		}
		GetSerializationData(info, context);
		CollectionChangeEventHandler value2 = SchemaChanged;
		base.Tables.CollectionChanged += value2;
		Relations.CollectionChanged += value2;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	protected override void InitializeDerivedDataSet()
	{
		BeginInit();
		InitClass();
		EndInit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public override DataSet Clone()
	{
		RegDataSet regDataSet = (RegDataSet)base.Clone();
		regDataSet.InitVars();
		regDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return regDataSet;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	protected override bool ShouldSerializeTables()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override bool ShouldSerializeRelations()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override void ReadXmlSerializable(XmlReader reader)
	{
		if (DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema)
		{
			Reset();
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(reader);
			if (dataSet.Tables["PvReg"] != null)
			{
				base.Tables.Add(new PvRegDataTable(dataSet.Tables["PvReg"]));
			}
			if (dataSet.Tables["J Reg"] != null)
			{
				base.Tables.Add(new J_RegDataTable(dataSet.Tables["J Reg"]));
			}
			if (dataSet.Tables["IR"] != null)
			{
				base.Tables.Add(new IRDataTable(dataSet.Tables["IR"]));
			}
			if (dataSet.Tables["Invest"] != null)
			{
				base.Tables.Add(new InvestDataTable(dataSet.Tables["Invest"]));
			}
			DataSetName = dataSet.DataSetName;
			Prefix = dataSet.Prefix;
			Namespace = dataSet.Namespace;
			Locale = dataSet.Locale;
			CaseSensitive = dataSet.CaseSensitive;
			EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXml(reader);
			InitVars();
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	protected override XmlSchema GetSchemaSerializable()
	{
		MemoryStream memoryStream = new MemoryStream();
		WriteXmlSchema(new XmlTextWriter(memoryStream, null));
		memoryStream.Position = 0L;
		return XmlSchema.Read(new XmlTextReader(memoryStream), null);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal void InitVars()
	{
		InitVars(initTable: true);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal void InitVars(bool initTable)
	{
		tablePvReg = (PvRegDataTable)base.Tables["PvReg"];
		if (initTable && tablePvReg != null)
		{
			tablePvReg.InitVars();
		}
		tableJ_Reg = (J_RegDataTable)base.Tables["J Reg"];
		if (initTable && tableJ_Reg != null)
		{
			tableJ_Reg.InitVars();
		}
		tableIR = (IRDataTable)base.Tables["IR"];
		if (initTable && tableIR != null)
		{
			tableIR.InitVars();
		}
		tableInvest = (InvestDataTable)base.Tables["Invest"];
		if (initTable && tableInvest != null)
		{
			tableInvest.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		DataSetName = "RegDataSet";
		Prefix = "";
		Namespace = "http://tempuri.org/RegDataSet.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tablePvReg = new PvRegDataTable();
		base.Tables.Add(tablePvReg);
		tableJ_Reg = new J_RegDataTable();
		base.Tables.Add(tableJ_Reg);
		tableIR = new IRDataTable();
		base.Tables.Add(tableIR);
		tableInvest = new InvestDataTable();
		base.Tables.Add(tableInvest);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private bool ShouldSerializePvReg()
	{
		return false;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private bool ShouldSerializeJ_Reg()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeIR()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeInvest()
	{
		return false;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private void SchemaChanged(object sender, CollectionChangeEventArgs e)
	{
		if (e.Action == CollectionChangeAction.Remove)
		{
			InitVars();
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
	{
		RegDataSet regDataSet = new RegDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = regDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = regDataSet.GetSchemaSerializable();
		if (xs.Contains(schemaSerializable.TargetNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			MemoryStream memoryStream2 = new MemoryStream();
			try
			{
				XmlSchema xmlSchema = null;
				schemaSerializable.Write(memoryStream);
				IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
				while (enumerator.MoveNext())
				{
					xmlSchema = (XmlSchema)enumerator.Current;
					memoryStream2.SetLength(0L);
					xmlSchema.Write(memoryStream2);
					if (memoryStream.Length == memoryStream2.Length)
					{
						memoryStream.Position = 0L;
						memoryStream2.Position = 0L;
						while ((memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte()) ? true : false)
						{
						}
						if (memoryStream.Position == memoryStream.Length)
						{
							return xmlSchemaComplexType;
						}
					}
				}
			}
			finally
			{
				memoryStream?.Close();
				memoryStream2?.Close();
			}
		}
		xs.Add(schemaSerializable);
		return xmlSchemaComplexType;
	}
}
