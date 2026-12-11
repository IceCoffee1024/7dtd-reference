using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x020018BE RID: 6334
	public class TwitchSpawnedBlocksEntry
	{
		// Token: 0x0600C34D RID: 49997 RVA: 0x0047F30C File Offset: 0x0047D50C
		public bool CheckPos(Vector3i pos)
		{
			for (int i = 0; i < this.blocks.Count; i++)
			{
				if (this.blocks[i] == pos)
				{
					return true;
				}
			}
			if (this.recentlyRemoved != null)
			{
				for (int j = 0; j < this.recentlyRemoved.Count; j++)
				{
					if (this.recentlyRemoved[j] == pos)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600C34E RID: 49998 RVA: 0x0047F37C File Offset: 0x0047D57C
		[PublicizedFrom(EAccessModifier.Internal)]
		public bool RemoveBlock(Vector3i blockRemoved)
		{
			for (int i = this.blocks.Count - 1; i >= 0; i--)
			{
				if (this.blocks[i] == blockRemoved)
				{
					if (this.recentlyRemoved == null)
					{
						this.recentlyRemoved = new List<Vector3i>();
					}
					this.recentlyRemoved.Add(this.blocks[i]);
					this.blocks.RemoveAt(i);
				}
			}
			return this.blocks.Count == 0;
		}

		// Token: 0x0600C34F RID: 49999 RVA: 0x0047F3FC File Offset: 0x0047D5FC
		[PublicizedFrom(EAccessModifier.Internal)]
		public bool RemoveBlocks(List<Vector3i> blocksRemoved)
		{
			for (int i = this.blocks.Count - 1; i >= 0; i--)
			{
				for (int j = 0; j < blocksRemoved.Count; j++)
				{
					if (this.blocks[i] == blocksRemoved[j])
					{
						this.blocks.RemoveAt(i);
						break;
					}
				}
			}
			return this.blocks.Count == 0;
		}

		// Token: 0x04009312 RID: 37650
		public List<Vector3i> blocks;

		// Token: 0x04009313 RID: 37651
		public List<Vector3i> recentlyRemoved;

		// Token: 0x04009314 RID: 37652
		public TwitchActionEntry Action;

		// Token: 0x04009315 RID: 37653
		public TwitchEventActionEntry Event;

		// Token: 0x04009316 RID: 37654
		public TwitchVoteEntry Vote;

		// Token: 0x04009317 RID: 37655
		public int BlockGroupID = -1;

		// Token: 0x04009318 RID: 37656
		public float TimeRemaining = -1f;

		// Token: 0x04009319 RID: 37657
		public TwitchRespawnEntry RespawnEntry;
	}
}
