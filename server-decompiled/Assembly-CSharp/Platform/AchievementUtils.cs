using System;

namespace Platform
{
	// Token: 0x02001BC8 RID: 7112
	public static class AchievementUtils
	{
		// Token: 0x0600D4A6 RID: 54438 RVA: 0x004D20E0 File Offset: 0x004D02E0
		public static bool IsCreativeModeActive()
		{
			return GamePrefs.GetString(EnumGamePrefs.GameMode).Equals(GameModeCreative.TypeName) || GameStats.GetBool(EnumGameStats.IsCreativeMenuEnabled) || GamePrefs.GetBool(EnumGamePrefs.CreativeMenuEnabled) || GamePrefs.GetBool(EnumGamePrefs.DebugMenuEnabled);
		}
	}
}
