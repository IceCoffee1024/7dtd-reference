using System;

namespace XMLData.Parsers
{
	// Token: 0x02001688 RID: 5768
	public static class EnumParser
	{
		// Token: 0x0600B4FA RID: 46330 RVA: 0x003E93EF File Offset: 0x003E75EF
		public static TEnum Parse<TEnum>(string _value) where TEnum : struct, IConvertible
		{
			return EnumUtils.Parse<TEnum>(_value, false);
		}

		// Token: 0x0600B4FB RID: 46331 RVA: 0x0043C8C7 File Offset: 0x0043AAC7
		public static string Unparse<TEnum>(TEnum _value) where TEnum : struct, IConvertible
		{
			return _value.ToStringCached<TEnum>();
		}
	}
}
