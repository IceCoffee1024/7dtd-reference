using System;

namespace Twitch
{
	// Token: 0x02001898 RID: 6296
	public class BaseTwitchEventEntry
	{
		// Token: 0x0600C1E7 RID: 49639 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual bool IsValid(int amount = -1, string name = "", TwitchSubEventEntry.SubTierTypes subTier = TwitchSubEventEntry.SubTierTypes.Any)
		{
			return false;
		}

		// Token: 0x0600C1E8 RID: 49640 RVA: 0x00473E76 File Offset: 0x00472076
		public virtual string Description(TwitchEventActionEntry entry)
		{
			return string.Format("{0}({1})", this.EventTitle, entry.Count);
		}

		// Token: 0x0600C1E9 RID: 49641 RVA: 0x00473E94 File Offset: 0x00472094
		public virtual void HandleInstant(string username, TwitchManager tm)
		{
			if (this.PimpPotAdd > 0)
			{
				tm.AddToPot(this.PimpPotAdd);
			}
			if (this.BitPotAdd > 0)
			{
				tm.AddToBitPot(this.BitPotAdd);
			}
			if (this.CooldownAdd > 0)
			{
				tm.AddCooldownAmount(this.CooldownAdd);
			}
			if (this.PPAmount > 0 || this.SPAmount > 0)
			{
				if (username == "")
				{
					tm.ViewerData.AddPointsAll(this.PPAmount, this.SPAmount, true);
					return;
				}
				ViewerEntry viewerEntry = tm.ViewerData.GetViewerEntry(username);
				viewerEntry.SpecialPoints += (float)this.SPAmount;
				viewerEntry.StandardPoints += (float)this.PPAmount;
			}
		}

		// Token: 0x0600C1EA RID: 49642 RVA: 0x00473F4C File Offset: 0x0047214C
		public virtual bool HandleEvent(string username, TwitchManager tm)
		{
			if (this.EventName == "")
			{
				return true;
			}
			if (!this.SafeAllowed && tm.IsSafe)
			{
				return false;
			}
			if (TwitchManager.BossHordeActive)
			{
				return false;
			}
			TwitchManager.CooldownTypes cooldownType = tm.CooldownType;
			if (cooldownType != TwitchManager.CooldownTypes.None)
			{
				if (cooldownType == TwitchManager.CooldownTypes.Startup)
				{
					if (!this.StartingCooldownAllowed)
					{
						return false;
					}
				}
				else if (!this.CooldownAllowed)
				{
					return false;
				}
			}
			if (!this.VoteEventAllowed && tm.VotingManager.VotingIsActive)
			{
				return false;
			}
			if (GameEventManager.Current.HandleAction(this.EventName, tm.LocalPlayer, tm.LocalPlayer, false, username, "event", tm.AllowCrateSharing, false, "", null))
			{
				GameEventManager.Current.HandleGameEventApproved(this.EventName, tm.LocalPlayer.entityId, username, "event");
				return true;
			}
			return false;
		}

		// Token: 0x0400918A RID: 37258
		public string EventName = "";

		// Token: 0x0400918B RID: 37259
		public string EventTitle = "";

		// Token: 0x0400918C RID: 37260
		public bool SafeAllowed = true;

		// Token: 0x0400918D RID: 37261
		public bool StartingCooldownAllowed;

		// Token: 0x0400918E RID: 37262
		public bool CooldownAllowed = true;

		// Token: 0x0400918F RID: 37263
		public bool VoteEventAllowed = true;

		// Token: 0x04009190 RID: 37264
		public bool RewardsBitPot;

		// Token: 0x04009191 RID: 37265
		public int PPAmount;

		// Token: 0x04009192 RID: 37266
		public int SPAmount;

		// Token: 0x04009193 RID: 37267
		public int PimpPotAdd;

		// Token: 0x04009194 RID: 37268
		public int BitPotAdd;

		// Token: 0x04009195 RID: 37269
		public int CooldownAdd;

		// Token: 0x04009196 RID: 37270
		public BaseTwitchEventEntry.EventTypes EventType;

		// Token: 0x02001899 RID: 6297
		public enum EventTypes
		{
			// Token: 0x04009198 RID: 37272
			Bits,
			// Token: 0x04009199 RID: 37273
			Subs,
			// Token: 0x0400919A RID: 37274
			GiftSubs,
			// Token: 0x0400919B RID: 37275
			Raid,
			// Token: 0x0400919C RID: 37276
			Charity,
			// Token: 0x0400919D RID: 37277
			ChannelPoints,
			// Token: 0x0400919E RID: 37278
			HypeTrain,
			// Token: 0x0400919F RID: 37279
			CreatorGoal
		}
	}
}
