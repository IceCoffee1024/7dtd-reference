using System;

// Token: 0x02000106 RID: 262
[Flags]
public enum EBlockRotationClasses
{
	// Token: 0x0400070A RID: 1802
	None = 0,
	// Token: 0x0400070B RID: 1803
	Basic90 = 1,
	// Token: 0x0400070C RID: 1804
	Headfirst = 2,
	// Token: 0x0400070D RID: 1805
	Sideways = 4,
	// Token: 0x0400070E RID: 1806
	Basic45 = 8,
	// Token: 0x0400070F RID: 1807
	Basic90And45 = 9,
	// Token: 0x04000710 RID: 1808
	No45 = 7,
	// Token: 0x04000711 RID: 1809
	Advanced = 6,
	// Token: 0x04000712 RID: 1810
	All = 15
}
