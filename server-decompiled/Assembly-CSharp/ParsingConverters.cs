using System;
using InControl;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02001132 RID: 4402
[XuiXmlAttributeConvertersClass]
[global::UnityEngine.Scripting.Preserve]
public static class ParsingConverters
{
	// Token: 0x06008B3B RID: 35643 RVA: 0x00352F28 File Offset: 0x00351128
	[XuiXmlAttributeConverter]
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool parseColor(string _inputValue, out Color _outputValue)
	{
		if (string.IsNullOrEmpty(_inputValue))
		{
			_outputValue = Color.white;
			return true;
		}
		if (_inputValue.Contains('.'))
		{
			return StringParsers.TryParseColor(_inputValue, out _outputValue);
		}
		Color32 color;
		if (!StringParsers.TryParseColor32(_inputValue, out color))
		{
			_outputValue = default(Color);
			return false;
		}
		_outputValue = color;
		return true;
	}

	// Token: 0x06008B3C RID: 35644 RVA: 0x00352F7C File Offset: 0x0035117C
	[XuiXmlAttributeConverter]
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool parseColor32(string _inputValue, out Color32 _outputValue)
	{
		if (string.IsNullOrEmpty(_inputValue))
		{
			_outputValue = Color.white;
			return true;
		}
		if (!_inputValue.Contains('.'))
		{
			return StringParsers.TryParseColor32(_inputValue, out _outputValue);
		}
		Color color;
		if (!StringParsers.TryParseColor(_inputValue, out color))
		{
			_outputValue = default(Color32);
			return false;
		}
		_outputValue = color;
		return true;
	}

	// Token: 0x06008B3D RID: 35645 RVA: 0x00352FD5 File Offset: 0x003511D5
	[XuiXmlAttributeConverter]
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool parseStringList(string _inputValue, out string[] _outputValue)
	{
		_outputValue = StringParsers.ParseList<string>(_inputValue, ';', (string _s, int _startIndex, int _endIndex) => _s.Substring(_startIndex, _endIndex - _startIndex + 1)).ToArray();
		return true;
	}

	// Token: 0x06008B3E RID: 35646 RVA: 0x00353006 File Offset: 0x00351206
	[XuiXmlAttributeConverter]
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool parseInputAction(string _value, out PlayerAction _outputValue)
	{
		if (_value == "")
		{
			_outputValue = null;
			return true;
		}
		_outputValue = LocalPlayerUI.primaryUI.playerInput.GUIActions.GetPlayerActionByName(_value);
		return _outputValue != null;
	}

	// Token: 0x06008B3F RID: 35647 RVA: 0x00353036 File Offset: 0x00351236
	[XuiXmlAttributeConverter]
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool parseColorToColor32(Color _inputValue, out Color32 _outputValue)
	{
		_outputValue = _inputValue;
		return true;
	}

	// Token: 0x06008B40 RID: 35648 RVA: 0x00353045 File Offset: 0x00351245
	[XuiXmlAttributeConverter]
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool parseColor32ToColor(Color32 _inputValue, out Color _outputValue)
	{
		_outputValue = _inputValue;
		return true;
	}

	// Token: 0x06008B41 RID: 35649 RVA: 0x00353054 File Offset: 0x00351254
	[XuiXmlAttributeConverter]
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool parseDoubleToFloat(double _inputValue, out float _outputValue)
	{
		_outputValue = (float)_inputValue;
		return true;
	}
}
