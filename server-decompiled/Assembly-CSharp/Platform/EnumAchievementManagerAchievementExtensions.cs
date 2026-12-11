using System;

namespace Platform
{
	// Token: 0x02001BA1 RID: 7073
	public static class EnumAchievementManagerAchievementExtensions
	{
		// Token: 0x0600D3C3 RID: 54211 RVA: 0x004CE77E File Offset: 0x004CC97E
		public static bool IsSupported(this EnumAchievementManagerAchievement _achievement)
		{
			return AchievementData.GetStat(_achievement).IsSupported();
		}
	}
}
