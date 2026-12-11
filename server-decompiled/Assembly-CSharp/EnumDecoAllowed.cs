using System;

// Token: 0x02000C3E RID: 3134
[Flags]
public enum EnumDecoAllowed : byte
{
	// Token: 0x04004A12 RID: 18962
	Everything = 0,
	// Token: 0x04004A13 RID: 18963
	SlopeLo = 1,
	// Token: 0x04004A14 RID: 18964
	SlopeHi = 2,
	// Token: 0x04004A15 RID: 18965
	SizeLo = 4,
	// Token: 0x04004A16 RID: 18966
	SizeHi = 8,
	// Token: 0x04004A17 RID: 18967
	StreetOnly = 16,
	// Token: 0x04004A18 RID: 18968
	Nothing = 255
}
