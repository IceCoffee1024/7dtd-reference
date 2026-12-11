using System;

// Token: 0x02000474 RID: 1140
public static class DynamicRagdollFlagsExtension
{
	// Token: 0x06002230 RID: 8752 RVA: 0x000CEA53 File Offset: 0x000CCC53
	public static bool HasFlag(this DynamicRagdollFlags flag, DynamicRagdollFlags checkFlag)
	{
		return (flag & checkFlag) == checkFlag;
	}
}
