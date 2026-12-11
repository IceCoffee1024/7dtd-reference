using System;

// Token: 0x02000491 RID: 1169
[Flags]
public enum EntityFlags : uint
{
	// Token: 0x040019AD RID: 6573
	None = 0U,
	// Token: 0x040019AE RID: 6574
	Player = 1U,
	// Token: 0x040019AF RID: 6575
	Zombie = 2U,
	// Token: 0x040019B0 RID: 6576
	Animal = 4U,
	// Token: 0x040019B1 RID: 6577
	Bandit = 8U,
	// Token: 0x040019B2 RID: 6578
	Edible = 16U,
	// Token: 0x040019B3 RID: 6579
	Timid = 32U,
	// Token: 0x040019B4 RID: 6580
	All = 4294967295U,
	// Token: 0x040019B5 RID: 6581
	AIHearing = 14U,
	// Token: 0x040019B6 RID: 6582
	AISmelling = 6U
}
