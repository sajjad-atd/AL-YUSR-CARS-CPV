using System;
using System.Collections.Generic;
using System.Text;


class AmountInWrods
{
	public static string FigureToWords(long Figure)
	{
		if (Figure.ToString().Contains(".")) Figure = long.Parse(Figure.ToString().Split((".").ToCharArray())[0]);
		string txt = "";
		if (Figure < 100000)
			txt = _OneTo99999(Figure);
		else if (Figure < 1000000)
			txt = _HundradThusandto1000000(Figure);
		else if (Figure < 1000000000)
			txt = _Millionto1000000000(Figure);
		else if (Figure < 1000000000000)
			txt = _BillionTo999999999999(Figure);
		else if (Figure < 1000000000000000)
			txt = TrillionTo999999999999999(Figure);
		return txt;
	}
	public static string TrillionTo999999999999999(long Figure)
	{
		string txt;
		if (Figure / 1000000000000 < 20)
			txt = _OneTo19(Figure / 1000000000000);
		else if (Figure / 1000000000000 <= 99)
			txt = _TwentyTo99(Figure / 1000000000000);
		else
			txt = _HundradTo999(Figure / 1000000000000);
		txt += "Trillion " + _BillionTo999999999999(Figure % 1000000000000);
		return txt;
	}
	public static string _BillionTo999999999999(long Figure)
	{
		string txt;
		if (Figure / 1000000000 < 20)
			txt = _OneTo19(Figure / 1000000000);
		else if (Figure / 1000000000 <= 99)
			txt = _TwentyTo99(Figure / 1000000000);
		else
			txt = _HundradTo999(Figure / 1000000000);
		txt += "Billion " + _Millionto1000000000(Figure % 1000000000);
		return txt;
	}
	public static string _Millionto1000000000(long Figure)
	{
		string txt;
		if (Figure / 1000000 < 20)
			txt = _OneTo19(Figure / 1000000);
		else if (Figure / 1000000 <= 99)
			txt = _TwentyTo99(Figure / 1000000);
		else
			txt = _HundradTo999(Figure / 1000000);
		txt += "Million " + _HundradThusandto1000000(Figure % 1000000);
		return txt;
	}
	public static string _HundradThusandto1000000(long Figure)
	{
		string txt;
		txt = _HundradTo999(Figure / 1000);
		txt += "Thousand " + _OneTo99999(Figure % 1000);
		return txt;
	}
	public static string _Thusandto99999(long Figure)
	{
		string txt;
		if ((Figure / 1000) < 20)
			txt = _OneTo19(Figure / 1000);
		else
			txt = _TwentyTo99(Figure / 1000);
		txt += "Thousand " + _TwentyTo99(Figure % 1000);
		return txt;
	}
	public static string _HundradTo999(long Figure)
	{
		string txt;
		txt = _OneTo19(Figure / 100);
		if (Figure % 100 < 20)
			txt += "Hundred " + _OneTo19(Figure % 100);
		else if (Figure % 100 < 99)
			txt += "Hundred " + _TwentyTo99(Figure % 100);
		else
			txt += "Hundred " + _TwentyTo99(Figure % 100);
		return txt;
	}
	public static string _TwentyTo99(long Figure)
	{
		if (Figure == 0) return "";
		string Words = "";
		if (Figure > 100)
			Words += _OneTo19(Figure / 100) + "Hundred " + _TwentyTo99(Figure % 100);
		else if (Figure < 20)
			Words += _OneTo19(Figure);
		else if (Figure == 20)
			Words += "Twenty ";
		else if (Figure > 20 && Figure < 30)
			Words += "Twenty " + _OneTo19(Figure % 20);
		else if (Figure == 30)
			Words += "Thirty ";
		else if (Figure > 30 && Figure < 40)
			Words += "Thirty " + _OneTo19(Figure % 30);
		else if (Figure == 40)
			Words += "Forty ";
		else if (Figure > 40 && Figure < 50)
			Words += "Forty " + _OneTo19(Figure % 40);
		else if (Figure == 50)
			Words += "Fifty ";
		else if (Figure > 50 && Figure < 60)
			Words += "Fifty " + _OneTo19(Figure % 50);
		else if (Figure == 60)
			Words += "Sixty ";
		else if (Figure > 60 && Figure < 70)
			Words += "Sixty " + _OneTo19(Figure % 60);
		else if (Figure == 70)
			Words += "Seventy ";
		else if (Figure > 70 && Figure < 80)
			Words += "Seventy " + _OneTo19(Figure % 70);
		else if (Figure == 80)
			Words += "Eighty ";
		else if (Figure > 80 && Figure < 90)
			Words += "Eighty " + _OneTo19(Figure % 80);
		else if (Figure == 90)
			Words += "Ninety ";
		else if (Figure > 90 && Figure < 100)
			Words += "Ninety " + _OneTo19(Figure % 90);
		else if (Figure == 100)
			Words += _HundradTo999(Figure);
		else
			throw new Exception("Error In Method _20to99(int Fig)");
		return Words;
	}
	public static string _OneTo19(long Figure)
	{
		string Words = "";
		switch (Figure)
		{
			case 1:
				Words = "One ";
				break;
			case 2:
				Words = "Two ";
				break;
			case 3:
				Words = "Three ";
				break;
			case 4:
				Words = "Four ";
				break;
			case 5:
				Words = "Five ";
				break;
			case 6:
				Words = "Six ";
				break;
			case 7:
				Words = "Seven ";
				break;
			case 8:
				Words = "Eight ";
				break;
			case 9:
				Words = "Nine ";
				break;
			case 10:
				Words = "Ten ";
				break;
			case 11:
				Words = "Eleven ";
				break;
			case 12:
				Words = "Twelve ";
				break;
			case 13:
				Words = "Thirteen ";
				break;
			case 14:
				Words = "Fourteen ";
				break;
			case 15:
				Words = "Fifteen ";
				break;
			case 16:
				Words = "Sixteen ";
				break;
			case 17:
				Words = "Seventeen ";
				break;
			case 18:
				Words = "Eighteen ";
				break;
			case 19:
				Words = "Nineteen ";
				break;
		}
		return Words;
	}
	public static string _OneTo99999(long Figure)
	{
		string txt = "";
		if (Figure < 20)
			txt = _OneTo19(Figure);
		else if (Figure < 100)
			txt = _TwentyTo99(Figure);
		else if (Figure < 1000)
			txt = _HundradTo999(Figure);
		else if (Figure < 1000000)
			txt = _Thusandto99999(Figure);
		return txt;
	}
}
