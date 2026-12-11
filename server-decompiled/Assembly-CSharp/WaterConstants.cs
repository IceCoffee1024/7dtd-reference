using System;

// Token: 0x02000CF5 RID: 3317
public static class WaterConstants
{
	// Token: 0x0600651D RID: 25885 RVA: 0x0027D100 File Offset: 0x0027B300
	public static int GetStableMassBelow(int mass, int massBelow)
	{
		return Utils.FastMin(mass + massBelow, 19500);
	}

	// Token: 0x04004EE0 RID: 20192
	public const int MIN_MASS = 195;

	// Token: 0x04004EE1 RID: 20193
	public const int MAX_MASS = 19500;

	// Token: 0x04004EE2 RID: 20194
	public const int OVERFULL_MAX = 58500;

	// Token: 0x04004EE3 RID: 20195
	public const int MIN_FLOW = 195;

	// Token: 0x04004EE4 RID: 20196
	public const float FLOW_SPEED = 0.5f;

	// Token: 0x04004EE5 RID: 20197
	public const int MIN_MASS_SIDE_SPREAD = 4875;
}
