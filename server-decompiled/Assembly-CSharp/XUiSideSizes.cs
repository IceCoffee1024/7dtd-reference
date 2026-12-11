using System;
using System.Globalization;

// Token: 0x020011AA RID: 4522
public readonly struct XUiSideSizes
{
	// Token: 0x1700118E RID: 4494
	// (get) Token: 0x060090A9 RID: 37033 RVA: 0x00367C12 File Offset: 0x00365E12
	public int SumLeftRight
	{
		get
		{
			return this.Left + this.Right;
		}
	}

	// Token: 0x1700118F RID: 4495
	// (get) Token: 0x060090AA RID: 37034 RVA: 0x00367C21 File Offset: 0x00365E21
	public int SumTopBottom
	{
		get
		{
			return this.Top + this.Bottom;
		}
	}

	// Token: 0x060090AB RID: 37035 RVA: 0x00367C30 File Offset: 0x00365E30
	public XUiSideSizes(int _left, int _right, int _top, int _bottom)
	{
		this.Left = _left;
		this.Right = _right;
		this.Top = _top;
		this.Bottom = _bottom;
	}

	// Token: 0x060090AC RID: 37036 RVA: 0x00367C4F File Offset: 0x00365E4F
	public XUiSideSizes SetLeft(int _value)
	{
		return new XUiSideSizes(_value, this.Right, this.Top, this.Bottom);
	}

	// Token: 0x060090AD RID: 37037 RVA: 0x00367C69 File Offset: 0x00365E69
	public XUiSideSizes SetRight(int _value)
	{
		return new XUiSideSizes(this.Left, _value, this.Top, this.Bottom);
	}

	// Token: 0x060090AE RID: 37038 RVA: 0x00367C83 File Offset: 0x00365E83
	public XUiSideSizes SetTop(int _value)
	{
		return new XUiSideSizes(this.Left, this.Right, _value, this.Bottom);
	}

	// Token: 0x060090AF RID: 37039 RVA: 0x00367C9D File Offset: 0x00365E9D
	public XUiSideSizes SetBottom(int _value)
	{
		return new XUiSideSizes(this.Left, this.Right, this.Top, _value);
	}

	// Token: 0x060090B0 RID: 37040 RVA: 0x00367CB8 File Offset: 0x00365EB8
	public static bool TryParse(string _value, out XUiSideSizes _result, string _valueName)
	{
		StringParsers.SeparatorPositions separatorPositions = StringParsers.GetSeparatorPositions(_value, ',', 3, 0, -1);
		if (separatorPositions.TotalFound > 3)
		{
			Log.Warning(string.Format("[XUi] Invalid number of values for {0}: {1}, max of 4 expected (input string: '{2}')", _valueName, separatorPositions.TotalFound, _value));
			_result = default(XUiSideSizes);
			return false;
		}
		int num;
		if (!StringParsers.TryParseSInt32(_value, out num, 0, separatorPositions.Sep1 - 1, NumberStyles.Integer))
		{
			Log.Warning(string.Concat(new string[] { "[XUi] ", _valueName, " can not be parsed, not an integer as 1st value (input string: '", _value, "')" }));
			_result = default(XUiSideSizes);
			return false;
		}
		if (separatorPositions.TotalFound == 0)
		{
			_result = new XUiSideSizes(num, num, num, num);
			return true;
		}
		int num2;
		if (!StringParsers.TryParseSInt32(_value, out num2, separatorPositions.Sep1 + 1, separatorPositions.Sep2 - 1, NumberStyles.Integer))
		{
			Log.Warning(string.Concat(new string[] { "[XUi] ", _valueName, " can not be parsed, not an integer as 2nd value (input string: '", _value, "')" }));
			_result = default(XUiSideSizes);
			return false;
		}
		if (separatorPositions.TotalFound == 1)
		{
			_result = new XUiSideSizes(num2, num2, num, num);
			return true;
		}
		int num3;
		if (!StringParsers.TryParseSInt32(_value, out num3, separatorPositions.Sep2 + 1, separatorPositions.Sep3 - 1, NumberStyles.Integer))
		{
			Log.Warning(string.Concat(new string[] { "[XUi] ", _valueName, " can not be parsed, not an integer as 3rd value (input string: '", _value, "')" }));
			_result = default(XUiSideSizes);
			return false;
		}
		if (separatorPositions.TotalFound == 2)
		{
			_result = new XUiSideSizes(num2, num2, num, num3);
			return true;
		}
		int num4;
		if (!StringParsers.TryParseSInt32(_value, out num4, separatorPositions.Sep3 + 1, separatorPositions.Sep4 - 1, NumberStyles.Integer))
		{
			Log.Warning(string.Concat(new string[] { "[XUi] ", _valueName, " can not be parsed, not an integer as 4th value (input string: '", _value, "')" }));
			_result = default(XUiSideSizes);
			return false;
		}
		_result = new XUiSideSizes(num4, num2, num, num3);
		return true;
	}

	// Token: 0x040069DB RID: 27099
	public readonly int Left;

	// Token: 0x040069DC RID: 27100
	public readonly int Right;

	// Token: 0x040069DD RID: 27101
	public readonly int Top;

	// Token: 0x040069DE RID: 27102
	public readonly int Bottom;
}
