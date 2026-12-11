using System;

// Token: 0x020013E0 RID: 5088
[Flags]
public enum BlockFaceFlag
{
	// Token: 0x04007917 RID: 30999
	None = 0,
	// Token: 0x04007918 RID: 31000
	Top = 1,
	// Token: 0x04007919 RID: 31001
	Bottom = 2,
	// Token: 0x0400791A RID: 31002
	North = 4,
	// Token: 0x0400791B RID: 31003
	West = 8,
	// Token: 0x0400791C RID: 31004
	South = 16,
	// Token: 0x0400791D RID: 31005
	East = 32,
	// Token: 0x0400791E RID: 31006
	All = 63,
	// Token: 0x0400791F RID: 31007
	Solid = 63,
	// Token: 0x04007920 RID: 31008
	Axials = 60
}
