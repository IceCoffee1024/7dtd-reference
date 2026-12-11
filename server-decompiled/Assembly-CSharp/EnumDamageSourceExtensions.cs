using System;

// Token: 0x02000548 RID: 1352
public static class EnumDamageSourceExtensions
{
	// Token: 0x06002C3B RID: 11323 RVA: 0x000CE60B File Offset: 0x000CC80B
	public static bool AffectedByArmor(this EnumDamageSource s)
	{
		return s == EnumDamageSource.External;
	}
}
