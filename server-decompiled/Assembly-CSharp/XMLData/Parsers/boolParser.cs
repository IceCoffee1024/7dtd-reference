using System;
using XMLData.Exceptions;

namespace XMLData.Parsers
{
	// Token: 0x02001685 RID: 5765
	public static class boolParser
	{
		// Token: 0x0600B4F3 RID: 46323 RVA: 0x0043C697 File Offset: 0x0043A897
		public static bool Parse(string _value)
		{
			if (_value == "true")
			{
				return true;
			}
			if (_value == "false")
			{
				return false;
			}
			throw new InvalidValueException("Expected bool value, found \"" + _value + "\"", -1);
		}

		// Token: 0x0600B4F4 RID: 46324 RVA: 0x0043C6CD File Offset: 0x0043A8CD
		public static string Unparse(bool _value)
		{
			if (!_value)
			{
				return "false";
			}
			return "true";
		}
	}
}
