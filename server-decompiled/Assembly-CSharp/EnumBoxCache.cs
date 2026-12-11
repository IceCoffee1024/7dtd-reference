using System;
using System.Collections.Generic;

// Token: 0x0200112C RID: 4396
[PublicizedFrom(EAccessModifier.Internal)]
public sealed class EnumBoxCache<TEnum>
{
	// Token: 0x06008B1F RID: 35615 RVA: 0x00352713 File Offset: 0x00350913
	[PublicizedFrom(EAccessModifier.Private)]
	public EnumBoxCache()
	{
	}

	// Token: 0x06008B20 RID: 35616 RVA: 0x00352728 File Offset: 0x00350928
	public object GetBoxed(TEnum _value)
	{
		object obj;
		if (!this.boxes.TryGetValue(_value, out obj))
		{
			obj = _value;
			this.boxes[_value] = obj;
		}
		return obj;
	}

	// Token: 0x0400675E RID: 26462
	public static readonly EnumBoxCache<TEnum> Instance = new EnumBoxCache<TEnum>();

	// Token: 0x0400675F RID: 26463
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<TEnum, object> boxes = new Dictionary<TEnum, object>();
}
