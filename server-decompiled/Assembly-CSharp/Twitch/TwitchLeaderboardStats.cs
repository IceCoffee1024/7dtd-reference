using System;
using System.Collections.Generic;
using Challenges;
using UniLinq;

namespace Twitch
{
	// Token: 0x020018AF RID: 6319
	public class TwitchLeaderboardStats
	{
		// Token: 0x1400010B RID: 267
		// (add) Token: 0x0600C248 RID: 49736 RVA: 0x00475634 File Offset: 0x00473834
		// (remove) Token: 0x0600C249 RID: 49737 RVA: 0x0047566C File Offset: 0x0047386C
		public event OnLeaderboardStatsChanged StatsChanged;

		// Token: 0x1400010C RID: 268
		// (add) Token: 0x0600C24A RID: 49738 RVA: 0x004756A4 File Offset: 0x004738A4
		// (remove) Token: 0x0600C24B RID: 49739 RVA: 0x004756DC File Offset: 0x004738DC
		public event OnLeaderboardStatsChanged LeaderboardChanged;

		// Token: 0x1700187F RID: 6271
		// (get) Token: 0x0600C24C RID: 49740 RVA: 0x00475711 File Offset: 0x00473911
		// (set) Token: 0x0600C24D RID: 49741 RVA: 0x00475719 File Offset: 0x00473919
		public int GoodRewardTime
		{
			get
			{
				return this.goodRewardTime;
			}
			set
			{
				if (this.goodRewardTime != value)
				{
					this.goodRewardTime = value;
					this.nextGoodTime = (float)(this.goodRewardTime * 60);
				}
			}
		}

		// Token: 0x0600C24E RID: 49742 RVA: 0x0047573B File Offset: 0x0047393B
		public void SetupLocalization()
		{
			this.chatOutput_GoodReward = Localization.Get("TwitchChat_GoodReward", false, null);
			this.ingameOutput_GoodReward = Localization.Get("TwitchInGame_GoodReward", false, null);
		}

		// Token: 0x0600C24F RID: 49743 RVA: 0x00475761 File Offset: 0x00473961
		[PublicizedFrom(EAccessModifier.Private)]
		public void HandleStatsChanged()
		{
			if (this.StatsChanged != null)
			{
				this.StatsChanged();
			}
		}

		// Token: 0x0600C250 RID: 49744 RVA: 0x00475776 File Offset: 0x00473976
		[PublicizedFrom(EAccessModifier.Private)]
		public void HandleLeaderboardChanged()
		{
			if (this.LeaderboardChanged != null)
			{
				this.LeaderboardChanged();
			}
		}

		// Token: 0x0600C251 RID: 49745 RVA: 0x0047578C File Offset: 0x0047398C
		public void UpdateStats(float deltaTime)
		{
			if (this.CurrentGoodDirty)
			{
				this.lastTime -= deltaTime;
				if (this.lastTime <= 0f)
				{
					List<TwitchLeaderboardStats.StatEntry> list = (from entry in this.StatEntries.Values
						where entry.CurrentGoodActions > 0
						orderby entry.CurrentGoodActions descending
						select entry).ToList<TwitchLeaderboardStats.StatEntry>();
					if (list.Count > 0)
					{
						if (this.CurrentGoodViewer != list[0])
						{
							this.CurrentGoodViewer = list[0];
							this.HandleStatsChanged();
						}
					}
					else if (this.CurrentGoodViewer != null)
					{
						this.CurrentGoodViewer = null;
						this.HandleStatsChanged();
					}
					this.CurrentGoodDirty = false;
					this.lastTime = 1f;
				}
			}
			if (this.nextGoodTime == -1f)
			{
				this.nextGoodTime = (float)(this.GoodRewardTime * 60);
			}
			if (this.CurrentGoodViewer == null)
			{
				return;
			}
			this.nextGoodTime -= deltaTime;
			if (this.nextGoodTime <= 0f)
			{
				TwitchManager twitchManager = TwitchManager.Current;
				if (twitchManager.CurrentActionPreset.UseHelperReward && this.CurrentGoodViewer != null)
				{
					ViewerEntry viewerEntry = TwitchManager.Current.ViewerData.GetViewerEntry(this.CurrentGoodViewer.Name.ToLower());
					viewerEntry.StandardPoints += (float)this.GoodRewardAmount;
					twitchManager.ircClient.SendChannelMessage(string.Format(this.chatOutput_GoodReward, new object[]
					{
						this.CurrentGoodViewer.Name,
						viewerEntry.CombinedPoints,
						this.GoodRewardAmount,
						Localization.Get("TwitchPoints_PP", false, null)
					}), true);
					twitchManager.AddToInGameChatQueue(string.Format(this.ingameOutput_GoodReward, new object[]
					{
						viewerEntry.UserColor,
						this.CurrentGoodViewer.Name,
						this.GoodRewardAmount,
						Localization.Get("TwitchPoints_PP", false, null)
					}), null);
					twitchManager.LocalPlayer.PlayOneShot("twitch_top_helper", false, false, false, null, 1f);
					this.ClearAllCurrentGood();
					QuestEventManager.Current.TwitchEventReceived(TwitchObjectiveTypes.HelperReward, "");
				}
				this.nextGoodTime = (float)(this.GoodRewardTime * 60);
			}
		}

		// Token: 0x0600C252 RID: 49746 RVA: 0x004759E9 File Offset: 0x00473BE9
		public void CheckTopKiller(TwitchLeaderboardStats.StatEntry newData)
		{
			if (this.TopKillerViewer == null || this.TopKillerViewer.Kills < newData.Kills)
			{
				this.TopKillerViewer = newData;
				this.HandleStatsChanged();
				return;
			}
			if (this.TopKillerViewer == newData)
			{
				this.HandleStatsChanged();
			}
		}

		// Token: 0x0600C253 RID: 49747 RVA: 0x00475A24 File Offset: 0x00473C24
		public void CheckTopGood(TwitchLeaderboardStats.StatEntry newData)
		{
			if (this.TopGoodViewer == null || this.TopGoodViewer.GoodActions < newData.GoodActions)
			{
				this.TopGoodViewer = newData;
				this.HandleStatsChanged();
			}
			else if (this.TopGoodViewer == newData)
			{
				this.HandleStatsChanged();
			}
			this.HandleLeaderboardChanged();
			this.CurrentGoodDirty = true;
		}

		// Token: 0x0600C254 RID: 49748 RVA: 0x00475A78 File Offset: 0x00473C78
		public void CheckTopBad(TwitchLeaderboardStats.StatEntry newData)
		{
			if (this.TopBadViewer == null || this.TopBadViewer.BadActions < newData.BadActions)
			{
				this.TopBadViewer = newData;
				this.HandleStatsChanged();
			}
			else if (this.TopBadViewer == newData)
			{
				this.HandleStatsChanged();
			}
			this.HandleLeaderboardChanged();
			this.CurrentGoodDirty = true;
		}

		// Token: 0x0600C255 RID: 49749 RVA: 0x00475ACC File Offset: 0x00473CCC
		public void CheckMostBitsSpent(TwitchLeaderboardStats.StatEntry newData)
		{
			if (this.MostBitsSpentViewer == null || this.MostBitsSpentViewer.BitsUsed < newData.BitsUsed)
			{
				this.MostBitsSpentViewer = newData;
				this.HandleStatsChanged();
			}
			else if (this.MostBitsSpentViewer == newData)
			{
				this.HandleStatsChanged();
			}
			this.HandleLeaderboardChanged();
		}

		// Token: 0x0600C256 RID: 49750 RVA: 0x00475B18 File Offset: 0x00473D18
		public TwitchLeaderboardStats.StatEntry AddKill(string name, string userColor)
		{
			if (!this.StatEntries.ContainsKey(name))
			{
				this.StatEntries.Add(name, new TwitchLeaderboardStats.StatEntry());
			}
			TwitchLeaderboardStats.StatEntry statEntry = this.StatEntries[name];
			statEntry.Name = name;
			statEntry.UserColor = userColor;
			statEntry.Kills++;
			return statEntry;
		}

		// Token: 0x0600C257 RID: 49751 RVA: 0x00475B6C File Offset: 0x00473D6C
		public TwitchLeaderboardStats.StatEntry AddGoodActionUsed(string name, string userColor, bool isBits)
		{
			if (!this.StatEntries.ContainsKey(name))
			{
				this.StatEntries.Add(name, new TwitchLeaderboardStats.StatEntry());
			}
			int num = (isBits ? 2 : 1);
			TwitchLeaderboardStats.StatEntry statEntry = this.StatEntries[name];
			statEntry.Name = name;
			statEntry.UserColor = userColor;
			statEntry.GoodActions += num;
			statEntry.CurrentGoodActions += num;
			statEntry.CurrentActions++;
			return statEntry;
		}

		// Token: 0x0600C258 RID: 49752 RVA: 0x00475BE4 File Offset: 0x00473DE4
		public TwitchLeaderboardStats.StatEntry AddBadActionUsed(string name, string userColor, bool isBits)
		{
			if (!this.StatEntries.ContainsKey(name))
			{
				this.StatEntries.Add(name, new TwitchLeaderboardStats.StatEntry());
			}
			int num = (isBits ? 2 : 1);
			TwitchLeaderboardStats.StatEntry statEntry = this.StatEntries[name];
			statEntry.Name = name;
			statEntry.UserColor = userColor;
			statEntry.BadActions += num;
			statEntry.CurrentGoodActions -= num;
			statEntry.CurrentActions++;
			return statEntry;
		}

		// Token: 0x0600C259 RID: 49753 RVA: 0x00475C5C File Offset: 0x00473E5C
		public TwitchLeaderboardStats.StatEntry AddBitsUsed(string name, string userColor, int amount)
		{
			if (!this.StatEntries.ContainsKey(name))
			{
				this.StatEntries.Add(name, new TwitchLeaderboardStats.StatEntry());
			}
			TwitchLeaderboardStats.StatEntry statEntry = this.StatEntries[name];
			statEntry.Name = name;
			statEntry.UserColor = userColor;
			statEntry.BitsUsed += amount;
			return statEntry;
		}

		// Token: 0x0600C25A RID: 49754 RVA: 0x00475CB0 File Offset: 0x00473EB0
		public void ClearAllCurrentGood()
		{
			foreach (TwitchLeaderboardStats.StatEntry statEntry in this.StatEntries.Values)
			{
				statEntry.CurrentGoodActions = 0;
				statEntry.CurrentActions = 0;
			}
			this.CurrentGoodViewer = null;
			this.HandleStatsChanged();
			this.HandleLeaderboardChanged();
		}

		// Token: 0x0400920A RID: 37386
		public int LargestPimpPot;

		// Token: 0x0400920B RID: 37387
		public int LargestBitPot;

		// Token: 0x0400920C RID: 37388
		public int TotalGood;

		// Token: 0x0400920D RID: 37389
		public int TotalBad;

		// Token: 0x0400920E RID: 37390
		public int TotalActions;

		// Token: 0x0400920F RID: 37391
		public int TotalBits;

		// Token: 0x04009210 RID: 37392
		[PublicizedFrom(EAccessModifier.Private)]
		public string chatOutput_GoodReward;

		// Token: 0x04009211 RID: 37393
		[PublicizedFrom(EAccessModifier.Private)]
		public string ingameOutput_GoodReward;

		// Token: 0x04009214 RID: 37396
		public TwitchLeaderboardStats.StatEntry TopKillerViewer;

		// Token: 0x04009215 RID: 37397
		public TwitchLeaderboardStats.StatEntry TopGoodViewer;

		// Token: 0x04009216 RID: 37398
		public TwitchLeaderboardStats.StatEntry TopBadViewer;

		// Token: 0x04009217 RID: 37399
		public TwitchLeaderboardStats.StatEntry MostBitsSpentViewer;

		// Token: 0x04009218 RID: 37400
		public TwitchLeaderboardStats.StatEntry CurrentGoodViewer;

		// Token: 0x04009219 RID: 37401
		[PublicizedFrom(EAccessModifier.Private)]
		public bool CurrentGoodDirty;

		// Token: 0x0400921A RID: 37402
		[PublicizedFrom(EAccessModifier.Private)]
		public float lastTime = 1f;

		// Token: 0x0400921B RID: 37403
		public float nextGoodTime = -1f;

		// Token: 0x0400921C RID: 37404
		public int GoodRewardAmount = 1000;

		// Token: 0x0400921D RID: 37405
		[PublicizedFrom(EAccessModifier.Private)]
		public int goodRewardTime = 15;

		// Token: 0x0400921E RID: 37406
		public Dictionary<string, TwitchLeaderboardStats.StatEntry> StatEntries = new Dictionary<string, TwitchLeaderboardStats.StatEntry>();

		// Token: 0x020018B0 RID: 6320
		public class StatEntry
		{
			// Token: 0x0400921F RID: 37407
			public string Name;

			// Token: 0x04009220 RID: 37408
			public string UserColor;

			// Token: 0x04009221 RID: 37409
			public int Kills;

			// Token: 0x04009222 RID: 37410
			public int GoodActions;

			// Token: 0x04009223 RID: 37411
			public int BadActions;

			// Token: 0x04009224 RID: 37412
			public int BitsUsed;

			// Token: 0x04009225 RID: 37413
			public int CurrentGoodActions;

			// Token: 0x04009226 RID: 37414
			public int CurrentActions;
		}
	}
}
