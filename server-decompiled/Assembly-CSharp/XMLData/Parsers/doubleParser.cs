using System;
using XMLData.Exceptions;

namespace XMLData.Parsers
{
	// Token: 0x02001687 RID: 5767
	public static class doubleParser
	{
		// Token: 0x0600B4F8 RID: 46328 RVA: 0x0043C890 File Offset: 0x0043AA90
		public static double Parse(string _value)
		{
			double num;
			if (StringParsers.TryParseDouble(_value, out num))
			{
				return num;
			}
			throw new InvalidValueException("Expected double value, found \"" + _value + "\"", -1);
		}

		// Token: 0x0600B4F9 RID: 46329 RVA: 0x0043C8BF File Offset: 0x0043AABF
		public static string Unparse(double _value)
		{
			return _value.ToCultureInvariantString();
		}
	}
}
