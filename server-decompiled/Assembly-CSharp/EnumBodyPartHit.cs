using System;

// Token: 0x0200046E RID: 1134
[Flags]
public enum EnumBodyPartHit
{
	// Token: 0x040017C2 RID: 6082
	None = 0,
	// Token: 0x040017C3 RID: 6083
	Torso = 1,
	// Token: 0x040017C4 RID: 6084
	Head = 2,
	// Token: 0x040017C5 RID: 6085
	LeftUpperArm = 4,
	// Token: 0x040017C6 RID: 6086
	RightUpperArm = 8,
	// Token: 0x040017C7 RID: 6087
	LeftUpperLeg = 16,
	// Token: 0x040017C8 RID: 6088
	RightUpperLeg = 32,
	// Token: 0x040017C9 RID: 6089
	LeftLowerArm = 64,
	// Token: 0x040017CA RID: 6090
	RightLowerArm = 128,
	// Token: 0x040017CB RID: 6091
	LeftLowerLeg = 256,
	// Token: 0x040017CC RID: 6092
	RightLowerLeg = 512,
	// Token: 0x040017CD RID: 6093
	Special = 1024,
	// Token: 0x040017CE RID: 6094
	UpperArms = 12,
	// Token: 0x040017CF RID: 6095
	LowerArms = 192,
	// Token: 0x040017D0 RID: 6096
	Arms = 204,
	// Token: 0x040017D1 RID: 6097
	UpperLegs = 48,
	// Token: 0x040017D2 RID: 6098
	LowerLegs = 768,
	// Token: 0x040017D3 RID: 6099
	Legs = 816,
	// Token: 0x040017D4 RID: 6100
	BitsUsed = 11
}
