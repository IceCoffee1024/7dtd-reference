using System;

namespace Platform
{
	// Token: 0x02001BA4 RID: 7076
	public static class EnumAchievementDataStatExtensions
	{
		// Token: 0x0600D3C4 RID: 54212 RVA: 0x004CE78B File Offset: 0x004CC98B
		public static bool IsSupported(this EnumAchievementDataStat _stat)
		{
			IAchievementManager achievementManager = PlatformManager.NativePlatform.AchievementManager;
			return achievementManager == null || achievementManager.IsAchievementStatSupported(_stat);
		}
	}
}
