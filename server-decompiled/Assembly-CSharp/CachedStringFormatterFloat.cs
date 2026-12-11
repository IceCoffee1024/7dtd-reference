using System;

// Token: 0x020013EF RID: 5103
public class CachedStringFormatterFloat : CachedStringFormatter<float>
{
	// Token: 0x0600A028 RID: 41000 RVA: 0x003C8248 File Offset: 0x003C6448
	public CachedStringFormatterFloat(string _format = null)
		: base(null)
	{
		this.formatter = new Func<float, string>(this.formatterFunc);
		this.format = _format;
	}

	// Token: 0x0600A029 RID: 41001 RVA: 0x003C826A File Offset: 0x003C646A
	[PublicizedFrom(EAccessModifier.Private)]
	public string formatterFunc(float _f)
	{
		return _f.ToCultureInvariantString(this.format);
	}

	// Token: 0x04007954 RID: 31060
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly string format;
}
