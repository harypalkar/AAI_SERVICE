using System;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using MauliModule7.My;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

public class cEmail
{
	[DebuggerNonUserCode]
	public cEmail()
	{
	}

	public void Main(object path, object sText, object vMailPassword, object vfromMailId, object vtoMailId, object vtoMailId1, object vtoMailId2, object vmailidno, object subText)
	{
		MailMessage mailMessage = new MailMessage();
		mailMessage.From = new MailAddress(Conversions.ToString(vfromMailId));
		MailAddressCollection to = mailMessage.To;
		object[] array = new object[1] { RuntimeHelpers.GetObjectValue(vtoMailId) };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		NewLateBinding.LateCall((object)to, (Type)null, "Add", array2, (string[])null, (Type[])null, array3, true);
		if (array3[0])
		{
			vtoMailId = RuntimeHelpers.GetObjectValue(array[0]);
		}
		if (Operators.ConditionalCompareObjectEqual(vmailidno, (object)2, false) && Operators.CompareString(vtoMailId1.ToString().Trim(), "", false) != 0)
		{
			MailAddressCollection to2 = mailMessage.To;
			object[] array4 = new object[1] { RuntimeHelpers.GetObjectValue(vtoMailId1) };
			object[] array5 = array4;
			array3 = new bool[1] { true };
			NewLateBinding.LateCall((object)to2, (Type)null, "Add", array5, (string[])null, (Type[])null, array3, true);
			if (array3[0])
			{
				vtoMailId1 = RuntimeHelpers.GetObjectValue(array4[0]);
			}
		}
		if (Operators.ConditionalCompareObjectEqual(vmailidno, (object)3, false))
		{
			if (Operators.CompareString(vtoMailId1.ToString().Trim(), "", false) != 0)
			{
				MailAddressCollection to3 = mailMessage.To;
				object[] array4 = new object[1] { RuntimeHelpers.GetObjectValue(vtoMailId1) };
				object[] array6 = array4;
				array3 = new bool[1] { true };
				NewLateBinding.LateCall((object)to3, (Type)null, "Add", array6, (string[])null, (Type[])null, array3, true);
				if (array3[0])
				{
					vtoMailId1 = RuntimeHelpers.GetObjectValue(array4[0]);
				}
			}
			if (Operators.CompareString(vtoMailId2.ToString().Trim(), "", false) != 0)
			{
				MailAddressCollection to4 = mailMessage.To;
				object[] array4 = new object[1] { RuntimeHelpers.GetObjectValue(vtoMailId2) };
				object[] array7 = array4;
				array3 = new bool[1] { true };
				NewLateBinding.LateCall((object)to4, (Type)null, "Add", array7, (string[])null, (Type[])null, array3, true);
				if (array3[0])
				{
					vtoMailId2 = RuntimeHelpers.GetObjectValue(array4[0]);
				}
			}
		}
		mailMessage.Subject = Conversions.ToString(subText);
		mailMessage.Body = Conversions.ToString(sText);
		Attachment item = new Attachment(Conversions.ToString(path));
		mailMessage.Attachments.Add(item);
		SmtpClient smtpClient = new SmtpClient("smtp.gmail.com");
		smtpClient.Port = 587;
		smtpClient.Credentials = new NetworkCredential(Conversions.ToString(vfromMailId), Conversions.ToString(vMailPassword));
		smtpClient.EnableSsl = true;
		try
		{
			Console.WriteLine("start to send email ...");
			smtpClient.Send(mailMessage);
			Console.WriteLine("message send sucussfully...");
			MyProject.Forms.frmEmailMember.lblMailError.Text = "No";
		}
		catch (SmtpException ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			SmtpException ex2 = ex;
			MyProject.Forms.frmEmailMember.lblMailError.Text = "Yes";
			ProjectData.ClearProjectError();
		}
	}
}
