using System;

namespace Platform
{
	// Token: 0x02001BC7 RID: 7111
	public interface IAchievementManager
	{
		// Token: 0x0600D49E RID: 54430
		void Init(IPlatform _owner);

		// Token: 0x0600D49F RID: 54431
		void ShowAchievementsUi();

		// Token: 0x0600D4A0 RID: 54432
		bool IsAchievementStatSupported(EnumAchievementDataStat _stat);

		// Token: 0x0600D4A1 RID: 54433
		void SetAchievementStat(EnumAchievementDataStat _stat, int _value);

		// Token: 0x0600D4A2 RID: 54434
		void SetAchievementStat(EnumAchievementDataStat _stat, float _value);

		// Token: 0x0600D4A3 RID: 54435
		void ResetStats(bool _andAchievements);

		// Token: 0x0600D4A4 RID: 54436
		void UnlockAllAchievements();

		// Token: 0x0600D4A5 RID: 54437
		void Destroy();
	}
}
