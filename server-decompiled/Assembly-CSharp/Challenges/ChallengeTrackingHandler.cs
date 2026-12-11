using System;
using System.Collections.Generic;
using UnityEngine;

namespace Challenges
{
	// Token: 0x0200198F RID: 6543
	public class ChallengeTrackingHandler
	{
		// Token: 0x0600C980 RID: 51584 RVA: 0x0049B650 File Offset: 0x00499850
		public bool Update(float deltaTime)
		{
			if (this.LocalPlayer == null)
			{
				return true;
			}
			if (this.Owner == null || !this.Owner.IsActive)
			{
				return false;
			}
			if (this.LocalPlayer.IsInTrader != this.lastInTrader)
			{
				this.lastInTrader = this.LocalPlayer.IsInTrader;
				this.NeedsRefresh = true;
			}
			if (Vector3.Distance(this.LastCheckedPosition, this.LocalPlayer.position) > this.RefreshDistance || this.NeedsRefresh)
			{
				this.LastCheckedPosition = this.LocalPlayer.position;
				this.HandleTracking();
				this.NeedsRefresh = false;
			}
			return true;
		}

		// Token: 0x0600C981 RID: 51585 RVA: 0x0049B6F4 File Offset: 0x004998F4
		public void AddTrackingEntry(TrackingEntry track)
		{
			if (!this.trackingEntries.Contains(track))
			{
				this.trackingEntries.Add(track);
			}
			QuestEventManager.Current.AddTrackerToBeUpdated(this);
			this.NeedsRefresh = true;
		}

		// Token: 0x0600C982 RID: 51586 RVA: 0x0049B722 File Offset: 0x00499922
		public void RemoveTrackingEntry(TrackingEntry track)
		{
			if (this.trackingEntries.Contains(track))
			{
				this.trackingEntries.Remove(track);
				this.NeedsRefresh = true;
			}
			if (this.trackingEntries.Count == 0)
			{
				QuestEventManager.Current.RemoveTrackerToBeUpdated(this);
			}
		}

		// Token: 0x0600C983 RID: 51587 RVA: 0x0049B760 File Offset: 0x00499960
		[PublicizedFrom(EAccessModifier.Protected)]
		public void HandleTracking()
		{
			NavObjectManager instance = NavObjectManager.Instance;
			List<Chunk> chunkArrayCopySync = GameManager.Instance.World.ChunkCache.GetChunkArrayCopySync();
			for (int i = 0; i < this.trackingEntries.Count; i++)
			{
				this.trackingEntries[i].StartUpdate();
			}
			if (!this.LocalPlayer.IsInTrader)
			{
				foreach (Chunk chunk in chunkArrayCopySync)
				{
					for (int j = 0; j < this.trackingEntries.Count; j++)
					{
						this.trackingEntries[j].HandleTrack(chunk);
					}
				}
			}
			for (int k = 0; k < this.trackingEntries.Count; k++)
			{
				this.trackingEntries[k].EndUpdate();
			}
		}

		// Token: 0x040097C5 RID: 38853
		public Challenge Owner;

		// Token: 0x040097C6 RID: 38854
		public EntityPlayerLocal LocalPlayer;

		// Token: 0x040097C7 RID: 38855
		public List<TrackingEntry> trackingEntries = new List<TrackingEntry>();

		// Token: 0x040097C8 RID: 38856
		[PublicizedFrom(EAccessModifier.Protected)]
		public Vector3 LastCheckedPosition = new Vector3(0f, 9999f, 0f);

		// Token: 0x040097C9 RID: 38857
		public float RefreshDistance = 5f;

		// Token: 0x040097CA RID: 38858
		public bool NeedsRefresh;

		// Token: 0x040097CB RID: 38859
		[PublicizedFrom(EAccessModifier.Private)]
		public bool lastInTrader;
	}
}
