using System;

namespace Twitch
{
	// Token: 0x020018BF RID: 6335
	public class TwitchRecentlyRemovedEntityEntry
	{
		// Token: 0x0600C351 RID: 50001 RVA: 0x0047F484 File Offset: 0x0047D684
		public TwitchRecentlyRemovedEntityEntry(TwitchSpawnedEntityEntry entry)
		{
			this.SpawnedEntity = entry.SpawnedEntity;
			this.SpawnedEntityID = entry.SpawnedEntityID;
			this.Action = entry.Action;
			this.Event = entry.Event;
			this.Vote = entry.Vote;
			this.TimeRemaining = 60f;
		}

		// Token: 0x0400931A RID: 37658
		public Entity SpawnedEntity;

		// Token: 0x0400931B RID: 37659
		public int SpawnedEntityID = -1;

		// Token: 0x0400931C RID: 37660
		public TwitchActionEntry Action;

		// Token: 0x0400931D RID: 37661
		public TwitchEventActionEntry Event;

		// Token: 0x0400931E RID: 37662
		public TwitchVoteEntry Vote;

		// Token: 0x0400931F RID: 37663
		public float TimeRemaining;
	}
}
