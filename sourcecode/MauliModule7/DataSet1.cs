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
[ToolboxItem(true)]
[DesignerCategory("code")]
[XmlRoot("DataSet1")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
[HelpKeyword("vs.data.DataSet")]
public class DataSet1 : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void Sink_FundRowChangeEventHandler(object sender, Sink_FundRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void J_RegRowChangeEventHandler(object sender, J_RegRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ShareRowChangeEventHandler(object sender, ShareRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void NomineeRowChangeEventHandler(object sender, NomineeRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void DataTable4RowChangeEventHandler(object sender, DataTable4RowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void I_RegRowChangeEventHandler(object sender, I_RegRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void InvestRowChangeEventHandler(object sender, InvestRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void IRRowChangeEventHandler(object sender, IRRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void DATATABLE1RowChangeEventHandler(object sender, DATATABLE1RowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class Sink_FundDataTable : TypedTableBase<Sink_FundRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnMemId;

		private DataColumn columnSFDate;

		private DataColumn columnSFno;

		private DataColumn columnCont;

		private DataColumn columnSFTotal;

		private DataColumn columnCDOI;

		private DataColumn columnCSRNO;

		private DataColumn columnCamount;

		private DataColumn columnRemark;

		private DataColumn columnMemName;

		private DataColumn columnMemRegn;

		private DataColumn columnFlatNo;

		private DataColumn _columnMember_CostofFlat;

		private DataColumn _columnMember_Constcost;

		private DataColumn columnSFCont;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemIdColumn => columnMemId;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SFDateColumn => columnSFDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SFnoColumn => columnSFno;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ContColumn => columnCont;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SFTotalColumn => columnSFTotal;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CDOIColumn => columnCDOI;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn CSRNOColumn => columnCSRNO;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn CamountColumn => columnCamount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn RemarkColumn => columnRemark;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemNameColumn => columnMemName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MemRegnColumn => columnMemRegn;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn FlatNoColumn => columnFlatNo;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn _Member_CostofFlatColumn => _columnMember_CostofFlat;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn _Member_ConstcostColumn => _columnMember_Constcost;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SFContColumn => columnSFCont;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Sink_FundRow this[int index] => (Sink_FundRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event Sink_FundRowChangeEventHandler Sink_FundRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event Sink_FundRowChangeEventHandler Sink_FundRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event Sink_FundRowChangeEventHandler Sink_FundRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event Sink_FundRowChangeEventHandler Sink_FundRowDeleted;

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
		public Sink_FundDataTable()
		{
			__ENCAddToList(this);
			TableName = "Sink Fund";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal Sink_FundDataTable(DataTable table)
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
		protected Sink_FundDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void AddSink_FundRow(Sink_FundRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Sink_FundRow AddSink_FundRow(string MemId, string SFDate, string SFno, string Cont, string SFTotal, string CDOI, string CSRNO, string Camount, string Remark, string MemName, string MemRegn, string FlatNo, string _Member_CostofFlat, string _Member_Constcost, string SFCont)
		{
			Sink_FundRow sink_FundRow = (Sink_FundRow)NewRow();
			object[] itemArray = new object[15]
			{
				MemId, SFDate, SFno, Cont, SFTotal, CDOI, CSRNO, Camount, Remark, MemName,
				MemRegn, FlatNo, _Member_CostofFlat, _Member_Constcost, SFCont
			};
			sink_FundRow.ItemArray = itemArray;
			Rows.Add(sink_FundRow);
			return sink_FundRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			Sink_FundDataTable sink_FundDataTable = (Sink_FundDataTable)base.Clone();
			sink_FundDataTable.InitVars();
			return sink_FundDataTable;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new Sink_FundDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnMemId = base.Columns["MemId"];
			columnSFDate = base.Columns["SFDate"];
			columnSFno = base.Columns["SFno"];
			columnCont = base.Columns["Cont"];
			columnSFTotal = base.Columns["SFTotal"];
			columnCDOI = base.Columns["CDOI"];
			columnCSRNO = base.Columns["CSRNO"];
			columnCamount = base.Columns["Camount"];
			columnRemark = base.Columns["Remark"];
			columnMemName = base.Columns["MemName"];
			columnMemRegn = base.Columns["MemRegn"];
			columnFlatNo = base.Columns["FlatNo"];
			_columnMember_CostofFlat = base.Columns["Member.CostofFlat"];
			_columnMember_Constcost = base.Columns["Member.Constcost"];
			columnSFCont = base.Columns["SFCont"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnMemId = new DataColumn("MemId", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemId);
			columnSFDate = new DataColumn("SFDate", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSFDate);
			columnSFno = new DataColumn("SFno", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSFno);
			columnCont = new DataColumn("Cont", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCont);
			columnSFTotal = new DataColumn("SFTotal", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSFTotal);
			columnCDOI = new DataColumn("CDOI", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCDOI);
			columnCSRNO = new DataColumn("CSRNO", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCSRNO);
			columnCamount = new DataColumn("Camount", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCamount);
			columnRemark = new DataColumn("Remark", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRemark);
			columnMemName = new DataColumn("MemName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName);
			columnMemRegn = new DataColumn("MemRegn", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemRegn);
			columnFlatNo = new DataColumn("FlatNo", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnFlatNo);
			_columnMember_CostofFlat = new DataColumn("Member.CostofFlat", typeof(string), null, MappingType.Element);
			_columnMember_CostofFlat.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "_columnMember_CostofFlat");
			_columnMember_CostofFlat.ExtendedProperties.Add("Generator_UserColumnName", "Member.CostofFlat");
			base.Columns.Add(_columnMember_CostofFlat);
			_columnMember_Constcost = new DataColumn("Member.Constcost", typeof(string), null, MappingType.Element);
			_columnMember_Constcost.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "_columnMember_Constcost");
			_columnMember_Constcost.ExtendedProperties.Add("Generator_UserColumnName", "Member.Constcost");
			base.Columns.Add(_columnMember_Constcost);
			columnSFCont = new DataColumn("SFCont", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSFCont);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public Sink_FundRow NewSink_FundRow()
		{
			return (Sink_FundRow)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new Sink_FundRow(builder);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(Sink_FundRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (Sink_FundRowChanged != null)
			{
				Sink_FundRowChanged?.Invoke(this, new Sink_FundRowChangeEvent((Sink_FundRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (Sink_FundRowChanging != null)
			{
				Sink_FundRowChanging?.Invoke(this, new Sink_FundRowChangeEvent((Sink_FundRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (Sink_FundRowDeleted != null)
			{
				Sink_FundRowDeleted?.Invoke(this, new Sink_FundRowChangeEvent((Sink_FundRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (Sink_FundRowDeleting != null)
			{
				Sink_FundRowDeleting?.Invoke(this, new Sink_FundRowChangeEvent((Sink_FundRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveSink_FundRow(Sink_FundRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DataSet1 dataSet = new DataSet1();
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
			xmlSchemaAttribute.FixedValue = dataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "Sink_FundDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dataSet.GetSchemaSerializable();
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MClassColumn => columnMClass;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemNameColumn => columnMemName;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn RAddressColumn => columnRAddress;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ISrnoColumn => columnISrno;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[Browsable(false)]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public J_RegDataTable()
		{
			__ENCAddToList(this);
			TableName = "J Reg";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (J_RegRowChanging != null)
			{
				J_RegRowChanging?.Invoke(this, new J_RegRowChangeEvent((J_RegRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (J_RegRowDeleted != null)
			{
				J_RegRowDeleted?.Invoke(this, new J_RegRowChangeEvent((J_RegRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (J_RegRowDeleting != null)
			{
				J_RegRowDeleting?.Invoke(this, new J_RegRowChangeEvent((J_RegRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveJ_RegRow(J_RegRow row)
		{
			Rows.Remove(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DataSet1 dataSet = new DataSet1();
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
			xmlSchemaAttribute.FixedValue = dataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "J_RegDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dataSet.GetSchemaSerializable();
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
	public class ShareDataTable : TypedTableBase<ShareRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnId;

		private DataColumn columnMemId;

		private DataColumn columnSsrno;

		private DataColumn columnScertno;

		private DataColumn columnSDOI;

		private DataColumn columnSharefrom;

		private DataColumn columnShareto;

		private DataColumn columnSdop;

		private DataColumn columnSamount;

		private DataColumn columnSharetrf;

		private DataColumn columnsamountbal;

		private DataColumn columnsrnotrf;

		private DataColumn columnMemRegn;

		private DataColumn columnMemName;

		private DataColumn columnRAddress;

		private DataColumn columnSpart;

		private DataColumn columnMemName1;

		private DataColumn columnMemName2;

		private DataColumn columnMemName3;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IdColumn => columnId;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemIdColumn => columnMemId;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SsrnoColumn => columnSsrno;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn ScertnoColumn => columnScertno;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SDOIColumn => columnSDOI;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SharefromColumn => columnSharefrom;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SharetoColumn => columnShareto;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SdopColumn => columnSdop;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SamountColumn => columnSamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SharetrfColumn => columnSharetrf;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn samountbalColumn => columnsamountbal;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn srnotrfColumn => columnsrnotrf;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemRegnColumn => columnMemRegn;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemNameColumn => columnMemName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RAddressColumn => columnRAddress;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SpartColumn => columnSpart;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemName1Column => columnMemName1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MemName2Column => columnMemName2;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemName3Column => columnMemName3;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public ShareRow this[int index] => (ShareRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event ShareRowChangeEventHandler ShareRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event ShareRowChangeEventHandler ShareRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event ShareRowChangeEventHandler ShareRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event ShareRowChangeEventHandler ShareRowDeleted;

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
		public ShareDataTable()
		{
			__ENCAddToList(this);
			TableName = "Share";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal ShareDataTable(DataTable table)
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
		protected ShareDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void AddShareRow(ShareRow row)
		{
			Rows.Add(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public ShareRow AddShareRow(string Id, string MemId, string Ssrno, string Scertno, string SDOI, string Sharefrom, string Shareto, string Sdop, string Samount, string Sharetrf, string samountbal, string srnotrf, string MemRegn, string MemName, string RAddress, string Spart, string MemName1, string MemName2, string MemName3)
		{
			ShareRow shareRow = (ShareRow)NewRow();
			object[] itemArray = new object[19]
			{
				Id, MemId, Ssrno, Scertno, SDOI, Sharefrom, Shareto, Sdop, Samount, Sharetrf,
				samountbal, srnotrf, MemRegn, MemName, RAddress, Spart, MemName1, MemName2, MemName3
			};
			shareRow.ItemArray = itemArray;
			Rows.Add(shareRow);
			return shareRow;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			ShareDataTable shareDataTable = (ShareDataTable)base.Clone();
			shareDataTable.InitVars();
			return shareDataTable;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new ShareDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnId = base.Columns["Id"];
			columnMemId = base.Columns["MemId"];
			columnSsrno = base.Columns["Ssrno"];
			columnScertno = base.Columns["Scertno"];
			columnSDOI = base.Columns["SDOI"];
			columnSharefrom = base.Columns["Sharefrom"];
			columnShareto = base.Columns["Shareto"];
			columnSdop = base.Columns["Sdop"];
			columnSamount = base.Columns["Samount"];
			columnSharetrf = base.Columns["Sharetrf"];
			columnsamountbal = base.Columns["samountbal"];
			columnsrnotrf = base.Columns["srnotrf"];
			columnMemRegn = base.Columns["MemRegn"];
			columnMemName = base.Columns["MemName"];
			columnRAddress = base.Columns["RAddress"];
			columnSpart = base.Columns["Spart"];
			columnMemName1 = base.Columns["MemName1"];
			columnMemName2 = base.Columns["MemName2"];
			columnMemName3 = base.Columns["MemName3"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnId = new DataColumn("Id", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnId);
			columnMemId = new DataColumn("MemId", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemId);
			columnSsrno = new DataColumn("Ssrno", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSsrno);
			columnScertno = new DataColumn("Scertno", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnScertno);
			columnSDOI = new DataColumn("SDOI", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSDOI);
			columnSharefrom = new DataColumn("Sharefrom", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSharefrom);
			columnShareto = new DataColumn("Shareto", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnShareto);
			columnSdop = new DataColumn("Sdop", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSdop);
			columnSamount = new DataColumn("Samount", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSamount);
			columnSharetrf = new DataColumn("Sharetrf", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSharetrf);
			columnsamountbal = new DataColumn("samountbal", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnsamountbal);
			columnsrnotrf = new DataColumn("srnotrf", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnsrnotrf);
			columnMemRegn = new DataColumn("MemRegn", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemRegn);
			columnMemName = new DataColumn("MemName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName);
			columnRAddress = new DataColumn("RAddress", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRAddress);
			columnSpart = new DataColumn("Spart", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSpart);
			columnMemName1 = new DataColumn("MemName1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName1);
			columnMemName2 = new DataColumn("MemName2", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName2);
			columnMemName3 = new DataColumn("MemName3", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName3);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ShareRow NewShareRow()
		{
			return (ShareRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ShareRow(builder);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(ShareRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (ShareRowChanged != null)
			{
				ShareRowChanged?.Invoke(this, new ShareRowChangeEvent((ShareRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (ShareRowChanging != null)
			{
				ShareRowChanging?.Invoke(this, new ShareRowChangeEvent((ShareRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (ShareRowDeleted != null)
			{
				ShareRowDeleted?.Invoke(this, new ShareRowChangeEvent((ShareRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (ShareRowDeleting != null)
			{
				ShareRowDeleting?.Invoke(this, new ShareRowChangeEvent((ShareRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveShareRow(ShareRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DataSet1 dataSet = new DataSet1();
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
			xmlSchemaAttribute.FixedValue = dataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ShareDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dataSet.GetSchemaSerializable();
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
	public class NomineeDataTable : TypedTableBase<NomineeRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnNsrno;

		private DataColumn columnNDOR;

		private DataColumn columnMemName;

		private DataColumn columnMemName1;

		private DataColumn columnMemName2;

		private DataColumn columnMemName3;

		private DataColumn columnRAddress;

		private DataColumn columnMemRegn;

		private DataColumn columnNName;

		private DataColumn columnNaddress;

		private DataColumn columnNage;

		private DataColumn columnNDOP;

		private DataColumn columnNDOC;

		private DataColumn columnNDOE;

		private DataColumn columnNPART;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn NsrnoColumn => columnNsrno;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn NDORColumn => columnNDOR;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemNameColumn => columnMemName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MemName1Column => columnMemName1;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemName2Column => columnMemName2;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemName3Column => columnMemName3;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn RAddressColumn => columnRAddress;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MemRegnColumn => columnMemRegn;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn NNameColumn => columnNName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NaddressColumn => columnNaddress;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NageColumn => columnNage;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NDOPColumn => columnNDOP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NDOCColumn => columnNDOC;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn NDOEColumn => columnNDOE;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NPARTColumn => columnNPART;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		[DebuggerNonUserCode]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public NomineeRow this[int index] => (NomineeRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event NomineeRowChangeEventHandler NomineeRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event NomineeRowChangeEventHandler NomineeRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event NomineeRowChangeEventHandler NomineeRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event NomineeRowChangeEventHandler NomineeRowDeleted;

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
		public NomineeDataTable()
		{
			__ENCAddToList(this);
			TableName = "Nominee";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal NomineeDataTable(DataTable table)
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
		protected NomineeDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void AddNomineeRow(NomineeRow row)
		{
			Rows.Add(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public NomineeRow AddNomineeRow(string Nsrno, string NDOR, string MemName, string MemName1, string MemName2, string MemName3, string RAddress, string MemRegn, string NName, string Naddress, string Nage, string NDOP, string NDOC, string NDOE, string NPART)
		{
			NomineeRow nomineeRow = (NomineeRow)NewRow();
			object[] itemArray = new object[15]
			{
				Nsrno, NDOR, MemName, MemName1, MemName2, MemName3, RAddress, MemRegn, NName, Naddress,
				Nage, NDOP, NDOC, NDOE, NPART
			};
			nomineeRow.ItemArray = itemArray;
			Rows.Add(nomineeRow);
			return nomineeRow;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			NomineeDataTable nomineeDataTable = (NomineeDataTable)base.Clone();
			nomineeDataTable.InitVars();
			return nomineeDataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new NomineeDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnNsrno = base.Columns["Nsrno"];
			columnNDOR = base.Columns["NDOR"];
			columnMemName = base.Columns["MemName"];
			columnMemName1 = base.Columns["MemName1"];
			columnMemName2 = base.Columns["MemName2"];
			columnMemName3 = base.Columns["MemName3"];
			columnRAddress = base.Columns["RAddress"];
			columnMemRegn = base.Columns["MemRegn"];
			columnNName = base.Columns["NName"];
			columnNaddress = base.Columns["Naddress"];
			columnNage = base.Columns["Nage"];
			columnNDOP = base.Columns["NDOP"];
			columnNDOC = base.Columns["NDOC"];
			columnNDOE = base.Columns["NDOE"];
			columnNPART = base.Columns["NPART"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnNsrno = new DataColumn("Nsrno", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnNsrno);
			columnNDOR = new DataColumn("NDOR", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnNDOR);
			columnMemName = new DataColumn("MemName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName);
			columnMemName1 = new DataColumn("MemName1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName1);
			columnMemName2 = new DataColumn("MemName2", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName2);
			columnMemName3 = new DataColumn("MemName3", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName3);
			columnRAddress = new DataColumn("RAddress", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRAddress);
			columnMemRegn = new DataColumn("MemRegn", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemRegn);
			columnNName = new DataColumn("NName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnNName);
			columnNaddress = new DataColumn("Naddress", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnNaddress);
			columnNage = new DataColumn("Nage", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnNage);
			columnNDOP = new DataColumn("NDOP", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnNDOP);
			columnNDOC = new DataColumn("NDOC", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnNDOC);
			columnNDOE = new DataColumn("NDOE", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnNDOE);
			columnNPART = new DataColumn("NPART", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnNPART);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public NomineeRow NewNomineeRow()
		{
			return (NomineeRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new NomineeRow(builder);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(NomineeRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (NomineeRowChanged != null)
			{
				NomineeRowChanged?.Invoke(this, new NomineeRowChangeEvent((NomineeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (NomineeRowChanging != null)
			{
				NomineeRowChanging?.Invoke(this, new NomineeRowChangeEvent((NomineeRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (NomineeRowDeleted != null)
			{
				NomineeRowDeleted?.Invoke(this, new NomineeRowChangeEvent((NomineeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (NomineeRowDeleting != null)
			{
				NomineeRowDeleting?.Invoke(this, new NomineeRowChangeEvent((NomineeRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveNomineeRow(NomineeRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DataSet1 dataSet = new DataSet1();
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
			xmlSchemaAttribute.FixedValue = dataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "NomineeDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dataSet.GetSchemaSerializable();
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
	public class DataTable4DataTable : TypedTableBase<DataTable4Row>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnPsrno;

		private DataColumn columnsurveyno;

		private DataColumn columncitySurveno;

		private DataColumn columnTenure;

		private DataColumn columnrentpaidyear;

		private DataColumn columnAnnualgrrent;

		private DataColumn columnDisNo;

		private DataColumn columnDisFloor;

		private DataColumn columnOccupancy;

		private DataColumn columnTitalOccupancy;

		private DataColumn columnAnnualRent;

		private DataColumn columncostbldg;

		private DataColumn columncostsize;

		private DataColumn columnDOC;

		private DataColumn columnDOM;

		private DataColumn columnRemark;

		private DataColumn columnMemName;

		private DataColumn columnMemName1;

		private DataColumn columnMemName2;

		private DataColumn columnMemName3;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn PsrnoColumn => columnPsrno;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn surveynoColumn => columnsurveyno;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn citySurvenoColumn => columncitySurveno;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TenureColumn => columnTenure;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn rentpaidyearColumn => columnrentpaidyear;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn AnnualgrrentColumn => columnAnnualgrrent;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DisNoColumn => columnDisNo;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DisFloorColumn => columnDisFloor;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OccupancyColumn => columnOccupancy;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TitalOccupancyColumn => columnTitalOccupancy;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AnnualRentColumn => columnAnnualRent;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn costbldgColumn => columncostbldg;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn costsizeColumn => columncostsize;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DOCColumn => columnDOC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DOMColumn => columnDOM;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn RemarkColumn => columnRemark;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemNameColumn => columnMemName;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemName1Column => columnMemName1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MemName2Column => columnMemName2;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemName3Column => columnMemName3;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataTable4Row this[int index] => (DataTable4Row)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event DataTable4RowChangeEventHandler DataTable4RowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event DataTable4RowChangeEventHandler DataTable4RowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event DataTable4RowChangeEventHandler DataTable4RowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event DataTable4RowChangeEventHandler DataTable4RowDeleted;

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
		public DataTable4DataTable()
		{
			__ENCAddToList(this);
			TableName = "DataTable4";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal DataTable4DataTable(DataTable table)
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
		protected DataTable4DataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void AddDataTable4Row(DataTable4Row row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataTable4Row AddDataTable4Row(string Psrno, string surveyno, string citySurveno, string Tenure, string rentpaidyear, string Annualgrrent, string DisNo, string DisFloor, string Occupancy, string TitalOccupancy, string AnnualRent, string costbldg, string costsize, string DOC, string DOM, string Remark, string MemName, string MemName1, string MemName2, string MemName3)
		{
			DataTable4Row dataTable4Row = (DataTable4Row)NewRow();
			object[] itemArray = new object[20]
			{
				Psrno, surveyno, citySurveno, Tenure, rentpaidyear, Annualgrrent, DisNo, DisFloor, Occupancy, TitalOccupancy,
				AnnualRent, costbldg, costsize, DOC, DOM, Remark, MemName, MemName1, MemName2, MemName3
			};
			dataTable4Row.ItemArray = itemArray;
			Rows.Add(dataTable4Row);
			return dataTable4Row;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			DataTable4DataTable dataTable4DataTable = (DataTable4DataTable)base.Clone();
			dataTable4DataTable.InitVars();
			return dataTable4DataTable;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new DataTable4DataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPsrno = base.Columns["Psrno"];
			columnsurveyno = base.Columns["surveyno"];
			columncitySurveno = base.Columns["citySurveno"];
			columnTenure = base.Columns["Tenure"];
			columnrentpaidyear = base.Columns["rentpaidyear"];
			columnAnnualgrrent = base.Columns["Annualgrrent"];
			columnDisNo = base.Columns["DisNo"];
			columnDisFloor = base.Columns["DisFloor"];
			columnOccupancy = base.Columns["Occupancy"];
			columnTitalOccupancy = base.Columns["TitalOccupancy"];
			columnAnnualRent = base.Columns["AnnualRent"];
			columncostbldg = base.Columns["costbldg"];
			columncostsize = base.Columns["costsize"];
			columnDOC = base.Columns["DOC"];
			columnDOM = base.Columns["DOM"];
			columnRemark = base.Columns["Remark"];
			columnMemName = base.Columns["MemName"];
			columnMemName1 = base.Columns["MemName1"];
			columnMemName2 = base.Columns["MemName2"];
			columnMemName3 = base.Columns["MemName3"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnPsrno = new DataColumn("Psrno", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPsrno);
			columnsurveyno = new DataColumn("surveyno", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnsurveyno);
			columncitySurveno = new DataColumn("citySurveno", typeof(string), null, MappingType.Element);
			base.Columns.Add(columncitySurveno);
			columnTenure = new DataColumn("Tenure", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTenure);
			columnrentpaidyear = new DataColumn("rentpaidyear", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnrentpaidyear);
			columnAnnualgrrent = new DataColumn("Annualgrrent", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnAnnualgrrent);
			columnDisNo = new DataColumn("DisNo", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDisNo);
			columnDisFloor = new DataColumn("DisFloor", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDisFloor);
			columnOccupancy = new DataColumn("Occupancy", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnOccupancy);
			columnTitalOccupancy = new DataColumn("TitalOccupancy", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTitalOccupancy);
			columnAnnualRent = new DataColumn("AnnualRent", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnAnnualRent);
			columncostbldg = new DataColumn("costbldg", typeof(string), null, MappingType.Element);
			base.Columns.Add(columncostbldg);
			columncostsize = new DataColumn("costsize", typeof(string), null, MappingType.Element);
			base.Columns.Add(columncostsize);
			columnDOC = new DataColumn("DOC", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDOC);
			columnDOM = new DataColumn("DOM", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDOM);
			columnRemark = new DataColumn("Remark", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRemark);
			columnMemName = new DataColumn("MemName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName);
			columnMemName1 = new DataColumn("MemName1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName1);
			columnMemName2 = new DataColumn("MemName2", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName2);
			columnMemName3 = new DataColumn("MemName3", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName3);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataTable4Row NewDataTable4Row()
		{
			return (DataTable4Row)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new DataTable4Row(builder);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(DataTable4Row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (DataTable4RowChanged != null)
			{
				DataTable4RowChanged?.Invoke(this, new DataTable4RowChangeEvent((DataTable4Row)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (DataTable4RowChanging != null)
			{
				DataTable4RowChanging?.Invoke(this, new DataTable4RowChangeEvent((DataTable4Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (DataTable4RowDeleted != null)
			{
				DataTable4RowDeleted?.Invoke(this, new DataTable4RowChangeEvent((DataTable4Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (DataTable4RowDeleting != null)
			{
				DataTable4RowDeleting?.Invoke(this, new DataTable4RowChangeEvent((DataTable4Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveDataTable4Row(DataTable4Row row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DataSet1 dataSet = new DataSet1();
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
			xmlSchemaAttribute.FixedValue = dataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "DataTable4DataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dataSet.GetSchemaSerializable();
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
	public class I_RegDataTable : TypedTableBase<I_RegRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnIsrno;

		private DataColumn _columnIreg_MemId;

		private DataColumn columnDTENTPAY;

		private DataColumn columnENTAMT;

		private DataColumn columnMemName;

		private DataColumn columnMemName1;

		private DataColumn columnMemName2;

		private DataColumn columnMemName3;

		private DataColumn columnRAddress;

		private DataColumn columnPAddress;

		private DataColumn columnOCCUPATION;

		private DataColumn columnAge;

		private DataColumn _columnNreg_MemId;

		private DataColumn columnNName;

		private DataColumn columnNaddress;

		private DataColumn columnNDOP;

		private DataColumn columnDOC;

		private DataColumn columnCReason;

		private DataColumn columnremark;

		private DataColumn _columnSreg_MemId;

		private DataColumn columnSDOI;

		private DataColumn columnSharefrom;

		private DataColumn columnShareto;

		private DataColumn columnSamount;

		private DataColumn columnScertno;

		private DataColumn columnSharetrf;

		private DataColumn columnsrnotrf;

		private DataColumn columnsamountbal;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IsrnoColumn => columnIsrno;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn _Ireg_MemIdColumn => _columnIreg_MemId;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DTENTPAYColumn => columnDTENTPAY;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn ENTAMTColumn => columnENTAMT;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemNameColumn => columnMemName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MemName1Column => columnMemName1;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemName2Column => columnMemName2;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemName3Column => columnMemName3;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RAddressColumn => columnRAddress;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PAddressColumn => columnPAddress;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn OCCUPATIONColumn => columnOCCUPATION;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn AgeColumn => columnAge;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn _Nreg_MemIdColumn => _columnNreg_MemId;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NNameColumn => columnNName;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn NaddressColumn => columnNaddress;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn NDOPColumn => columnNDOP;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DOCColumn => columnDOC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CReasonColumn => columnCReason;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn remarkColumn => columnremark;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn _Sreg_MemIdColumn => _columnSreg_MemId;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SDOIColumn => columnSDOI;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SharefromColumn => columnSharefrom;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SharetoColumn => columnShareto;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SamountColumn => columnSamount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ScertnoColumn => columnScertno;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SharetrfColumn => columnSharetrf;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn srnotrfColumn => columnsrnotrf;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn samountbalColumn => columnsamountbal;

		[Browsable(false)]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public I_RegRow this[int index] => (I_RegRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event I_RegRowChangeEventHandler I_RegRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event I_RegRowChangeEventHandler I_RegRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event I_RegRowChangeEventHandler I_RegRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event I_RegRowChangeEventHandler I_RegRowDeleted;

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
		public I_RegDataTable()
		{
			__ENCAddToList(this);
			TableName = "I Reg";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal I_RegDataTable(DataTable table)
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
		protected I_RegDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void AddI_RegRow(I_RegRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public I_RegRow AddI_RegRow(string Isrno, string _Ireg_MemId, string DTENTPAY, string ENTAMT, string MemName, string MemName1, string MemName2, string MemName3, string RAddress, string PAddress, string OCCUPATION, string Age, string _Nreg_MemId, string NName, string Naddress, string NDOP, string DOC, string CReason, string remark, string _Sreg_MemId, string SDOI, string Sharefrom, string Shareto, string Samount, string Scertno, string Sharetrf, string srnotrf, string samountbal)
		{
			I_RegRow i_RegRow = (I_RegRow)NewRow();
			object[] itemArray = new object[28]
			{
				Isrno, _Ireg_MemId, DTENTPAY, ENTAMT, MemName, MemName1, MemName2, MemName3, RAddress, PAddress,
				OCCUPATION, Age, _Nreg_MemId, NName, Naddress, NDOP, DOC, CReason, remark, _Sreg_MemId,
				SDOI, Sharefrom, Shareto, Samount, Scertno, Sharetrf, srnotrf, samountbal
			};
			i_RegRow.ItemArray = itemArray;
			Rows.Add(i_RegRow);
			return i_RegRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			I_RegDataTable i_RegDataTable = (I_RegDataTable)base.Clone();
			i_RegDataTable.InitVars();
			return i_RegDataTable;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new I_RegDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnIsrno = base.Columns["Isrno"];
			_columnIreg_MemId = base.Columns["Ireg.MemId"];
			columnDTENTPAY = base.Columns["DTENTPAY"];
			columnENTAMT = base.Columns["ENTAMT"];
			columnMemName = base.Columns["MemName"];
			columnMemName1 = base.Columns["MemName1"];
			columnMemName2 = base.Columns["MemName2"];
			columnMemName3 = base.Columns["MemName3"];
			columnRAddress = base.Columns["RAddress"];
			columnPAddress = base.Columns["PAddress"];
			columnOCCUPATION = base.Columns["OCCUPATION"];
			columnAge = base.Columns["Age"];
			_columnNreg_MemId = base.Columns["Nreg.MemId"];
			columnNName = base.Columns["NName"];
			columnNaddress = base.Columns["Naddress"];
			columnNDOP = base.Columns["NDOP"];
			columnDOC = base.Columns["DOC"];
			columnCReason = base.Columns["CReason"];
			columnremark = base.Columns["remark"];
			_columnSreg_MemId = base.Columns["Sreg.MemId"];
			columnSDOI = base.Columns["SDOI"];
			columnSharefrom = base.Columns["Sharefrom"];
			columnShareto = base.Columns["Shareto"];
			columnSamount = base.Columns["Samount"];
			columnScertno = base.Columns["Scertno"];
			columnSharetrf = base.Columns["Sharetrf"];
			columnsrnotrf = base.Columns["srnotrf"];
			columnsamountbal = base.Columns["samountbal"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnIsrno = new DataColumn("Isrno", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnIsrno);
			_columnIreg_MemId = new DataColumn("Ireg.MemId", typeof(string), null, MappingType.Element);
			_columnIreg_MemId.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "_columnIreg_MemId");
			_columnIreg_MemId.ExtendedProperties.Add("Generator_UserColumnName", "Ireg.MemId");
			base.Columns.Add(_columnIreg_MemId);
			columnDTENTPAY = new DataColumn("DTENTPAY", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDTENTPAY);
			columnENTAMT = new DataColumn("ENTAMT", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnENTAMT);
			columnMemName = new DataColumn("MemName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName);
			columnMemName1 = new DataColumn("MemName1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName1);
			columnMemName2 = new DataColumn("MemName2", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName2);
			columnMemName3 = new DataColumn("MemName3", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMemName3);
			columnRAddress = new DataColumn("RAddress", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRAddress);
			columnPAddress = new DataColumn("PAddress", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPAddress);
			columnOCCUPATION = new DataColumn("OCCUPATION", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnOCCUPATION);
			columnAge = new DataColumn("Age", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnAge);
			_columnNreg_MemId = new DataColumn("Nreg.MemId", typeof(string), null, MappingType.Element);
			_columnNreg_MemId.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "_columnNreg_MemId");
			_columnNreg_MemId.ExtendedProperties.Add("Generator_UserColumnName", "Nreg.MemId");
			base.Columns.Add(_columnNreg_MemId);
			columnNName = new DataColumn("NName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnNName);
			columnNaddress = new DataColumn("Naddress", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnNaddress);
			columnNDOP = new DataColumn("NDOP", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnNDOP);
			columnDOC = new DataColumn("DOC", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDOC);
			columnCReason = new DataColumn("CReason", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCReason);
			columnremark = new DataColumn("remark", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnremark);
			_columnSreg_MemId = new DataColumn("Sreg.MemId", typeof(string), null, MappingType.Element);
			_columnSreg_MemId.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "_columnSreg_MemId");
			_columnSreg_MemId.ExtendedProperties.Add("Generator_UserColumnName", "Sreg.MemId");
			base.Columns.Add(_columnSreg_MemId);
			columnSDOI = new DataColumn("SDOI", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSDOI);
			columnSharefrom = new DataColumn("Sharefrom", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSharefrom);
			columnShareto = new DataColumn("Shareto", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnShareto);
			columnSamount = new DataColumn("Samount", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSamount);
			columnScertno = new DataColumn("Scertno", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnScertno);
			columnSharetrf = new DataColumn("Sharetrf", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSharetrf);
			columnsrnotrf = new DataColumn("srnotrf", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnsrnotrf);
			columnsamountbal = new DataColumn("samountbal", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnsamountbal);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public I_RegRow NewI_RegRow()
		{
			return (I_RegRow)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new I_RegRow(builder);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(I_RegRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (I_RegRowChanged != null)
			{
				I_RegRowChanged?.Invoke(this, new I_RegRowChangeEvent((I_RegRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (I_RegRowChanging != null)
			{
				I_RegRowChanging?.Invoke(this, new I_RegRowChangeEvent((I_RegRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (I_RegRowDeleted != null)
			{
				I_RegRowDeleted?.Invoke(this, new I_RegRowChangeEvent((I_RegRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (I_RegRowDeleting != null)
			{
				I_RegRowDeleting?.Invoke(this, new I_RegRowChangeEvent((I_RegRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveI_RegRow(I_RegRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DataSet1 dataSet = new DataSet1();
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
			xmlSchemaAttribute.FixedValue = dataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "I_RegDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dataSet.GetSchemaSerializable();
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PurDateColumn => columnPurDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn PurNoColumn => columnPurNo;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn PurPartColumn => columnPurPart;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn PurPriceColumn => columnPurPrice;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn PurTotalColumn => columnPurTotal;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SaleDateColumn => columnSaleDate;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SaleNoColumn => columnSaleNo;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SalePartColumn => columnSalePart;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn IntTotalColumn => columnIntTotal;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		[DebuggerNonUserCode]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public InvestDataTable()
		{
			__ENCAddToList(this);
			TableName = "Invest";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public InvestRow NewInvestRow()
		{
			return (InvestRow)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new InvestRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DataSet1 dataSet = new DataSet1();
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
			xmlSchemaAttribute.FixedValue = dataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "InvestDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dataSet.GetSchemaSerializable();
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC1Column => columnDC1;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC2Column => columnDC2;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC8Column => columnDC8;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC9Column => columnDC9;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC10Column => columnDC10;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC11Column => columnDC11;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC12Column => columnDC12;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC13Column => columnDC13;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC14Column => columnDC14;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC20Column => columnDC20;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC21Column => columnDC21;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC26Column => columnDC26;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC27Column => columnDC27;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC28Column => columnDC28;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC29Column => columnDC29;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC30Column => columnDC30;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC31Column => columnDC31;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC32Column => columnDC32;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DC33Column => columnDC33;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC34Column => columnDC34;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC41Column => columnDC41;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DC42Column => columnDC42;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[Browsable(false)]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public IRDataTable()
		{
			__ENCAddToList(this);
			TableName = "IR";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new IRRow(builder);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (IRRowChanging != null)
			{
				IRRowChanging?.Invoke(this, new IRRowChangeEvent((IRRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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
			DataSet1 dataSet = new DataSet1();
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
			xmlSchemaAttribute.FixedValue = dataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "IRDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dataSet.GetSchemaSerializable();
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
	public class DATATABLE1DataTable : TypedTableBase<DATATABLE1Row>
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn JSrnoColumn => columnJSrno;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MClassColumn => columnMClass;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MemNameColumn => columnMemName;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn RAddressColumn => columnRAddress;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn ISrnoColumn => columnISrno;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn PAddressColumn => columnPAddress;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MemName1Column => columnMemName1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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
		public DATATABLE1Row this[int index] => (DATATABLE1Row)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event DATATABLE1RowChangeEventHandler DATATABLE1RowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event DATATABLE1RowChangeEventHandler DATATABLE1RowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event DATATABLE1RowChangeEventHandler DATATABLE1RowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event DATATABLE1RowChangeEventHandler DATATABLE1RowDeleted;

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
		public DATATABLE1DataTable()
		{
			__ENCAddToList(this);
			TableName = "DataTable1";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal DATATABLE1DataTable(DataTable table)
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
		protected DATATABLE1DataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddDATATABLE1Row(DATATABLE1Row row)
		{
			Rows.Add(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DATATABLE1Row AddDATATABLE1Row(string Id, string MemId, string JSrno, string MClass, string MemName, string RAddress, string ISrno, string PAddress, string MemName1, string MemName2, string MemName3)
		{
			DATATABLE1Row dATATABLE1Row = (DATATABLE1Row)NewRow();
			object[] itemArray = new object[11]
			{
				Id, MemId, JSrno, MClass, MemName, RAddress, ISrno, PAddress, MemName1, MemName2,
				MemName3
			};
			dATATABLE1Row.ItemArray = itemArray;
			Rows.Add(dATATABLE1Row);
			return dATATABLE1Row;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			DATATABLE1DataTable dATATABLE1DataTable = (DATATABLE1DataTable)base.Clone();
			dATATABLE1DataTable.InitVars();
			return dATATABLE1DataTable;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new DATATABLE1DataTable();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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
			ExtendedProperties.Add("Generator_RowClassName", "DATATABLE1Row");
			ExtendedProperties.Add("Generator_RowEvArgName", "DATATABLE1RowChangeEvent");
			ExtendedProperties.Add("Generator_RowEvHandlerName", "DATATABLE1RowChangeEventHandler");
			ExtendedProperties.Add("Generator_TableClassName", "DATATABLE1DataTable");
			ExtendedProperties.Add("Generator_TablePropName", "DATATABLE1");
			ExtendedProperties.Add("Generator_TableVarName", "tableDATATABLE1");
			ExtendedProperties.Add("Generator_UserTableName", "DataTable1");
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DATATABLE1Row NewDATATABLE1Row()
		{
			return (DATATABLE1Row)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new DATATABLE1Row(builder);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(DATATABLE1Row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (DATATABLE1RowChanged != null)
			{
				DATATABLE1RowChanged?.Invoke(this, new DATATABLE1RowChangeEvent((DATATABLE1Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (DATATABLE1RowChanging != null)
			{
				DATATABLE1RowChanging?.Invoke(this, new DATATABLE1RowChangeEvent((DATATABLE1Row)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (DATATABLE1RowDeleted != null)
			{
				DATATABLE1RowDeleted?.Invoke(this, new DATATABLE1RowChangeEvent((DATATABLE1Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (DATATABLE1RowDeleting != null)
			{
				DATATABLE1RowDeleting?.Invoke(this, new DATATABLE1RowChangeEvent((DATATABLE1Row)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveDATATABLE1Row(DATATABLE1Row row)
		{
			Rows.Remove(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			DataSet1 dataSet = new DataSet1();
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
			xmlSchemaAttribute.FixedValue = dataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "DATATABLE1DataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = dataSet.GetSchemaSerializable();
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

	public class Sink_FundRow : DataRow
	{
		private Sink_FundDataTable tableSink_Fund;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MemId
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableSink_Fund.MemIdColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemId' in table 'Sink Fund' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSink_Fund.MemIdColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string SFDate
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableSink_Fund.SFDateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SFDate' in table 'Sink Fund' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSink_Fund.SFDateColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string SFno
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableSink_Fund.SFnoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SFno' in table 'Sink Fund' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSink_Fund.SFnoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Cont
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableSink_Fund.ContColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cont' in table 'Sink Fund' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSink_Fund.ContColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string SFTotal
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableSink_Fund.SFTotalColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SFTotal' in table 'Sink Fund' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSink_Fund.SFTotalColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string CDOI
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableSink_Fund.CDOIColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CDOI' in table 'Sink Fund' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSink_Fund.CDOIColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string CSRNO
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableSink_Fund.CSRNOColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CSRNO' in table 'Sink Fund' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSink_Fund.CSRNOColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Camount
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableSink_Fund.CamountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Camount' in table 'Sink Fund' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSink_Fund.CamountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Remark
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableSink_Fund.RemarkColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Remark' in table 'Sink Fund' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSink_Fund.RemarkColumn] = value;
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
					return Conversions.ToString(this[tableSink_Fund.MemNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName' in table 'Sink Fund' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSink_Fund.MemNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MemRegn
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableSink_Fund.MemRegnColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemRegn' in table 'Sink Fund' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSink_Fund.MemRegnColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string FlatNo
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableSink_Fund.FlatNoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'FlatNo' in table 'Sink Fund' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSink_Fund.FlatNoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string _Member_CostofFlat
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableSink_Fund._Member_CostofFlatColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Member.CostofFlat' in table 'Sink Fund' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSink_Fund._Member_CostofFlatColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string _Member_Constcost
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableSink_Fund._Member_ConstcostColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Member.Constcost' in table 'Sink Fund' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSink_Fund._Member_ConstcostColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SFCont
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableSink_Fund.SFContColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SFCont' in table 'Sink Fund' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSink_Fund.SFContColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal Sink_FundRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSink_Fund = (Sink_FundDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemIdNull()
		{
			return IsNull(tableSink_Fund.MemIdColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetMemIdNull()
		{
			this[tableSink_Fund.MemIdColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSFDateNull()
		{
			return IsNull(tableSink_Fund.SFDateColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSFDateNull()
		{
			this[tableSink_Fund.SFDateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSFnoNull()
		{
			return IsNull(tableSink_Fund.SFnoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSFnoNull()
		{
			this[tableSink_Fund.SFnoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsContNull()
		{
			return IsNull(tableSink_Fund.ContColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetContNull()
		{
			this[tableSink_Fund.ContColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSFTotalNull()
		{
			return IsNull(tableSink_Fund.SFTotalColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSFTotalNull()
		{
			this[tableSink_Fund.SFTotalColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCDOINull()
		{
			return IsNull(tableSink_Fund.CDOIColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCDOINull()
		{
			this[tableSink_Fund.CDOIColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCSRNONull()
		{
			return IsNull(tableSink_Fund.CSRNOColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCSRNONull()
		{
			this[tableSink_Fund.CSRNOColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCamountNull()
		{
			return IsNull(tableSink_Fund.CamountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCamountNull()
		{
			this[tableSink_Fund.CamountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRemarkNull()
		{
			return IsNull(tableSink_Fund.RemarkColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetRemarkNull()
		{
			this[tableSink_Fund.RemarkColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemNameNull()
		{
			return IsNull(tableSink_Fund.MemNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemNameNull()
		{
			this[tableSink_Fund.MemNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsMemRegnNull()
		{
			return IsNull(tableSink_Fund.MemRegnColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetMemRegnNull()
		{
			this[tableSink_Fund.MemRegnColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsFlatNoNull()
		{
			return IsNull(tableSink_Fund.FlatNoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFlatNoNull()
		{
			this[tableSink_Fund.FlatNoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Is_Member_CostofFlatNull()
		{
			return IsNull(tableSink_Fund._Member_CostofFlatColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Set_Member_CostofFlatNull()
		{
			this[tableSink_Fund._Member_CostofFlatColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Is_Member_ConstcostNull()
		{
			return IsNull(tableSink_Fund._Member_ConstcostColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Set_Member_ConstcostNull()
		{
			this[tableSink_Fund._Member_ConstcostColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSFContNull()
		{
			return IsNull(tableSink_Fund.SFContColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSFContNull()
		{
			this[tableSink_Fund.SFContColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class J_RegRow : DataRow
	{
		private J_RegDataTable tableJ_Reg;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPAddressNull()
		{
			return IsNull(tableJ_Reg.PAddressColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetMemName1Null()
		{
			this[tableJ_Reg.MemName1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsMemName2Null()
		{
			return IsNull(tableJ_Reg.MemName2Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemName2Null()
		{
			this[tableJ_Reg.MemName2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

	public class ShareRow : DataRow
	{
		private ShareDataTable tableShare;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Id
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableShare.IdColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Id' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.IdColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string MemId
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableShare.MemIdColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemId' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.MemIdColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Ssrno
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableShare.SsrnoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Ssrno' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.SsrnoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Scertno
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableShare.ScertnoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Scertno' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.ScertnoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SDOI
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableShare.SDOIColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SDOI' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.SDOIColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Sharefrom
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableShare.SharefromColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Sharefrom' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.SharefromColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Shareto
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableShare.SharetoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Shareto' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.SharetoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Sdop
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableShare.SdopColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Sdop' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.SdopColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Samount
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableShare.SamountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Samount' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.SamountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Sharetrf
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableShare.SharetrfColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Sharetrf' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.SharetrfColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string samountbal
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableShare.samountbalColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'samountbal' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.samountbalColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string srnotrf
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableShare.srnotrfColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'srnotrf' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.srnotrfColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string MemRegn
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableShare.MemRegnColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemRegn' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.MemRegnColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string MemName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableShare.MemNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.MemNameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string RAddress
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableShare.RAddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'RAddress' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.RAddressColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Spart
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableShare.SpartColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Spart' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.SpartColumn] = value;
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
					return Conversions.ToString(this[tableShare.MemName1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName1' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.MemName1Column] = value;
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
					return Conversions.ToString(this[tableShare.MemName2Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName2' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.MemName2Column] = value;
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
					return Conversions.ToString(this[tableShare.MemName3Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName3' in table 'Share' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableShare.MemName3Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ShareRow(DataRowBuilder rb)
			: base(rb)
		{
			tableShare = (ShareDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIdNull()
		{
			return IsNull(tableShare.IdColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIdNull()
		{
			this[tableShare.IdColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsMemIdNull()
		{
			return IsNull(tableShare.MemIdColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetMemIdNull()
		{
			this[tableShare.MemIdColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSsrnoNull()
		{
			return IsNull(tableShare.SsrnoColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSsrnoNull()
		{
			this[tableShare.SsrnoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsScertnoNull()
		{
			return IsNull(tableShare.ScertnoColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetScertnoNull()
		{
			this[tableShare.ScertnoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSDOINull()
		{
			return IsNull(tableShare.SDOIColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSDOINull()
		{
			this[tableShare.SDOIColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSharefromNull()
		{
			return IsNull(tableShare.SharefromColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSharefromNull()
		{
			this[tableShare.SharefromColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSharetoNull()
		{
			return IsNull(tableShare.SharetoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSharetoNull()
		{
			this[tableShare.SharetoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSdopNull()
		{
			return IsNull(tableShare.SdopColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSdopNull()
		{
			this[tableShare.SdopColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSamountNull()
		{
			return IsNull(tableShare.SamountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSamountNull()
		{
			this[tableShare.SamountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSharetrfNull()
		{
			return IsNull(tableShare.SharetrfColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSharetrfNull()
		{
			this[tableShare.SharetrfColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IssamountbalNull()
		{
			return IsNull(tableShare.samountbalColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetsamountbalNull()
		{
			this[tableShare.samountbalColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IssrnotrfNull()
		{
			return IsNull(tableShare.srnotrfColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetsrnotrfNull()
		{
			this[tableShare.srnotrfColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsMemRegnNull()
		{
			return IsNull(tableShare.MemRegnColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemRegnNull()
		{
			this[tableShare.MemRegnColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemNameNull()
		{
			return IsNull(tableShare.MemNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemNameNull()
		{
			this[tableShare.MemNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRAddressNull()
		{
			return IsNull(tableShare.RAddressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRAddressNull()
		{
			this[tableShare.RAddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSpartNull()
		{
			return IsNull(tableShare.SpartColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSpartNull()
		{
			this[tableShare.SpartColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemName1Null()
		{
			return IsNull(tableShare.MemName1Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemName1Null()
		{
			this[tableShare.MemName1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsMemName2Null()
		{
			return IsNull(tableShare.MemName2Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemName2Null()
		{
			this[tableShare.MemName2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsMemName3Null()
		{
			return IsNull(tableShare.MemName3Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetMemName3Null()
		{
			this[tableShare.MemName3Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class NomineeRow : DataRow
	{
		private NomineeDataTable tableNominee;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Nsrno
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableNominee.NsrnoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Nsrno' in table 'Nominee' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableNominee.NsrnoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string NDOR
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableNominee.NDORColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NDOR' in table 'Nominee' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableNominee.NDORColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string MemName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableNominee.MemNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName' in table 'Nominee' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableNominee.MemNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MemName1
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableNominee.MemName1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName1' in table 'Nominee' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableNominee.MemName1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MemName2
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableNominee.MemName2Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName2' in table 'Nominee' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableNominee.MemName2Column] = value;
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
					return Conversions.ToString(this[tableNominee.MemName3Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName3' in table 'Nominee' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableNominee.MemName3Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string RAddress
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableNominee.RAddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'RAddress' in table 'Nominee' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableNominee.RAddressColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MemRegn
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableNominee.MemRegnColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemRegn' in table 'Nominee' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableNominee.MemRegnColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string NName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableNominee.NNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NName' in table 'Nominee' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableNominee.NNameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Naddress
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableNominee.NaddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Naddress' in table 'Nominee' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableNominee.NaddressColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Nage
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableNominee.NageColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Nage' in table 'Nominee' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableNominee.NageColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string NDOP
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableNominee.NDOPColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NDOP' in table 'Nominee' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableNominee.NDOPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string NDOC
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableNominee.NDOCColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NDOC' in table 'Nominee' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableNominee.NDOCColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string NDOE
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableNominee.NDOEColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NDOE' in table 'Nominee' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableNominee.NDOEColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string NPART
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableNominee.NPARTColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NPART' in table 'Nominee' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableNominee.NPARTColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal NomineeRow(DataRowBuilder rb)
			: base(rb)
		{
			tableNominee = (NomineeDataTable)Table;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNsrnoNull()
		{
			return IsNull(tableNominee.NsrnoColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetNsrnoNull()
		{
			this[tableNominee.NsrnoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNDORNull()
		{
			return IsNull(tableNominee.NDORColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNDORNull()
		{
			this[tableNominee.NDORColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemNameNull()
		{
			return IsNull(tableNominee.MemNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemNameNull()
		{
			this[tableNominee.MemNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemName1Null()
		{
			return IsNull(tableNominee.MemName1Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetMemName1Null()
		{
			this[tableNominee.MemName1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsMemName2Null()
		{
			return IsNull(tableNominee.MemName2Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemName2Null()
		{
			this[tableNominee.MemName2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsMemName3Null()
		{
			return IsNull(tableNominee.MemName3Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemName3Null()
		{
			this[tableNominee.MemName3Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsRAddressNull()
		{
			return IsNull(tableNominee.RAddressColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetRAddressNull()
		{
			this[tableNominee.RAddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemRegnNull()
		{
			return IsNull(tableNominee.MemRegnColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemRegnNull()
		{
			this[tableNominee.MemRegnColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNNameNull()
		{
			return IsNull(tableNominee.NNameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetNNameNull()
		{
			this[tableNominee.NNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNaddressNull()
		{
			return IsNull(tableNominee.NaddressColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetNaddressNull()
		{
			this[tableNominee.NaddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNageNull()
		{
			return IsNull(tableNominee.NageColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNageNull()
		{
			this[tableNominee.NageColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNDOPNull()
		{
			return IsNull(tableNominee.NDOPColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetNDOPNull()
		{
			this[tableNominee.NDOPColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNDOCNull()
		{
			return IsNull(tableNominee.NDOCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNDOCNull()
		{
			this[tableNominee.NDOCColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNDOENull()
		{
			return IsNull(tableNominee.NDOEColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNDOENull()
		{
			this[tableNominee.NDOEColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNPARTNull()
		{
			return IsNull(tableNominee.NPARTColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNPARTNull()
		{
			this[tableNominee.NPARTColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class DataTable4Row : DataRow
	{
		private DataTable4DataTable tableDataTable4;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Psrno
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.PsrnoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Psrno' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.PsrnoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string surveyno
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.surveynoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'surveyno' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.surveynoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string citySurveno
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.citySurvenoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'citySurveno' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.citySurvenoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Tenure
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.TenureColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Tenure' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.TenureColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string rentpaidyear
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.rentpaidyearColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'rentpaidyear' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.rentpaidyearColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Annualgrrent
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.AnnualgrrentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Annualgrrent' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.AnnualgrrentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DisNo
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.DisNoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DisNo' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.DisNoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DisFloor
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.DisFloorColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DisFloor' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.DisFloorColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Occupancy
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.OccupancyColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Occupancy' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.OccupancyColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TitalOccupancy
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.TitalOccupancyColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TitalOccupancy' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.TitalOccupancyColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string AnnualRent
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.AnnualRentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'AnnualRent' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.AnnualRentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string costbldg
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.costbldgColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'costbldg' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.costbldgColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string costsize
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.costsizeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'costsize' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.costsizeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DOC
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.DOCColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DOC' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.DOCColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DOM
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.DOMColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DOM' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.DOMColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Remark
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.RemarkColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Remark' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.RemarkColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string MemName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.MemNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.MemNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MemName1
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.MemName1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName1' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.MemName1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MemName2
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDataTable4.MemName2Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName2' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.MemName2Column] = value;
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
					return Conversions.ToString(this[tableDataTable4.MemName3Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName3' in table 'DataTable4' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDataTable4.MemName3Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal DataTable4Row(DataRowBuilder rb)
			: base(rb)
		{
			tableDataTable4 = (DataTable4DataTable)Table;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPsrnoNull()
		{
			return IsNull(tableDataTable4.PsrnoColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetPsrnoNull()
		{
			this[tableDataTable4.PsrnoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IssurveynoNull()
		{
			return IsNull(tableDataTable4.surveynoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetsurveynoNull()
		{
			this[tableDataTable4.surveynoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IscitySurvenoNull()
		{
			return IsNull(tableDataTable4.citySurvenoColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetcitySurvenoNull()
		{
			this[tableDataTable4.citySurvenoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsTenureNull()
		{
			return IsNull(tableDataTable4.TenureColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTenureNull()
		{
			this[tableDataTable4.TenureColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsrentpaidyearNull()
		{
			return IsNull(tableDataTable4.rentpaidyearColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetrentpaidyearNull()
		{
			this[tableDataTable4.rentpaidyearColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsAnnualgrrentNull()
		{
			return IsNull(tableDataTable4.AnnualgrrentColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetAnnualgrrentNull()
		{
			this[tableDataTable4.AnnualgrrentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDisNoNull()
		{
			return IsNull(tableDataTable4.DisNoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDisNoNull()
		{
			this[tableDataTable4.DisNoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDisFloorNull()
		{
			return IsNull(tableDataTable4.DisFloorColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDisFloorNull()
		{
			this[tableDataTable4.DisFloorColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsOccupancyNull()
		{
			return IsNull(tableDataTable4.OccupancyColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetOccupancyNull()
		{
			this[tableDataTable4.OccupancyColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsTitalOccupancyNull()
		{
			return IsNull(tableDataTable4.TitalOccupancyColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTitalOccupancyNull()
		{
			this[tableDataTable4.TitalOccupancyColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAnnualRentNull()
		{
			return IsNull(tableDataTable4.AnnualRentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAnnualRentNull()
		{
			this[tableDataTable4.AnnualRentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IscostbldgNull()
		{
			return IsNull(tableDataTable4.costbldgColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetcostbldgNull()
		{
			this[tableDataTable4.costbldgColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IscostsizeNull()
		{
			return IsNull(tableDataTable4.costsizeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetcostsizeNull()
		{
			this[tableDataTable4.costsizeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDOCNull()
		{
			return IsNull(tableDataTable4.DOCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDOCNull()
		{
			this[tableDataTable4.DOCColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDOMNull()
		{
			return IsNull(tableDataTable4.DOMColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDOMNull()
		{
			this[tableDataTable4.DOMColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRemarkNull()
		{
			return IsNull(tableDataTable4.RemarkColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetRemarkNull()
		{
			this[tableDataTable4.RemarkColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemNameNull()
		{
			return IsNull(tableDataTable4.MemNameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetMemNameNull()
		{
			this[tableDataTable4.MemNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsMemName1Null()
		{
			return IsNull(tableDataTable4.MemName1Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemName1Null()
		{
			this[tableDataTable4.MemName1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemName2Null()
		{
			return IsNull(tableDataTable4.MemName2Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemName2Null()
		{
			this[tableDataTable4.MemName2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsMemName3Null()
		{
			return IsNull(tableDataTable4.MemName3Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetMemName3Null()
		{
			this[tableDataTable4.MemName3Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class I_RegRow : DataRow
	{
		private I_RegDataTable tableI_Reg;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Isrno
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.IsrnoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Isrno' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.IsrnoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string _Ireg_MemId
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg._Ireg_MemIdColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Ireg.MemId' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg._Ireg_MemIdColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DTENTPAY
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.DTENTPAYColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DTENTPAY' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.DTENTPAYColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ENTAMT
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.ENTAMTColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ENTAMT' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.ENTAMTColumn] = value;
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
					return Conversions.ToString(this[tableI_Reg.MemNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.MemNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MemName1
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.MemName1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName1' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.MemName1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MemName2
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.MemName2Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName2' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.MemName2Column] = value;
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
					return Conversions.ToString(this[tableI_Reg.MemName3Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName3' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.MemName3Column] = value;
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
					return Conversions.ToString(this[tableI_Reg.RAddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'RAddress' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.RAddressColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PAddress
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.PAddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PAddress' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.PAddressColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string OCCUPATION
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.OCCUPATIONColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'OCCUPATION' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.OCCUPATIONColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Age
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.AgeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Age' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.AgeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string _Nreg_MemId
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg._Nreg_MemIdColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Nreg.MemId' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg._Nreg_MemIdColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string NName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.NNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NName' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.NNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Naddress
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.NaddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Naddress' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.NaddressColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string NDOP
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.NDOPColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NDOP' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.NDOPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DOC
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.DOCColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DOC' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.DOCColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string CReason
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.CReasonColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CReason' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.CReasonColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string remark
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.remarkColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'remark' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.remarkColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string _Sreg_MemId
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg._Sreg_MemIdColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Sreg.MemId' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg._Sreg_MemIdColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string SDOI
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.SDOIColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SDOI' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.SDOIColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Sharefrom
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.SharefromColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Sharefrom' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.SharefromColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Shareto
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.SharetoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Shareto' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.SharetoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Samount
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.SamountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Samount' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.SamountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Scertno
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.ScertnoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Scertno' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.ScertnoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Sharetrf
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.SharetrfColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Sharetrf' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.SharetrfColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string srnotrf
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.srnotrfColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'srnotrf' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.srnotrfColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string samountbal
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableI_Reg.samountbalColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'samountbal' in table 'I Reg' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableI_Reg.samountbalColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal I_RegRow(DataRowBuilder rb)
			: base(rb)
		{
			tableI_Reg = (I_RegDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIsrnoNull()
		{
			return IsNull(tableI_Reg.IsrnoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIsrnoNull()
		{
			this[tableI_Reg.IsrnoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Is_Ireg_MemIdNull()
		{
			return IsNull(tableI_Reg._Ireg_MemIdColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Set_Ireg_MemIdNull()
		{
			this[tableI_Reg._Ireg_MemIdColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDTENTPAYNull()
		{
			return IsNull(tableI_Reg.DTENTPAYColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDTENTPAYNull()
		{
			this[tableI_Reg.DTENTPAYColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsENTAMTNull()
		{
			return IsNull(tableI_Reg.ENTAMTColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetENTAMTNull()
		{
			this[tableI_Reg.ENTAMTColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsMemNameNull()
		{
			return IsNull(tableI_Reg.MemNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemNameNull()
		{
			this[tableI_Reg.MemNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsMemName1Null()
		{
			return IsNull(tableI_Reg.MemName1Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetMemName1Null()
		{
			this[tableI_Reg.MemName1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemName2Null()
		{
			return IsNull(tableI_Reg.MemName2Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemName2Null()
		{
			this[tableI_Reg.MemName2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemName3Null()
		{
			return IsNull(tableI_Reg.MemName3Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemName3Null()
		{
			this[tableI_Reg.MemName3Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRAddressNull()
		{
			return IsNull(tableI_Reg.RAddressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRAddressNull()
		{
			this[tableI_Reg.RAddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPAddressNull()
		{
			return IsNull(tableI_Reg.PAddressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPAddressNull()
		{
			this[tableI_Reg.PAddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsOCCUPATIONNull()
		{
			return IsNull(tableI_Reg.OCCUPATIONColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetOCCUPATIONNull()
		{
			this[tableI_Reg.OCCUPATIONColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAgeNull()
		{
			return IsNull(tableI_Reg.AgeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetAgeNull()
		{
			this[tableI_Reg.AgeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Is_Nreg_MemIdNull()
		{
			return IsNull(tableI_Reg._Nreg_MemIdColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Set_Nreg_MemIdNull()
		{
			this[tableI_Reg._Nreg_MemIdColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNNameNull()
		{
			return IsNull(tableI_Reg.NNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNNameNull()
		{
			this[tableI_Reg.NNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNaddressNull()
		{
			return IsNull(tableI_Reg.NaddressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNaddressNull()
		{
			this[tableI_Reg.NaddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNDOPNull()
		{
			return IsNull(tableI_Reg.NDOPColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetNDOPNull()
		{
			this[tableI_Reg.NDOPColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDOCNull()
		{
			return IsNull(tableI_Reg.DOCColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDOCNull()
		{
			this[tableI_Reg.DOCColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCReasonNull()
		{
			return IsNull(tableI_Reg.CReasonColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCReasonNull()
		{
			this[tableI_Reg.CReasonColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsremarkNull()
		{
			return IsNull(tableI_Reg.remarkColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetremarkNull()
		{
			this[tableI_Reg.remarkColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Is_Sreg_MemIdNull()
		{
			return IsNull(tableI_Reg._Sreg_MemIdColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Set_Sreg_MemIdNull()
		{
			this[tableI_Reg._Sreg_MemIdColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSDOINull()
		{
			return IsNull(tableI_Reg.SDOIColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSDOINull()
		{
			this[tableI_Reg.SDOIColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSharefromNull()
		{
			return IsNull(tableI_Reg.SharefromColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSharefromNull()
		{
			this[tableI_Reg.SharefromColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSharetoNull()
		{
			return IsNull(tableI_Reg.SharetoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSharetoNull()
		{
			this[tableI_Reg.SharetoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSamountNull()
		{
			return IsNull(tableI_Reg.SamountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSamountNull()
		{
			this[tableI_Reg.SamountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsScertnoNull()
		{
			return IsNull(tableI_Reg.ScertnoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetScertnoNull()
		{
			this[tableI_Reg.ScertnoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSharetrfNull()
		{
			return IsNull(tableI_Reg.SharetrfColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSharetrfNull()
		{
			this[tableI_Reg.SharetrfColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IssrnotrfNull()
		{
			return IsNull(tableI_Reg.srnotrfColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetsrnotrfNull()
		{
			this[tableI_Reg.srnotrfColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IssamountbalNull()
		{
			return IsNull(tableI_Reg.samountbalColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetsamountbalNull()
		{
			this[tableI_Reg.samountbalColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsInvSrnoNull()
		{
			return IsNull(tableInvest.InvSrnoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetInvSrnoNull()
		{
			this[tableInvest.InvSrnoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPurDateNull()
		{
			return IsNull(tableInvest.PurDateColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPurPriceNull()
		{
			this[tableInvest.PurPriceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIntTaxNull()
		{
			return IsNull(tableInvest.IntTaxColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetIntTaxNull()
		{
			this[tableInvest.IntTaxColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsIntTotalNull()
		{
			return IsNull(tableInvest.IntTotalColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetIntTotalNull()
		{
			this[tableInvest.IntTotalColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class IRRow : DataRow
	{
		private IRDataTable tableIR;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC1Null()
		{
			return IsNull(tableIR.DC1Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC1Null()
		{
			this[tableIR.DC1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC4Null()
		{
			this[tableIR.DC4Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC5Null()
		{
			return IsNull(tableIR.DC5Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC8Null()
		{
			return IsNull(tableIR.DC8Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC11Null()
		{
			return IsNull(tableIR.DC11Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC11Null()
		{
			this[tableIR.DC11Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC12Null()
		{
			return IsNull(tableIR.DC12Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC13Null()
		{
			this[tableIR.DC13Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC14Null()
		{
			return IsNull(tableIR.DC14Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC15Null()
		{
			this[tableIR.DC15Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC19Null()
		{
			return IsNull(tableIR.DC19Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC19Null()
		{
			this[tableIR.DC19Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC22Null()
		{
			this[tableIR.DC22Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC23Null()
		{
			return IsNull(tableIR.DC23Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC23Null()
		{
			this[tableIR.DC23Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC25Null()
		{
			return IsNull(tableIR.DC25Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC33Null()
		{
			this[tableIR.DC33Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC38Null()
		{
			this[tableIR.DC38Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC39Null()
		{
			return IsNull(tableIR.DC39Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDC44Null()
		{
			return IsNull(tableIR.DC44Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDC45Null()
		{
			this[tableIR.DC45Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDC47Null()
		{
			return IsNull(tableIR.DC47Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDC47Null()
		{
			this[tableIR.DC47Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class DATATABLE1Row : DataRow
	{
		private DATATABLE1DataTable tableDATATABLE1;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Id
		{
			get
			{
				return Conversions.ToString(this[tableDATATABLE1.IdColumn]);
			}
			set
			{
				this[tableDATATABLE1.IdColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MemId
		{
			get
			{
				return Conversions.ToString(this[tableDATATABLE1.MemIdColumn]);
			}
			set
			{
				this[tableDATATABLE1.MemIdColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string JSrno
		{
			get
			{
				return Conversions.ToString(this[tableDATATABLE1.JSrnoColumn]);
			}
			set
			{
				this[tableDATATABLE1.JSrnoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MClass
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDATATABLE1.MClassColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MClass' in table 'DataTable1' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDATATABLE1.MClassColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string MemName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDATATABLE1.MemNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName' in table 'DataTable1' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDATATABLE1.MemNameColumn] = value;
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
					return Conversions.ToString(this[tableDATATABLE1.RAddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'RAddress' in table 'DataTable1' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDATATABLE1.RAddressColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string ISrno
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDATATABLE1.ISrnoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ISrno' in table 'DataTable1' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDATATABLE1.ISrnoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string PAddress
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDATATABLE1.PAddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PAddress' in table 'DataTable1' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDATATABLE1.PAddressColumn] = value;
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
					return Conversions.ToString(this[tableDATATABLE1.MemName1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName1' in table 'DataTable1' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDATATABLE1.MemName1Column] = value;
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
					return Conversions.ToString(this[tableDATATABLE1.MemName2Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName2' in table 'DataTable1' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDATATABLE1.MemName2Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MemName3
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableDATATABLE1.MemName3Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError((Exception)ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemName3' in table 'DataTable1' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableDATATABLE1.MemName3Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal DATATABLE1Row(DataRowBuilder rb)
			: base(rb)
		{
			tableDATATABLE1 = (DATATABLE1DataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMClassNull()
		{
			return IsNull(tableDATATABLE1.MClassColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMClassNull()
		{
			this[tableDATATABLE1.MClassColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemNameNull()
		{
			return IsNull(tableDATATABLE1.MemNameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetMemNameNull()
		{
			this[tableDATATABLE1.MemNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRAddressNull()
		{
			return IsNull(tableDATATABLE1.RAddressColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetRAddressNull()
		{
			this[tableDATATABLE1.RAddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsISrnoNull()
		{
			return IsNull(tableDATATABLE1.ISrnoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetISrnoNull()
		{
			this[tableDATATABLE1.ISrnoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPAddressNull()
		{
			return IsNull(tableDATATABLE1.PAddressColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetPAddressNull()
		{
			this[tableDATATABLE1.PAddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemName1Null()
		{
			return IsNull(tableDATATABLE1.MemName1Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetMemName1Null()
		{
			this[tableDATATABLE1.MemName1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsMemName2Null()
		{
			return IsNull(tableDATATABLE1.MemName2Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetMemName2Null()
		{
			this[tableDATATABLE1.MemName2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMemName3Null()
		{
			return IsNull(tableDATATABLE1.MemName3Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMemName3Null()
		{
			this[tableDATATABLE1.MemName3Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class Sink_FundRowChangeEvent : EventArgs
	{
		private Sink_FundRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public Sink_FundRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public Sink_FundRowChangeEvent(Sink_FundRow row, DataRowAction action)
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public J_RegRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public J_RegRowChangeEvent(J_RegRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ShareRowChangeEvent : EventArgs
	{
		private ShareRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ShareRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ShareRowChangeEvent(ShareRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class NomineeRowChangeEvent : EventArgs
	{
		private NomineeRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public NomineeRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public NomineeRowChangeEvent(NomineeRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class DataTable4RowChangeEvent : EventArgs
	{
		private DataTable4Row eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataTable4Row Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataTable4RowChangeEvent(DataTable4Row row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class I_RegRowChangeEvent : EventArgs
	{
		private I_RegRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public I_RegRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public I_RegRowChangeEvent(I_RegRow row, DataRowAction action)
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public InvestRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public InvestRowChangeEvent(InvestRow row, DataRowAction action)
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public IRRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public IRRowChangeEvent(IRRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class DATATABLE1RowChangeEvent : EventArgs
	{
		private DATATABLE1Row eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DATATABLE1Row Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DATATABLE1RowChangeEvent(DATATABLE1Row row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private Sink_FundDataTable tableSink_Fund;

	private J_RegDataTable tableJ_Reg;

	private ShareDataTable tableShare;

	private NomineeDataTable tableNominee;

	private DataTable4DataTable tableDataTable4;

	private I_RegDataTable tableI_Reg;

	private InvestDataTable tableInvest;

	private IRDataTable tableIR;

	private DATATABLE1DataTable tableDATATABLE1;

	private SchemaSerializationMode _schemaSerializationMode;

	[DebuggerNonUserCode]
	[Browsable(false)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public Sink_FundDataTable Sink_Fund => tableSink_Fund;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Browsable(false)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	public J_RegDataTable J_Reg => tableJ_Reg;

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Browsable(false)]
	[DebuggerNonUserCode]
	public ShareDataTable Share => tableShare;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public NomineeDataTable Nominee => tableNominee;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	[Browsable(false)]
	public DataTable4DataTable DataTable4 => tableDataTable4;

	[DebuggerNonUserCode]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public I_RegDataTable I_Reg => tableI_Reg;

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[DebuggerNonUserCode]
	[Browsable(false)]
	public InvestDataTable Invest => tableInvest;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	[Browsable(false)]
	public IRDataTable IR => tableIR;

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[DebuggerNonUserCode]
	[Browsable(false)]
	public DATATABLE1DataTable DATATABLE1 => tableDATATABLE1;

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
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
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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
	public DataSet1()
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	protected DataSet1(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["Sink Fund"] != null)
			{
				base.Tables.Add(new Sink_FundDataTable(dataSet.Tables["Sink Fund"]));
			}
			if (dataSet.Tables["J Reg"] != null)
			{
				base.Tables.Add(new J_RegDataTable(dataSet.Tables["J Reg"]));
			}
			if (dataSet.Tables["Share"] != null)
			{
				base.Tables.Add(new ShareDataTable(dataSet.Tables["Share"]));
			}
			if (dataSet.Tables["Nominee"] != null)
			{
				base.Tables.Add(new NomineeDataTable(dataSet.Tables["Nominee"]));
			}
			if (dataSet.Tables["DataTable4"] != null)
			{
				base.Tables.Add(new DataTable4DataTable(dataSet.Tables["DataTable4"]));
			}
			if (dataSet.Tables["I Reg"] != null)
			{
				base.Tables.Add(new I_RegDataTable(dataSet.Tables["I Reg"]));
			}
			if (dataSet.Tables["Invest"] != null)
			{
				base.Tables.Add(new InvestDataTable(dataSet.Tables["Invest"]));
			}
			if (dataSet.Tables["IR"] != null)
			{
				base.Tables.Add(new IRDataTable(dataSet.Tables["IR"]));
			}
			if (dataSet.Tables["DataTable1"] != null)
			{
				base.Tables.Add(new DATATABLE1DataTable(dataSet.Tables["DataTable1"]));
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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
		DataSet1 dataSet = (DataSet1)base.Clone();
		dataSet.InitVars();
		dataSet.SchemaSerializationMode = SchemaSerializationMode;
		return dataSet;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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
			if (dataSet.Tables["Sink Fund"] != null)
			{
				base.Tables.Add(new Sink_FundDataTable(dataSet.Tables["Sink Fund"]));
			}
			if (dataSet.Tables["J Reg"] != null)
			{
				base.Tables.Add(new J_RegDataTable(dataSet.Tables["J Reg"]));
			}
			if (dataSet.Tables["Share"] != null)
			{
				base.Tables.Add(new ShareDataTable(dataSet.Tables["Share"]));
			}
			if (dataSet.Tables["Nominee"] != null)
			{
				base.Tables.Add(new NomineeDataTable(dataSet.Tables["Nominee"]));
			}
			if (dataSet.Tables["DataTable4"] != null)
			{
				base.Tables.Add(new DataTable4DataTable(dataSet.Tables["DataTable4"]));
			}
			if (dataSet.Tables["I Reg"] != null)
			{
				base.Tables.Add(new I_RegDataTable(dataSet.Tables["I Reg"]));
			}
			if (dataSet.Tables["Invest"] != null)
			{
				base.Tables.Add(new InvestDataTable(dataSet.Tables["Invest"]));
			}
			if (dataSet.Tables["IR"] != null)
			{
				base.Tables.Add(new IRDataTable(dataSet.Tables["IR"]));
			}
			if (dataSet.Tables["DataTable1"] != null)
			{
				base.Tables.Add(new DATATABLE1DataTable(dataSet.Tables["DataTable1"]));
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	internal void InitVars()
	{
		InitVars(initTable: true);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal void InitVars(bool initTable)
	{
		tableSink_Fund = (Sink_FundDataTable)base.Tables["Sink Fund"];
		if (initTable && tableSink_Fund != null)
		{
			tableSink_Fund.InitVars();
		}
		tableJ_Reg = (J_RegDataTable)base.Tables["J Reg"];
		if (initTable && tableJ_Reg != null)
		{
			tableJ_Reg.InitVars();
		}
		tableShare = (ShareDataTable)base.Tables["Share"];
		if (initTable && tableShare != null)
		{
			tableShare.InitVars();
		}
		tableNominee = (NomineeDataTable)base.Tables["Nominee"];
		if (initTable && tableNominee != null)
		{
			tableNominee.InitVars();
		}
		tableDataTable4 = (DataTable4DataTable)base.Tables["DataTable4"];
		if (initTable && tableDataTable4 != null)
		{
			tableDataTable4.InitVars();
		}
		tableI_Reg = (I_RegDataTable)base.Tables["I Reg"];
		if (initTable && tableI_Reg != null)
		{
			tableI_Reg.InitVars();
		}
		tableInvest = (InvestDataTable)base.Tables["Invest"];
		if (initTable && tableInvest != null)
		{
			tableInvest.InitVars();
		}
		tableIR = (IRDataTable)base.Tables["IR"];
		if (initTable && tableIR != null)
		{
			tableIR.InitVars();
		}
		tableDATATABLE1 = (DATATABLE1DataTable)base.Tables["DataTable1"];
		if (initTable && tableDATATABLE1 != null)
		{
			tableDATATABLE1.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		DataSetName = "DataSet1";
		Prefix = "";
		Namespace = "http://tempuri.org/DataSet1.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableSink_Fund = new Sink_FundDataTable();
		base.Tables.Add(tableSink_Fund);
		tableJ_Reg = new J_RegDataTable();
		base.Tables.Add(tableJ_Reg);
		tableShare = new ShareDataTable();
		base.Tables.Add(tableShare);
		tableNominee = new NomineeDataTable();
		base.Tables.Add(tableNominee);
		tableDataTable4 = new DataTable4DataTable();
		base.Tables.Add(tableDataTable4);
		tableI_Reg = new I_RegDataTable();
		base.Tables.Add(tableI_Reg);
		tableInvest = new InvestDataTable();
		base.Tables.Add(tableInvest);
		tableIR = new IRDataTable();
		base.Tables.Add(tableIR);
		tableDATATABLE1 = new DATATABLE1DataTable();
		base.Tables.Add(tableDATATABLE1);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private bool ShouldSerializeSink_Fund()
	{
		return false;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private bool ShouldSerializeJ_Reg()
	{
		return false;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private bool ShouldSerializeShare()
	{
		return false;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private bool ShouldSerializeNominee()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeDataTable4()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeI_Reg()
	{
		return false;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private bool ShouldSerializeInvest()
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
	private bool ShouldSerializeDATATABLE1()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void SchemaChanged(object sender, CollectionChangeEventArgs e)
	{
		if (e.Action == CollectionChangeAction.Remove)
		{
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
	{
		DataSet1 dataSet = new DataSet1();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = dataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = dataSet.GetSchemaSerializable();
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
