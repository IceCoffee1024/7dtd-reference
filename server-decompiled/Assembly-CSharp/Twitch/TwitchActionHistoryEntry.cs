using System;

namespace Twitch
{
	// Token: 0x0200185D RID: 6237
	public class TwitchActionHistoryEntry
	{
		// Token: 0x0600C0B7 RID: 49335 RVA: 0x0046EBDC File Offset: 0x0046CDDC
		public TwitchActionHistoryEntry(string username, string usercolor, TwitchAction action, TwitchVote vote, TwitchEventActionEntry eventEntry)
		{
			this.UserName = username;
			this.Action = action;
			this.Vote = vote;
			this.EventEntry = eventEntry;
			this.UserColor = usercolor;
			ValueTuple<int, int, int> valueTuple = GameUtils.WorldTimeToElements(GameManager.Instance.World.worldTime);
			int item = valueTuple.Item1;
			int item2 = valueTuple.Item2;
			int item3 = valueTuple.Item3;
			this.ActionTime = string.Format("{0} {1}, {2:00}:{3:00}", new object[]
			{
				Localization.Get("xuiDay", false, null),
				item,
				item2,
				item3
			});
		}

		// Token: 0x1700180D RID: 6157
		// (get) Token: 0x0600C0B8 RID: 49336 RVA: 0x0046EC7C File Offset: 0x0046CE7C
		public string Command
		{
			get
			{
				if (this.Action != null)
				{
					return string.Format("{0}({1})", this.Action.Command, this.PointsSpent);
				}
				if (this.Vote != null)
				{
					return this.Vote.VoteDescription;
				}
				if (this.EventEntry != null)
				{
					return this.EventEntry.Event.Description(this.EventEntry);
				}
				return "";
			}
		}

		// Token: 0x1700180E RID: 6158
		// (get) Token: 0x0600C0B9 RID: 49337 RVA: 0x0046ECEC File Offset: 0x0046CEEC
		public string Title
		{
			get
			{
				if (this.Action != null)
				{
					return this.Action.Title;
				}
				if (this.Vote != null)
				{
					return this.Vote.VoteDescription;
				}
				if (this.EventEntry != null)
				{
					return this.EventEntry.Event.EventTitle;
				}
				return "";
			}
		}

		// Token: 0x1700180F RID: 6159
		// (get) Token: 0x0600C0BA RID: 49338 RVA: 0x0046ED40 File Offset: 0x0046CF40
		public string Description
		{
			get
			{
				if (this.Action != null)
				{
					return this.Action.Description;
				}
				if (this.Vote != null)
				{
					return this.Vote.Description;
				}
				if (this.EventEntry != null)
				{
					return this.EventEntry.Event.EventTitle;
				}
				return "";
			}
		}

		// Token: 0x17001810 RID: 6160
		// (get) Token: 0x0600C0BB RID: 49339 RVA: 0x0046ED93 File Offset: 0x0046CF93
		public string HistoryType
		{
			get
			{
				if (this.Action != null)
				{
					return "action";
				}
				if (this.Vote != null)
				{
					return "vote";
				}
				if (this.EventEntry != null)
				{
					return "event";
				}
				return "";
			}
		}

		// Token: 0x17001811 RID: 6161
		// (get) Token: 0x0600C0BC RID: 49340 RVA: 0x0046EDC4 File Offset: 0x0046CFC4
		public bool IsRefunded
		{
			get
			{
				return this.EntryState == TwitchActionHistoryEntry.EntryStates.Refunded;
			}
		}

		// Token: 0x0600C0BD RID: 49341 RVA: 0x0046EDCF File Offset: 0x0046CFCF
		[PublicizedFrom(EAccessModifier.Internal)]
		public bool IsValid()
		{
			return this.UserName != null && ((this.Action != null && this.Action.Command != null) || this.Vote != null || this.EventEntry != null);
		}

		// Token: 0x0600C0BE RID: 49342 RVA: 0x0046EE04 File Offset: 0x0046D004
		[PublicizedFrom(EAccessModifier.Internal)]
		public void Refund()
		{
			if (this.EntryState != TwitchActionHistoryEntry.EntryStates.Refunded)
			{
				TwitchManager twitchManager = TwitchManager.Current;
				twitchManager.ViewerData.ReimburseAction(this.UserName, this.PointsSpent, this.Action);
				twitchManager.LocalPlayer.PlayOneShot("ui_vending_purchase", false, false, false, null, 1f);
				this.EntryState = TwitchActionHistoryEntry.EntryStates.Refunded;
			}
		}

		// Token: 0x0600C0BF RID: 49343 RVA: 0x0046EE5C File Offset: 0x0046D05C
		public void Retry()
		{
			if (!this.HasRetried)
			{
				if (this.Action != null)
				{
					TwitchManager.Current.HandleExtensionMessage(this.UserID, string.Format("{0} {1}", this.Action.Command, this.Target), true, 0, 0);
				}
				else if (this.EventEntry != null)
				{
					this.EventEntry.IsSent = false;
					this.EventEntry.IsRetry = true;
					TwitchManager.Current.EventQueue.Add(this.EventEntry);
				}
				this.HasRetried = true;
			}
		}

		// Token: 0x0600C0C0 RID: 49344 RVA: 0x0046EEE8 File Offset: 0x0046D0E8
		public bool CanRetry()
		{
			if (this.HasRetried)
			{
				return false;
			}
			TwitchManager.CooldownTypes cooldownType = TwitchManager.Current.CooldownType;
			if (this.Action != null)
			{
				if (TwitchManager.Current.VotingManager.VotingIsActive)
				{
					return false;
				}
				if (!this.Action.IgnoreCooldown)
				{
					return cooldownType != TwitchManager.CooldownTypes.BloodMoonDisabled && cooldownType != TwitchManager.CooldownTypes.Time && cooldownType != TwitchManager.CooldownTypes.QuestDisabled && ((cooldownType != TwitchManager.CooldownTypes.MaxReachedWaiting && cooldownType != TwitchManager.CooldownTypes.SafeCooldown) || !this.Action.WaitingBlocked) && !this.HasRetried;
				}
				return !this.HasRetried;
			}
			else
			{
				if (this.EventEntry != null)
				{
					if (!this.EventEntry.Event.CooldownAllowed)
					{
						if (cooldownType == TwitchManager.CooldownTypes.BloodMoonDisabled || cooldownType == TwitchManager.CooldownTypes.Time || cooldownType == TwitchManager.CooldownTypes.QuestDisabled)
						{
							return false;
						}
						if (cooldownType == TwitchManager.CooldownTypes.MaxReachedWaiting)
						{
							return false;
						}
					}
					return (this.EventEntry.Event.StartingCooldownAllowed || cooldownType != TwitchManager.CooldownTypes.Startup) && (this.EventEntry.Event.VoteEventAllowed || !TwitchManager.Current.VotingManager.VotingIsActive) && !this.HasRetried;
				}
				return false;
			}
		}

		// Token: 0x0600C0C1 RID: 49345 RVA: 0x0046EFE2 File Offset: 0x0046D1E2
		public bool CanRefund()
		{
			return this.PointsSpent > 0 && this.EntryState != TwitchActionHistoryEntry.EntryStates.Refunded && this.EntryState != TwitchActionHistoryEntry.EntryStates.Reimbursed && this.Action != null;
		}

		// Token: 0x04009066 RID: 36966
		public string UserName;

		// Token: 0x04009067 RID: 36967
		public string UserColor;

		// Token: 0x04009068 RID: 36968
		public string Target;

		// Token: 0x04009069 RID: 36969
		public int UserID;

		// Token: 0x0400906A RID: 36970
		public TwitchAction Action;

		// Token: 0x0400906B RID: 36971
		public TwitchVote Vote;

		// Token: 0x0400906C RID: 36972
		public TwitchActionEntry ActionEntry;

		// Token: 0x0400906D RID: 36973
		public TwitchEventActionEntry EventEntry;

		// Token: 0x0400906E RID: 36974
		public int PointsSpent;

		// Token: 0x0400906F RID: 36975
		public bool HasRetried;

		// Token: 0x04009070 RID: 36976
		public string ActionTime;

		// Token: 0x04009071 RID: 36977
		public TwitchActionHistoryEntry.EntryStates EntryState;

		// Token: 0x0200185E RID: 6238
		public enum EntryStates
		{
			// Token: 0x04009073 RID: 36979
			Waiting,
			// Token: 0x04009074 RID: 36980
			Completed,
			// Token: 0x04009075 RID: 36981
			Reimbursed,
			// Token: 0x04009076 RID: 36982
			Despawned,
			// Token: 0x04009077 RID: 36983
			Refunded
		}
	}
}
