using System;

namespace XMLData.Parsers
{
	// Token: 0x0200168A RID: 5770
	public static class intParser
	{
		// Token: 0x0600B4FE RID: 46334 RVA: 0x0043C907 File Offset: 0x0043AB07
		public static int Parse(string _value)
		{
			return int.Parse(_value);
		}

		// Token: 0x0600B4FF RID: 46335 RVA: 0x003C823F File Offset: 0x003C643F
		public static string Unparse(int _value)
		{
			return _value.ToString();
		}
	}
}
