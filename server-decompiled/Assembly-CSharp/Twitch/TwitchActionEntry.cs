using System;

namespace Twitch
{
	// Token: 0x0200186A RID: 6250
	public class TwitchActionEntry
	{
		// Token: 0x17001817 RID: 6167
		// (get) Token: 0x0600C0F3 RID: 49395 RVA: 0x00470781 File Offset: 0x0046E981
		public int ActionCost
		{
			get
			{
				return this.Action.CurrentCost;
			}
		}

		// Token: 0x0600C0F4 RID: 49396 RVA: 0x00470790 File Offset: 0x0046E990
		public TwitchActionHistoryEntry SetupHistoryEntry(ViewerEntry viewerEntry)
		{
			string text = ((this.Target != null) ? this.Target.EntityName : "");
			this.HistoryEntry = new TwitchActionHistoryEntry(this.UserName, viewerEntry.UserColor, this.Action, null, null)
			{
				UserID = viewerEntry.UserID,
				PointsSpent = this.Action.CurrentCost,
				Target = text
			};
			this.HistoryEntry.ActionEntry = this;
			return this.HistoryEntry;
		}

		// Token: 0x04009112 RID: 37138
		public string UserName;

		// Token: 0x04009113 RID: 37139
		public EntityPlayer Target;

		// Token: 0x04009114 RID: 37140
		public bool ReadyForRemove;

		// Token: 0x04009115 RID: 37141
		public TwitchVoteEntry VoteEntry;

		// Token: 0x04009116 RID: 37142
		public TwitchAction Action;

		// Token: 0x04009117 RID: 37143
		public bool IsSent;

		// Token: 0x04009118 RID: 37144
		public bool ChannelNotify = true;

		// Token: 0x04009119 RID: 37145
		public bool IsBitAction;

		// Token: 0x0400911A RID: 37146
		public bool IsReRun;

		// Token: 0x0400911B RID: 37147
		public bool IsRespawn;

		// Token: 0x0400911C RID: 37148
		public int SpecialPointsUsed;

		// Token: 0x0400911D RID: 37149
		public int StandardPointsUsed;

		// Token: 0x0400911E RID: 37150
		public int BitsUsed;

		// Token: 0x0400911F RID: 37151
		public int CreditsUsed;

		// Token: 0x04009120 RID: 37152
		public TwitchActionHistoryEntry HistoryEntry;
	}
}
