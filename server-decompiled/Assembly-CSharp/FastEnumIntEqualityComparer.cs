using System;
using System.Collections.Generic;

// Token: 0x02001436 RID: 5174
public class FastEnumIntEqualityComparer<TEnum> : IEqualityComparer<TEnum> where TEnum : struct, IConvertible
{
	// Token: 0x0600A20A RID: 41482 RVA: 0x003CF5DE File Offset: 0x003CD7DE
	[PublicizedFrom(EAccessModifier.Private)]
	public int ToInt(TEnum _enum)
	{
		return EnumInt32ToInt.Convert<TEnum>(_enum);
	}

	// Token: 0x0600A20B RID: 41483 RVA: 0x003CF5E6 File Offset: 0x003CD7E6
	public bool Equals(TEnum firstEnum, TEnum secondEnum)
	{
		return this.ToInt(firstEnum) == this.ToInt(secondEnum);
	}

	// Token: 0x0600A20C RID: 41484 RVA: 0x003CF5F8 File Offset: 0x003CD7F8
	public int GetHashCode(TEnum firstEnum)
	{
		return this.ToInt(firstEnum);
	}
}
