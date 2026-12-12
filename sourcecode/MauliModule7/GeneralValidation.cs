using System;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace MauliModule7;

public class GeneralValidation
{
	private string strNumber;

	[DebuggerNonUserCode]
	public GeneralValidation()
	{
	}

	public bool Vdate(string vd)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		bool result = true;
		if (!Information.IsDate((object)vd))
		{
			Interaction.MsgBox((object)Constant.SMsgDateValid, (MsgBoxStyle)0, (object)Constant.SIMsgWarn);
			result = false;
		}
		return result;
	}

	public bool VdateRange(DateTime vd1)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		bool result = true;
		int num = DateTime.Compare(Constant.socFYSTART, vd1);
		int num2 = DateTime.Compare(Constant.socFYEND, vd1);
		if (num > 0)
		{
			Interaction.MsgBox((object)("Valid Period " + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)), (MsgBoxStyle)0, (object)Constant.SIMsgWarn);
			result = false;
		}
		if (num2 < 0)
		{
			Interaction.MsgBox((object)("Valid Period " + Conversions.ToString(Constant.socFYSTART) + "-" + Conversions.ToString(Constant.socFYEND)), (MsgBoxStyle)0, (object)Constant.SIMsgWarn);
			result = false;
		}
		return result;
	}

	public bool VdateEqual(DateTime vd1)
	{
		bool result = true;
		if (DateTime.Compare(Constant.socFYSTART, vd1) == 0)
		{
			result = false;
		}
		return result;
	}

	public bool VdateRangeLower(DateTime vd1)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		bool result = true;
		int num = DateTime.Compare(Constant.socFYSTART, vd1);
		if (num > 0)
		{
			Interaction.MsgBox((object)("Period Should Greater than " + Conversions.ToString(Constant.socFYSTART)), (MsgBoxStyle)0, (object)Constant.SIMsgWarn);
			result = false;
		}
		return result;
	}

	public bool VdateLower(DateTime vd1, DateTime vd2)
	{
		bool flag = true;
		int num = DateTime.Compare(vd2, vd1);
		if (num > 0)
		{
			return false;
		}
		return true;
	}

	public bool VdateLessRange(DateTime vd1)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		bool result = true;
		int num = DateTime.Compare(Constant.socFYSTART, vd1);
		if (num <= 0)
		{
			Interaction.MsgBox((object)("Valid Date Less than " + Conversions.ToString(Constant.socFYSTART)), (MsgBoxStyle)0, (object)Constant.SIMsgWarn);
			result = false;
		}
		return result;
	}

	public static bool NValue(string NV)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (!Versioned.IsNumeric((object)NV))
		{
			Interaction.MsgBox((object)"Valid Only Numeric Value", (MsgBoxStyle)0, (object)Constant.SIMsgWarn);
			return false;
		}
		bool result = default(bool);
		return result;
	}

	public static string NumberToWords(int number)
	{
		if (number == 0)
		{
			return "zero";
		}
		if (number < 0)
		{
			return NumberToWords(Math.Abs(number));
		}
		string text = "";
		if (number / 10000000 > 0)
		{
			text = text + NumberToWords(number / 10000000) + " Corer ";
			number %= 10000000;
		}
		if (number / 100000 > 0)
		{
			text = text + NumberToWords(number / 100000) + " Lakh ";
			number %= 100000;
		}
		if (number / 1000 > 0)
		{
			text = text + NumberToWords(number / 1000) + " Thousand ";
			number %= 1000;
		}
		if (number / 100 > 0)
		{
			text = text + NumberToWords(number / 100) + " Hundred ";
			number %= 100;
		}
		if (number > 0)
		{
			if (Operators.CompareString(text, "", false) != 0)
			{
				text += "and ";
			}
			string[] array = new string[20]
			{
				"Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine",
				"Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen"
			};
			string[] array2 = new string[10] { "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };
			if (number < 20)
			{
				text += array[number];
			}
			else
			{
				text += array2[number / 10];
				if (number % 10 > 0)
				{
					text = text + "-" + array[number % 10];
				}
			}
		}
		return text;
	}

	public static string CRupees(string NV)
	{
		string text = "Rupees ";
		checked
		{
			if (Conversion.Val(NV.Trim()) > 0.0)
			{
				text = "Rupees " + NumberToWords((int)Math.Round(Math.Truncate(Conversion.Val(NV.Trim()))));
			}
			if (Conversion.Val(NV.Trim()) < 0.0)
			{
				text = "Credit Rupees " + NumberToWords((int)Math.Round(Math.Truncate(Conversion.Val(NV.Trim()))));
			}
			string text2 = Conversions.ToString(Math.Abs(Math.Round(Conversion.Val(NV.Trim()) - Math.Truncate(Conversion.Val(NV.Trim())), 2)));
			if (text2.Trim().Length == 3)
			{
				text2 = text2.Trim() + "0";
			}
			string text3 = default(string);
			if (text2.Trim().Length == 4)
			{
				text3 = " & " + NumberToWords(Conversions.ToInteger(text2.ToString().Substring(2, 2))) + " Paise Only ";
			}
			if (text2.Trim().Length == 1)
			{
				text3 = " Only ";
			}
			return text.Trim() + " " + text3.Trim();
		}
	}

	public static string MarNumberToWords(int number)
	{
		if (number == 0)
		{
			return "श\u0942न\u094dय";
		}
		if (number < 0)
		{
			return MarNumberToWords(Math.Abs(number));
		}
		string text = "";
		if (number / 10000000 > 0)
		{
			text = text + MarNumberToWords(number / 10000000) + " कर\u094bड ";
			number %= 10000000;
		}
		if (number / 100000 > 0)
		{
			text = text + MarNumberToWords(number / 100000) + " ल\u093eख  ";
			number %= 100000;
		}
		if (number / 1000 > 0)
		{
			text = text + MarNumberToWords(number / 1000) + " हज\u093eर ";
			number %= 1000;
		}
		if (number / 100 > 0)
		{
			text = text + MarNumberToWords(number / 100) + "श\u0947 ";
			number %= 100;
		}
		if (number > 0)
		{
			string[] array = new string[101]
			{
				"श\u0942न\u094dय", "एक", "द\u094bन", "त\u0940न", "च\u093eर", "प\u093eच", "सह\u093e", "स\u093eत", "आठ", "नऊ",
				"दह\u093e", "अकर\u093e", "ब\u093eर\u093e", "त\u0947र\u093e", "च\u094cद\u093e", "प\u0902धर\u093e", "स\u094bळ\u093e", "सतर\u093e", "अठर\u093e", "एक\u094bण\u0940स",
				"व\u0940स", "एकव\u0940स", "ब\u093eव\u0940स", "त\u0947व\u0940स", "च\u094cव\u0940स", "प\u0902चव\u0940स", "सव\u094dव\u0940स", "सत\u094dत\u093eव\u0940स", "अठ\u094dठ\u093eव\u0940स", "एक\u094bणत\u0940स",
				"त\u0940स", "एकत\u0940स", "बत\u094dत\u0940स", "त\u0947ह\u0947त\u094dत\u0940स", "च\u094cत\u0940स", "पस\u094dत\u0940स", "छत\u094dत\u0940स", "सदत\u0940स", "अडत\u0940स", "एक\u094bणच\u093eळ\u0940स",
				"च\u093eळ\u0940स", "एक\u094dक\u0947च\u093eळ\u0940स", "ब\u0947च\u093eळ\u0940स", "त\u094dर\u0947च\u093eळ\u0940स", "च\u094cव\u094dव\u0947च\u093eळ\u0940स", "प\u0902च\u0947च\u093eळ\u0940स", "स\u0947ह\u0947च\u093eळ\u0940स", "सत\u094dत\u0947च\u093eळ\u0940स", "अठ\u094dठ\u0947च\u093eळ\u0940स ", "एक\u094bणपन\u094dन\u093eस",
				"पन\u094dन\u093eस", "एक\u094dक\u093eवन", "ब\u093eवन", "त\u094dर\u0947पन\u094dन", "च\u094bपन", "प\u0902च\u093eवन\u094dन", "छपन\u094dन", "सत\u094dत\u093eवन", "अठ\u094dठ\u093eवन\u094dन", "एक\u094bणस\u093eठ",
				"स\u093eठ", "एकसष\u094dट", "ब\u093eसष\u094dट", "त\u094dर\u0947सष\u094dट", "च\u094cसष\u094dट", "प\u093eसष\u094dट", "सह\u093eसष\u094dट", "सद\u0941सष\u094dट", "अड\u0941सष\u094dट", "एक\u094bणसत\u094dतर",
				"सत\u094dतर", "एक\u093eहत\u094dतर", "ब\u093eहत\u094dतर", "त\u094dर\u094dय\u093eहत\u094dतर", "च\u094cर\u094d\u200dय\u093eहत\u094dतर", "प\u0902च\u094dय\u093eहत\u094dतर", "शह\u093eत\u094dतर", "सत\u094dय\u093eहत\u094dतर", "अठ\u094dठ\u093eहत\u094dतर", "एक\u094bणऐ\u0902श\u0940",
				"ऐ\u0902श\u0940", "एक\u094dय\u093eऐ\u0902श\u0940", "ब\u094dय\u093eऐ\u0902श\u0940", "त\u094dर\u094dय\u093eऐ\u0902श\u0940", "च\u094cर\u094d\u200dय\u093eऐ\u0902श\u0940", "प\u0902च\u094dय\u093eऐ\u0902श\u0940", "शह\u093eऐ\u0902श\u0940", "सत\u094dय\u093eऐ\u0902श\u0940", "अठ\u094dठय\u093eऐ\u0902श\u0940", "एक\u094bणनव\u094dवद",
				"नव\u094dवद", "एक\u094dय\u093eण\u094dणव", "ब\u094dय\u093eण\u094dणव", "त\u094dर\u094dय\u093eण\u094dणव", "च\u094cर\u094d\u200dय\u093eण\u094dणव", "प\u0902च\u094dय\u093eण\u094dणव", "शह\u093eण\u094dणव", "सत\u094dय\u093eण\u094dणव", "अठ\u094dठय\u093eण\u094dणव", "नव\u094dय\u093eण\u094dणव",
				"श\u0902भर"
			};
			string[] array2 = new string[10] { "श\u0942न\u094dय", "दह\u093e", "व\u0940स", "त\u0940स", "च\u093eळ\u0940स", "पन\u094dन\u093eस", "स\u093eठ", "सत\u094dतर", "ऐ\u0902श\u0940", "नव\u094dवद" };
			if (number < 100)
			{
				text += array[number];
			}
			else
			{
				text += array2[number / 10];
				if (number % 10 > 0)
				{
					text = text + "-" + array[number % 10];
				}
			}
		}
		return text;
	}

	public static string MARCRupees(string NV)
	{
		string text = "र\u0941पय\u0947  ";
		checked
		{
			if (Conversion.Val(NV.Trim()) > 0.0)
			{
				text = "र\u0941पय\u0947  " + MarNumberToWords((int)Math.Round(Math.Truncate(Conversion.Val(NV.Trim()))));
			}
			if (Conversion.Val(NV.Trim()) < 0.0)
			{
				text = "आग\u093eऊ र\u0941पय\u0947  " + MarNumberToWords((int)Math.Round(Math.Truncate(Conversion.Val(NV.Trim()))));
			}
			string text2 = Conversions.ToString(Math.Abs(Math.Round(Conversion.Val(NV.Trim()) - Math.Truncate(Conversion.Val(NV.Trim())), 2)));
			if (text2.Trim().Length == 3)
			{
				text2 = text2.Trim() + "0";
			}
			string text3 = default(string);
			if (text2.Trim().Length == 4)
			{
				text3 = " आण\u093f " + MarNumberToWords(Conversions.ToInteger(text2.ToString().Substring(2, 2))) + " प\u0948स\u0947 फक\u094dत ";
			}
			if (text2.Trim().Length == 1)
			{
				text3 = " फक\u094dत ";
			}
			return text.Trim() + " " + text3.Trim();
		}
	}
}
