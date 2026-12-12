using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MSXML2;

namespace MauliModule7;

public class cWhatsupvalidation
{
	[DebuggerNonUserCode]
	public cWhatsupvalidation()
	{
	}

	public void InitializeWhatsApp(string IPAddressOrServerName, string MobileNumber, string Email)
	{
		Constant.IPAddress = IPAddressOrServerName;
		Constant.PortNumber = "5454";
		Constant.mobilenum = MobileNumber;
		Constant.emailid = Email;
	}

	public string CheckStatus()
	{
		ServerXMLHTTP60 serverXMLHTTP = new ServerXMLHTTP60Class();
		Constant.contenttype = "chksrv";
		Constant.authkey = "";
		Constant.company = "";
		Constant.apitoken = "";
		Request();
		string bstrUrl = "http://" + Constant.IPAddress + ":5454/Morya/";
		serverXMLHTTP.open("POST", bstrUrl, Missing.Value, Missing.Value, Missing.Value);
		serverXMLHTTP.send(RuntimeHelpers.GetObjectValue(Constant.StrRequestXML));
		string responseText = serverXMLHTTP.responseText;
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Microsoft.XMLDOM", ""));
		NewLateBinding.LateSet(objectValue, (Type)null, "async", new object[1] { false }, (string[])null, (Type[])null);
		object[] array = new object[1] { responseText };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		NewLateBinding.LateCall(objectValue, (Type)null, "loadXML", array2, (string[])null, (Type[])null, array3, true);
		if (array3[0])
		{
			responseText = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(string));
		}
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, (Type)null, "selectSingleNode", new object[1] { "//response" }, (string[])null, (Type[])null, (bool[])null));
		string text = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, (Type)null, "selectSingleNode", new object[1] { "success" }, (string[])null, (Type[])null, (bool[])null), (Type)null, "Text", new object[0], (string[])null, (Type[])null, (bool[])null));
		string text2 = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, (Type)null, "selectSingleNode", new object[1] { "message" }, (string[])null, (Type[])null, (bool[])null), (Type)null, "Text", new object[0], (string[])null, (Type[])null, (bool[])null));
		int num = Strings.InStr(1, text2, "Running", (CompareMethod)0);
		if (num > 0)
		{
			Constant.contenttype = "signup";
			Request();
			responseText = "";
			serverXMLHTTP.open("POST", bstrUrl, Missing.Value, Missing.Value, Missing.Value);
			serverXMLHTTP.send(RuntimeHelpers.GetObjectValue(Constant.StrRequestXML));
			responseText = serverXMLHTTP.responseText;
			string text3 = default(string);
			if (Operators.CompareString(responseText, "", false) != 0)
			{
				object[] array4 = new object[1] { responseText };
				object[] array5 = array4;
				array3 = new bool[1] { true };
				NewLateBinding.LateCall(objectValue, (Type)null, "loadXML", array5, (string[])null, (Type[])null, array3, true);
				if (array3[0])
				{
					responseText = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[0]), typeof(string));
				}
				objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, (Type)null, "selectSingleNode", new object[1] { "//Response" }, (string[])null, (Type[])null, (bool[])null));
				Constant.apitoken = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, (Type)null, "selectSingleNode", new object[1] { "Authkey" }, (string[])null, (Type[])null, (bool[])null), (Type)null, "Text", new object[0], (string[])null, (Type[])null, (bool[])null));
				text2 = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, (Type)null, "selectSingleNode", new object[1] { "Message" }, (string[])null, (Type[])null, (bool[])null), (Type)null, "Text", new object[0], (string[])null, (Type[])null, (bool[])null));
				if (Strings.Len(Constant.apitoken) > 0)
				{
					Constant.contenttype = "login";
					Request();
					responseText = "";
					serverXMLHTTP.open("POST", bstrUrl, Missing.Value, Missing.Value, Missing.Value);
					serverXMLHTTP.send(RuntimeHelpers.GetObjectValue(Constant.StrRequestXML));
					responseText = serverXMLHTTP.responseText;
					if (Operators.CompareString(responseText, "", false) != 0)
					{
						array4 = new object[1] { responseText };
						object[] array6 = array4;
						array3 = new bool[1] { true };
						NewLateBinding.LateCall(objectValue, (Type)null, "loadXML", array6, (string[])null, (Type[])null, array3, true);
						if (array3[0])
						{
							responseText = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[0]), typeof(string));
						}
						objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, (Type)null, "selectSingleNode", new object[1] { "/response" }, (string[])null, (Type[])null, (bool[])null));
						text2 = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, (Type)null, "selectSingleNode", new object[1] { "message" }, (string[])null, (Type[])null, (bool[])null), (Type)null, "Text", new object[0], (string[])null, (Type[])null, (bool[])null));
						text3 = text2;
						if (Operators.CompareString(text2, "Validity Is Over", false) != 0)
						{
							Constant.authkey = text2;
							Constant.contenttype = "walogin";
							Request();
							responseText = "";
							serverXMLHTTP.open("POST", bstrUrl, Missing.Value, Missing.Value, Missing.Value);
							serverXMLHTTP.send(RuntimeHelpers.GetObjectValue(Constant.StrRequestXML));
							responseText = serverXMLHTTP.responseText;
							if (Operators.CompareString(responseText, "", false) != 0)
							{
								array4 = new object[1] { responseText };
								object[] array7 = array4;
								array3 = new bool[1] { true };
								NewLateBinding.LateCall(objectValue, (Type)null, "loadXML", array7, (string[])null, (Type[])null, array3, true);
								if (array3[0])
								{
									responseText = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[0]), typeof(string));
								}
								objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, (Type)null, "selectSingleNode", new object[1] { "//response" }, (string[])null, (Type[])null, (bool[])null));
								return Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, (Type)null, "selectSingleNode", new object[1] { "message" }, (string[])null, (Type[])null, (bool[])null), (Type)null, "Text", new object[0], (string[])null, (Type[])null, (bool[])null));
							}
							return "You are not Authorized User";
						}
						return "You are not Authorized User";
					}
					return "You are not Authorized User";
				}
				return "You are not Authorized User";
			}
			return text3;
		}
		return text2;
	}

	public string SendWhatsApp(string msgtype, string msg_or_file, string number)
	{
		ServerXMLHTTP60 serverXMLHTTP = new ServerXMLHTTP60Class();
		string bstrUrl = "http://" + Constant.IPAddress + ":5454/Morya/";
		if (Operators.CompareString(msgtype, "text", false) == 0)
		{
			Constant.contenttype = "msg";
		}
		else
		{
			Constant.contenttype = "doc";
		}
		Constant.num = number;
		Constant.content = msg_or_file;
		WARequest();
		string text = "";
		serverXMLHTTP.open("POST", bstrUrl, Missing.Value, Missing.Value, Missing.Value);
		serverXMLHTTP.send(RuntimeHelpers.GetObjectValue(Constant.StrRequestXML));
		text = serverXMLHTTP.responseText;
		object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Microsoft.XMLDOM", ""));
		NewLateBinding.LateSet(objectValue, (Type)null, "async", new object[1] { false }, (string[])null, (Type[])null);
		object[] array = new object[1] { text };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		NewLateBinding.LateCall(objectValue, (Type)null, "loadXML", array2, (string[])null, (Type[])null, array3, true);
		if (array3[0])
		{
			text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(string));
		}
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, (Type)null, "selectSingleNode", new object[1] { "//response" }, (string[])null, (Type[])null, (bool[])null));
		return Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, (Type)null, "selectSingleNode", new object[1] { "message" }, (string[])null, (Type[])null, (bool[])null), (Type)null, "Text", new object[0], (string[])null, (Type[])null, (bool[])null));
	}

	private void Request()
	{
		Constant.StrRequestXML = "<Request><tsn>" + Constant.mobilenum + "</tsn><num>" + Constant.mobilenum + "</num><content>" + Constant.emailid + "</content><mac></mac><ipaddr></ipaddr><authkey>" + Constant.authkey + "</authkey><compname></compname><contenttype>" + Constant.contenttype + "</contenttype><company>" + Constant.company + "</company><apitoken>" + Constant.apitoken + "</apitoken></Request>";
	}

	private void WARequest()
	{
		Constant.StrRequestXML = "<Request><num>" + Constant.num + "</num><content>" + Constant.content + "</content><contenttype>" + Constant.contenttype + "</contenttype><tsn>" + Constant.mobilenum + "</tsn><mac></mac><ipaddr></ipaddr><authkey>" + Constant.authkey + "</authkey><compname></compname><company>" + Constant.company + "</company></Request>";
	}
}
