using System;
using XMLData.Exceptions;

namespace XMLData.Parsers
{
	// Token: 0x02001689 RID: 5769
	public static class floatParser
	{
		// Token: 0x0600B4FC RID: 46332 RVA: 0x0043C8D0 File Offset: 0x0043AAD0
		public static float Parse(string _value)
		{
			float num;
			if (StringParsers.TryParseFloat(_value, out num))
			{
				return num;
			}
			throw new InvalidValueException("Expected float value, found \"" + _value + "\"", -1);
		}

		// Token: 0x0600B4FD RID: 46333 RVA: 0x0043C8FF File Offset: 0x0043AAFF
		public static string Unparse(float _value)
		{
			return _value.ToCultureInvariantString();
		}
	}
}
