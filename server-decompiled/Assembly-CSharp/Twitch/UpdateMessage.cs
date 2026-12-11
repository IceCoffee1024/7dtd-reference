using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x0200185A RID: 6234
	public class UpdateMessage
	{
		// Token: 0x0600C0A1 RID: 49313 RVA: 0x0046E460 File Offset: 0x0046C660
		[PublicizedFrom(EAccessModifier.Private)]
		public static string DifficultyValueLocalized()
		{
			int num = GameStats.GetInt(EnumGameStats.GameDifficulty) + 1;
			return Localization.Get(string.Format("goDifficulty{0}", num) + ((num == 2) ? "_nodefault" : ""), false, null);
		}

		// Token: 0x0600C0A2 RID: 49314 RVA: 0x0046E4A4 File Offset: 0x0046C6A4
		[PublicizedFrom(EAccessModifier.Private)]
		public static bool IsGameModded()
		{
			GameServerInfo gameServerInfo = (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer ? SingletonMonoBehaviour<ConnectionManager>.Instance.LocalServerInfo : SingletonMonoBehaviour<ConnectionManager>.Instance.LastGameServerInfo);
			return gameServerInfo != null && gameServerInfo.GetValue(GameInfoBool.ModdedConfig);
		}

		// Token: 0x0600C0A3 RID: 49315 RVA: 0x0046E4E4 File Offset: 0x0046C6E4
		[PublicizedFrom(EAccessModifier.Private)]
		public static string ModdedValueLocalized()
		{
			GameServerInfo gameServerInfo = (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer ? SingletonMonoBehaviour<ConnectionManager>.Instance.LocalServerInfo : SingletonMonoBehaviour<ConnectionManager>.Instance.LastGameServerInfo);
			if (gameServerInfo == null)
			{
				return "--";
			}
			if (!gameServerInfo.GetValue(GameInfoBool.ModdedConfig))
			{
				return Localization.Get("xuiComboYesNoOff", false, null);
			}
			return Localization.Get("xuiComboYesNoOn", false, null);
		}

		// Token: 0x0600C0A4 RID: 49316 RVA: 0x0046E540 File Offset: 0x0046C740
		[PublicizedFrom(EAccessModifier.Private)]
		public static string GetLocalizedPPRateValue()
		{
			if (TwitchManager.Current.ViewerData.PointRate == 1f)
			{
				return Localization.Get("xuiTwitchPointGenerationStandard", false, null);
			}
			if (TwitchManager.Current.ViewerData.PointRate == 2f)
			{
				return Localization.Get("xuiTwitchPointGenerationDouble", false, null);
			}
			if (TwitchManager.Current.ViewerData.PointRate == 3f)
			{
				return Localization.Get("xuiTwitchPointGenerationTriple", false, null);
			}
			if (TwitchManager.Current.ViewerData.PointRate == 0f)
			{
				return Localization.Get("goDisabled", false, null);
			}
			return Localization.Get("xuiTwitchPointGenerationStandard", false, null);
		}

		// Token: 0x0600C0A5 RID: 49317 RVA: 0x0046E5E8 File Offset: 0x0046C7E8
		public UpdateMessage()
		{
			TwitchLeaderboardStats.StatEntry topKillerViewer = TwitchManager.LeaderboardStats.TopKillerViewer;
			this.TopKillerValue = ((topKillerViewer != null) ? topKillerViewer.Name : null) ?? "--";
			TwitchLeaderboardStats.StatEntry topGoodViewer = TwitchManager.LeaderboardStats.TopGoodViewer;
			this.TopGoodValue = ((topGoodViewer != null) ? topGoodViewer.Name : null) ?? "--";
			TwitchLeaderboardStats.StatEntry topBadViewer = TwitchManager.LeaderboardStats.TopBadViewer;
			this.TopBadValue = ((topBadViewer != null) ? topBadViewer.Name : null) ?? "--";
			TwitchLeaderboardStats.StatEntry currentGoodViewer = TwitchManager.LeaderboardStats.CurrentGoodViewer;
			this.BestHelperValue = ((currentGoodViewer != null) ? currentGoodViewer.Name : null) ?? "--";
			this.TotalGoodActionsValue = TwitchManager.LeaderboardStats.TotalGood.ToString();
			this.TotalBadActionsValue = TwitchManager.LeaderboardStats.TotalBad.ToString();
			this.LargestPimpPotValue = TwitchManager.LeaderboardStats.LargestPimpPot.ToString();
			this.DifficultyValue = UpdateMessage.DifficultyValueLocalized();
			this.DayCycleValue = string.Format(Localization.Get("goMinutes", false, null), GamePrefs.GetInt(EnumGamePrefs.DayNightLength));
			this.PPRateValue = UpdateMessage.GetLocalizedPPRateValue();
			this.ModdedValue = UpdateMessage.ModdedValueLocalized();
			base..ctor();
		}

		// Token: 0x0400903F RID: 36927
		public string updateSignature;

		// Token: 0x04009040 RID: 36928
		public string status;

		// Token: 0x04009041 RID: 36929
		public int[] actionCooldowns;

		// Token: 0x04009042 RID: 36930
		public Dictionary<string, int> bitBalances;

		// Token: 0x04009043 RID: 36931
		public Dictionary<string, bool> hasChatted;

		// Token: 0x04009044 RID: 36932
		public string ActionPresetKey = TwitchManager.Current.CurrentActionPreset.Name;

		// Token: 0x04009045 RID: 36933
		public string VotePresetKey = TwitchManager.Current.CurrentVotePreset.Name;

		// Token: 0x04009046 RID: 36934
		public string EventPresetKey = TwitchManager.Current.CurrentEventPreset.Name;

		// Token: 0x04009047 RID: 36935
		public int Difficulty = GameStats.GetInt(EnumGameStats.GameDifficulty) + 1;

		// Token: 0x04009048 RID: 36936
		public int DayMinutes = GamePrefs.GetInt(EnumGamePrefs.DayNightLength);

		// Token: 0x04009049 RID: 36937
		public int PPRate = (int)TwitchManager.Current.ViewerData.PointRate;

		// Token: 0x0400904A RID: 36938
		public bool IsModded = UpdateMessage.IsGameModded();

		// Token: 0x0400904B RID: 36939
		public int GoodRewardTime = TwitchManager.LeaderboardStats.GoodRewardTime;

		// Token: 0x0400904C RID: 36940
		public string ActionPresetValue = TwitchManager.Current.CurrentActionPreset.Title;

		// Token: 0x0400904D RID: 36941
		public string VotePresetValue = TwitchManager.Current.CurrentVotePreset.Title;

		// Token: 0x0400904E RID: 36942
		public string EventPresetValue = TwitchManager.Current.CurrentEventPreset.Title;

		// Token: 0x0400904F RID: 36943
		public string TopKillerValue;

		// Token: 0x04009050 RID: 36944
		public string TopGoodValue;

		// Token: 0x04009051 RID: 36945
		public string TopBadValue;

		// Token: 0x04009052 RID: 36946
		public string BestHelperValue;

		// Token: 0x04009053 RID: 36947
		public string TotalGoodActionsValue;

		// Token: 0x04009054 RID: 36948
		public string TotalBadActionsValue;

		// Token: 0x04009055 RID: 36949
		public string LargestPimpPotValue;

		// Token: 0x04009056 RID: 36950
		public string DifficultyValue;

		// Token: 0x04009057 RID: 36951
		public string DayCycleValue;

		// Token: 0x04009058 RID: 36952
		public string PPRateValue;

		// Token: 0x04009059 RID: 36953
		public string ModdedValue;
	}
}
