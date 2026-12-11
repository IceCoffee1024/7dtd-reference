using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x020018D7 RID: 6359
	public class TwitchVoteType
	{
		// Token: 0x0600C3D1 RID: 50129 RVA: 0x00482236 File Offset: 0x00480436
		public bool IsInPreset(string preset)
		{
			return this.PresetNames == null || this.PresetNames.Contains(preset);
		}

		// Token: 0x0600C3D2 RID: 50130 RVA: 0x0048224E File Offset: 0x0048044E
		public bool CanUse()
		{
			return this.Enabled && (this.MaxTimesPerDay == -1 || this.MaxTimesPerDay > this.CurrentDayCount);
		}

		// Token: 0x0600C3D3 RID: 50131 RVA: 0x00482274 File Offset: 0x00480474
		public virtual void ParseProperties(DynamicProperties properties)
		{
			properties.ParseString(TwitchVoteType.PropTitle, ref this.Title);
			if (properties.Values.ContainsKey(TwitchVoteType.PropTitleKey))
			{
				this.Title = Localization.Get(properties.Values[TwitchVoteType.PropTitleKey], false, null);
			}
			properties.ParseString(TwitchVoteType.PropIcon, ref this.Icon);
			properties.ParseBool(TwitchVoteType.PropSpawnBlocked, ref this.SpawnBlocked);
			properties.ParseInt(TwitchVoteType.PropMaxTimesPerDay, ref this.MaxTimesPerDay);
			properties.ParseInt(TwitchVoteType.PropAllowedStartHour, ref this.AllowedStartHour);
			properties.ParseInt(TwitchVoteType.PropAllowedEndHour, ref this.AllowedEndHour);
			properties.ParseBool(TwitchVoteType.PropBloodMoonDay, ref this.BloodMoonDay);
			properties.ParseBool(TwitchVoteType.PropBloodMoonAllowed, ref this.BloodMoonAllowed);
			properties.ParseString(TwitchVoteType.PropGuaranteedGroups, ref this.GuaranteedGroup);
			properties.ParseBool(TwitchVoteType.PropCooldownOnEnd, ref this.CooldownOnEnd);
			properties.ParseBool(TwitchVoteType.PropUseMystery, ref this.UseMystery);
			properties.ParseBool(TwitchVoteType.PropActionLockout, ref this.ActionLockout);
			properties.ParseString(TwitchVoteType.PropGroup, ref this.Group);
			properties.ParseBool(TwitchVoteType.PropEnabled, ref this.Enabled);
			properties.ParseBool(TwitchVoteType.PropAllowedWithActions, ref this.AllowedWithActions);
			properties.ParseInt(TwitchVoteType.PropVoteChoiceCount, ref this.VoteChoiceCount);
			properties.ParseBool(TwitchVoteType.PropIsBoss, ref this.IsBoss);
			properties.ParseBool(TwitchVoteType.PropManualStart, ref this.ManualStart);
			if (properties.Values.ContainsKey(TwitchVoteType.PropPresets))
			{
				this.PresetNames = new List<string>();
				this.PresetNames.AddRange(properties.Values[TwitchVoteType.PropPresets].Split(',', StringSplitOptions.None));
			}
		}

		// Token: 0x040093E4 RID: 37860
		public static string PropTitle = "title";

		// Token: 0x040093E5 RID: 37861
		public static string PropTitleKey = "title_key";

		// Token: 0x040093E6 RID: 37862
		public static string PropSpawnBlocked = "spawn_blocked";

		// Token: 0x040093E7 RID: 37863
		public static string PropExcludeTimeIndex = "exclude_time_index";

		// Token: 0x040093E8 RID: 37864
		public static string PropMaxTimesPerDay = "max_times_per_day";

		// Token: 0x040093E9 RID: 37865
		public static string PropAllowedStartHour = "allowed_start_hour";

		// Token: 0x040093EA RID: 37866
		public static string PropAllowedEndHour = "allowed_end_hour";

		// Token: 0x040093EB RID: 37867
		public static string PropBloodMoonDay = "blood_moon_day";

		// Token: 0x040093EC RID: 37868
		public static string PropBloodMoonAllowed = "blood_moon_allowed";

		// Token: 0x040093ED RID: 37869
		public static string PropGuaranteedGroups = "guaranteed_group";

		// Token: 0x040093EE RID: 37870
		public static string PropCooldownOnEnd = "cooldown_on_end";

		// Token: 0x040093EF RID: 37871
		public static string PropUseMystery = "use_mystery";

		// Token: 0x040093F0 RID: 37872
		public static string PropActionLockout = "action_lockout";

		// Token: 0x040093F1 RID: 37873
		public static string PropGroup = "group";

		// Token: 0x040093F2 RID: 37874
		public static string PropEnabled = "enabled";

		// Token: 0x040093F3 RID: 37875
		public static string PropVoteChoiceCount = "vote_choice_count";

		// Token: 0x040093F4 RID: 37876
		public static string PropAllowedWithActions = "allowed_with_actions";

		// Token: 0x040093F5 RID: 37877
		public static string PropIsBoss = "is_boss";

		// Token: 0x040093F6 RID: 37878
		public static string PropManualStart = "manual_start";

		// Token: 0x040093F7 RID: 37879
		public static string PropIcon = "icon";

		// Token: 0x040093F8 RID: 37880
		public static string PropPresets = "presets";

		// Token: 0x040093F9 RID: 37881
		public string Name;

		// Token: 0x040093FA RID: 37882
		public string Title;

		// Token: 0x040093FB RID: 37883
		public string Icon;

		// Token: 0x040093FC RID: 37884
		public string Group;

		// Token: 0x040093FD RID: 37885
		public bool SpawnBlocked = true;

		// Token: 0x040093FE RID: 37886
		public bool BloodMoonDay = true;

		// Token: 0x040093FF RID: 37887
		public bool BloodMoonAllowed = true;

		// Token: 0x04009400 RID: 37888
		public bool CooldownOnEnd;

		// Token: 0x04009401 RID: 37889
		public bool UseMystery;

		// Token: 0x04009402 RID: 37890
		public bool ActionLockout;

		// Token: 0x04009403 RID: 37891
		public bool AllowedWithActions = true;

		// Token: 0x04009404 RID: 37892
		public int MaxTimesPerDay = -1;

		// Token: 0x04009405 RID: 37893
		public int AllowedStartHour;

		// Token: 0x04009406 RID: 37894
		public int AllowedEndHour = 24;

		// Token: 0x04009407 RID: 37895
		public int VoteChoiceCount = 3;

		// Token: 0x04009408 RID: 37896
		public int CurrentDayCount;

		// Token: 0x04009409 RID: 37897
		public string GuaranteedGroup = "";

		// Token: 0x0400940A RID: 37898
		public bool Enabled = true;

		// Token: 0x0400940B RID: 37899
		public bool ManualStart;

		// Token: 0x0400940C RID: 37900
		public bool IsBoss;

		// Token: 0x0400940D RID: 37901
		public List<string> PresetNames;
	}
}
