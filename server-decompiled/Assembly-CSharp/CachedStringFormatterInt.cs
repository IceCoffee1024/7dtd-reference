using System;

// Token: 0x020013EE RID: 5102
public class CachedStringFormatterInt : CachedStringFormatter<int>
{
	// Token: 0x0600A026 RID: 40998 RVA: 0x003C822B File Offset: 0x003C642B
	public CachedStringFormatterInt()
		: base(new Func<int, string>(CachedStringFormatterInt.formatterFunc))
	{
	}

	// Token: 0x0600A027 RID: 40999 RVA: 0x003C823F File Offset: 0x003C643F
	[PublicizedFrom(EAccessModifier.Private)]
	public static string formatterFunc(int _i)
	{
		return _i.ToString();
	}
}
