using System;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using MauliModule7.My;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

public class cEmailOs
{
	[DebuggerNonUserCode]
	public cEmailOs()
	{
	}

	public void Main(object sText, object vMailPassword, object vfromMailId, object vtoMailId)
	{
		MailMessage mailMessage = new MailMessage();
		mailMessage.From = new MailAddress(Conversions.ToString(vfromMailId));
		MailAddressCollection to = mailMessage.To;
		object[] array = new object[1] { RuntimeHelpers.GetObjectValue(vtoMailId) };
		bool[] array2 = new bool[1] { true };
		NewLateBinding.LateCall((object)to, (Type)null, "Add", array, (string[])null, (Type[])null, array2, true);
		if (array2[0])
		{
			vtoMailId = RuntimeHelpers.GetObjectValue(array[0]);
		}
		mailMessage.Subject = Conversions.ToString(sText);
		mailMessage.Body = MyProject.Forms.frmEmailMemberAccount.txtBodyOs.Text + Constant.societyname;
		SmtpClient smtpClient = new SmtpClient("smtp.gmail.com");
		smtpClient.Port = 587;
		smtpClient.Credentials = new NetworkCredential(Conversions.ToString(vfromMailId), Conversions.ToString(vMailPassword));
		smtpClient.EnableSsl = true;
		try
		{
			smtpClient.Send(mailMessage);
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
