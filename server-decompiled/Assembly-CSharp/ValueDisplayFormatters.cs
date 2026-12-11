using System;
using System.Text;
using UnityEngine;

// Token: 0x02001527 RID: 5415
public static class ValueDisplayFormatters
{
	// Token: 0x0600A9A2 RID: 43426 RVA: 0x003F490C File Offset: 0x003F2B0C
	public static double RoundToSignificantDigits(this double _value, int _digits)
	{
		if (_value == 0.0)
		{
			return 0.0;
		}
		double num = Math.Pow(10.0, Math.Floor(Math.Log10(Math.Abs(_value))) + 1.0);
		return num * Math.Round(_value / num, _digits);
	}

	// Token: 0x0600A9A3 RID: 43427 RVA: 0x003F4964 File Offset: 0x003F2B64
	public static string FormatNumberWithMetricPrefix(this double _value, bool _allowDecimals = true, int _significantDigits = 3)
	{
		int num = 5;
		double num2 = (double)Math.Sign(_value);
		double num3 = Math.Abs(_value);
		if (_allowDecimals)
		{
			num3 = num3.RoundToSignificantDigits(_significantDigits);
			while (num3 > 1000.0)
			{
				num3 /= 1000.0;
				num++;
			}
			while (num3 != 0.0 && num3 < 1.0)
			{
				num3 *= 1000.0;
				num--;
			}
			if (num >= 0 && num < ValueDisplayFormatters.metricPrefixes.Length)
			{
				return (num2 * num3).ToCultureInvariantString("G" + _significantDigits.ToString()) + ((num != 5) ? ValueDisplayFormatters.metricPrefixes[num].ToString() : "");
			}
		}
		else
		{
			while (num3 > 10000.0)
			{
				num3 /= 1000.0;
				num++;
			}
			while (num3 != 0.0 && num3 < 10.0)
			{
				num3 *= 1000.0;
				num--;
			}
			if (num >= 0 && num < ValueDisplayFormatters.metricPrefixes.Length)
			{
				return (num2 * num3).ToCultureInvariantString("0") + ((num != 5) ? ValueDisplayFormatters.metricPrefixes[num].ToString() : "");
			}
		}
		return _value.ToCultureInvariantString("g");
	}

	// Token: 0x17001408 RID: 5128
	// (get) Token: 0x0600A9A4 RID: 43428 RVA: 0x003F4AB3 File Offset: 0x003F2CB3
	public static bool UseEnglishCardinalDirections
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return GamePrefs.GetBool(EnumGamePrefs.OptionsUiCompassUseEnglishCardinalDirections);
		}
	}

	// Token: 0x17001409 RID: 5129
	// (get) Token: 0x0600A9A5 RID: 43429 RVA: 0x003F4ABF File Offset: 0x003F2CBF
	public static string CardinalDirectionsLanguage
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (!ValueDisplayFormatters.UseEnglishCardinalDirections)
			{
				return null;
			}
			return "english";
		}
	}

	// Token: 0x0600A9A6 RID: 43430 RVA: 0x003F4ACF File Offset: 0x003F2CCF
	public static string WorldPos(Vector3 _pos, string _delim = " ", bool _useLongGeoDirs = false)
	{
		return ValueDisplayFormatters.WorldPosLongitude(_pos, _useLongGeoDirs) + _delim + ValueDisplayFormatters.WorldPosLatitude(_pos, _useLongGeoDirs);
	}

	// Token: 0x0600A9A7 RID: 43431 RVA: 0x003F4AE8 File Offset: 0x003F2CE8
	public static string WorldPosLatitude(Vector3 _pos, bool _useLongGeoDirs = false)
	{
		string cardinalDirectionsLanguage = ValueDisplayFormatters.CardinalDirectionsLanguage;
		string text = Localization.Get("geoDirection" + ((_pos.z >= 0f) ? "N" : "S") + (_useLongGeoDirs ? "Long" : ""), false, cardinalDirectionsLanguage);
		string text2 = Utils.FastAbs(_pos.z).ToCultureInvariantString("0");
		return string.Format(Localization.Get("geoLocationSingleAxis", false, cardinalDirectionsLanguage), text2, text);
	}

	// Token: 0x0600A9A8 RID: 43432 RVA: 0x003F4B60 File Offset: 0x003F2D60
	public static string WorldPosLongitude(Vector3 _pos, bool _useLongGeoDirs = false)
	{
		string cardinalDirectionsLanguage = ValueDisplayFormatters.CardinalDirectionsLanguage;
		string text = Localization.Get("geoDirection" + ((_pos.x >= 0f) ? "E" : "W") + (_useLongGeoDirs ? "Long" : ""), false, cardinalDirectionsLanguage);
		string text2 = Utils.FastAbs(_pos.x).ToCultureInvariantString("0");
		return string.Format(Localization.Get("geoLocationSingleAxis", false, cardinalDirectionsLanguage), text2, text);
	}

	// Token: 0x0600A9A9 RID: 43433 RVA: 0x003F4BD8 File Offset: 0x003F2DD8
	public static string Direction(GameUtils.DirEightWay _direction, bool _useLongGeoDirs = false)
	{
		string cardinalDirectionsLanguage = ValueDisplayFormatters.CardinalDirectionsLanguage;
		return Localization.Get("geoDirection" + _direction.ToStringCached<GameUtils.DirEightWay>() + (_useLongGeoDirs ? "Long" : ""), false, cardinalDirectionsLanguage);
	}

	// Token: 0x0600A9AA RID: 43434 RVA: 0x003F4C14 File Offset: 0x003F2E14
	public static string WorldTime(ulong _worldTime, string _format)
	{
		ValueTuple<int, int, int> valueTuple = GameUtils.WorldTimeToElements(_worldTime);
		int item = valueTuple.Item1;
		int item2 = valueTuple.Item2;
		int item3 = valueTuple.Item3;
		return string.Format(_format, item, item2, item3);
	}

	// Token: 0x0600A9AB RID: 43435 RVA: 0x003F4C54 File Offset: 0x003F2E54
	public static string Distance(float _distance, bool _useLongDistanceName)
	{
		string text = Localization.Get("geoDistanceTemplate", false, null);
		string text2;
		if (_distance > 1000f)
		{
			text2 = Localization.Get(_useLongDistanceName ? "geoDistanceKmLong" : "geoDistanceKm", false, null);
			return string.Format(text, (_distance / 1000f).ToCultureInvariantString("0.0"), text2);
		}
		text2 = Localization.Get(_useLongDistanceName ? "geoDistanceMLong" : "geoDistanceM", false, null);
		if (_distance > 100f)
		{
			return string.Format(text, _distance.ToCultureInvariantString("0"), text2);
		}
		return string.Format(text, _distance.ToCultureInvariantString("0.0"), text2);
	}

	// Token: 0x0600A9AC RID: 43436 RVA: 0x003F4CEA File Offset: 0x003F2EEA
	public static string Distance(float _distance)
	{
		return ValueDisplayFormatters.Distance(_distance, false);
	}

	// Token: 0x0600A9AD RID: 43437 RVA: 0x003F4CF4 File Offset: 0x003F2EF4
	public static string DateAge(DateTime _dateTime)
	{
		TimeSpan timeSpan = DateTime.Now - _dateTime;
		if (timeSpan.TotalHours < 24.0)
		{
			return string.Format(Localization.Get("timeAgeHours", false, null), Mathf.RoundToInt((float)timeSpan.TotalHours));
		}
		if (timeSpan.TotalDays < 7.0)
		{
			return string.Format(Localization.Get("timeAgeDays", false, null), Mathf.RoundToInt((float)timeSpan.TotalDays));
		}
		if (timeSpan.TotalDays < 31.0)
		{
			return string.Format(Localization.Get("timeAgeWeeks", false, null), Mathf.RoundToInt((float)(timeSpan.TotalDays / 7.0)));
		}
		if (timeSpan.TotalDays < 365.0)
		{
			return string.Format(Localization.Get("timeAgeMonths", false, null), Mathf.RoundToInt((float)(timeSpan.TotalDays / 31.0)));
		}
		return string.Format(Localization.Get("timeAgeYears", false, null), Mathf.RoundToInt((float)(timeSpan.TotalDays / 365.0)));
	}

	// Token: 0x0600A9AE RID: 43438 RVA: 0x003F4E28 File Offset: 0x003F3028
	public static string Temperature(float _fahrenheit, int _decimals = -1)
	{
		string text = "°F";
		if (GamePrefs.GetBool(EnumGamePrefs.OptionsTempCelsius))
		{
			_fahrenheit = Utils.ToCelsius(_fahrenheit);
			text = "°C";
			if (_decimals < 0)
			{
				_decimals = 1;
			}
		}
		else if (_decimals < 0)
		{
			_decimals = 0;
		}
		return _fahrenheit.ToString(string.Format("F{0}", _decimals)) + text;
	}

	// Token: 0x0600A9AF RID: 43439 RVA: 0x003F4E84 File Offset: 0x003F3084
	public static string TemperatureRelative(float _fahrenheit, int _decimals)
	{
		string text = "°F";
		if (GamePrefs.GetBool(EnumGamePrefs.OptionsTempCelsius))
		{
			_fahrenheit = Utils.ToRelativeCelsius(_fahrenheit);
			text = "°C";
		}
		return ((_fahrenheit >= 0f) ? "+" : "") + _fahrenheit.ToString(string.Format("F{0}", _decimals)) + text;
	}

	// Token: 0x0600A9B0 RID: 43440 RVA: 0x003F4EE4 File Offset: 0x003F30E4
	public static string RomanNumber(int _value)
	{
		if (_value <= 0)
		{
			Log.Warning(string.Format("{0}: Trying to convert {1} - this method is meant for positive numbers only.", "RomanNumber", _value));
			return _value.ToString();
		}
		if (_value >= 4000)
		{
			Log.Warning(string.Format("{0}: Trying to convert {1} - this method is meant for numbers below 4000.", "RomanNumber", _value));
			return _value.ToString();
		}
		if (_value <= 10)
		{
			return ValueDisplayFormatters.romanNumbers[_value];
		}
		StringBuilder stringBuilder = new StringBuilder();
		while (_value > 0)
		{
			if (_value >= 1000)
			{
				stringBuilder.Append("M");
				_value -= 1000;
			}
			else if (_value >= 900)
			{
				stringBuilder.Append("CM");
				_value -= 900;
			}
			else if (_value >= 500)
			{
				stringBuilder.Append("D");
				_value -= 500;
			}
			else if (_value >= 400)
			{
				stringBuilder.Append("CD");
				_value -= 400;
			}
			else if (_value >= 100)
			{
				stringBuilder.Append("C");
				_value -= 100;
			}
			else if (_value >= 90)
			{
				stringBuilder.Append("XC");
				_value -= 90;
			}
			else if (_value >= 50)
			{
				stringBuilder.Append("L");
				_value -= 50;
			}
			else if (_value >= 40)
			{
				stringBuilder.Append("XL");
				_value -= 40;
			}
			else if (_value >= 10)
			{
				stringBuilder.Append("X");
				_value -= 10;
			}
			else
			{
				stringBuilder.Append(ValueDisplayFormatters.romanNumbers[_value]);
				_value = 0;
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0600A9B1 RID: 43441 RVA: 0x003F507C File Offset: 0x003F327C
	public static string MemoryMiB(long _bytes)
	{
		return (_bytes / 1024L / 1024L).ToString() + " MiB";
	}

	// Token: 0x04007DB9 RID: 32185
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly char[] metricPrefixes = new char[]
	{
		'f', 'p', 'n', 'µ', 'm', ' ', 'k', 'M', 'G', 'T',
		'P'
	};

	// Token: 0x04007DBA RID: 32186
	[PublicizedFrom(EAccessModifier.Private)]
	public const int BaseMetricPrefixIndex = 5;

	// Token: 0x04007DBB RID: 32187
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly string[] romanNumbers = new string[]
	{
		"", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX",
		"X"
	};
}
