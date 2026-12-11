using System;
using Unity.Collections.LowLevel.Unsafe;

// Token: 0x02001437 RID: 5175
public static class FastEnumConverter<TEnum> where TEnum : struct, IConvertible
{
	// Token: 0x0600A20E RID: 41486 RVA: 0x003CF601 File Offset: 0x003CD801
	public static int ToInt(TEnum _enum)
	{
		return (int)((long)UnsafeUtility.EnumToInt<TEnum>(_enum) & FastEnumConverter<TEnum>.underlyingMask);
	}

	// Token: 0x04007A0D RID: 31245
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly int underlyingSize = UnsafeUtility.SizeOf(Enum.GetUnderlyingType(typeof(TEnum)));

	// Token: 0x04007A0E RID: 31246
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly long underlyingMask = ((FastEnumConverter<TEnum>.underlyingSize >= 8) ? (-1L) : ((1L << FastEnumConverter<TEnum>.underlyingSize * 8) - 1L));
}
