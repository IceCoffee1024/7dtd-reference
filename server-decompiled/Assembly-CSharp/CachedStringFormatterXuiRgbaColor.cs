using System;
using UnityEngine;

// Token: 0x020013F0 RID: 5104
public class CachedStringFormatterXuiRgbaColor : CachedStringFormatter<Color32>
{
	// Token: 0x0600A02A RID: 41002 RVA: 0x003C8278 File Offset: 0x003C6478
	public CachedStringFormatterXuiRgbaColor()
		: base(new Func<Color32, string>(CachedStringFormatterXuiRgbaColor.formatterFunc))
	{
		this.comparer1 = Color32EqualityComparer.Instance;
	}

	// Token: 0x0600A02B RID: 41003 RVA: 0x003C8297 File Offset: 0x003C6497
	[PublicizedFrom(EAccessModifier.Private)]
	public static string formatterFunc(Color32 _color)
	{
		return _color.ToXuiColorString();
	}
}
