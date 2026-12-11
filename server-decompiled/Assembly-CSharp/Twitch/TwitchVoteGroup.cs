using System;
using System.Collections.Generic;
using UnityEngine;

namespace Twitch
{
	// Token: 0x020018D4 RID: 6356
	public class TwitchVoteGroup
	{
		// Token: 0x0600C3C5 RID: 50117 RVA: 0x00481FE3 File Offset: 0x004801E3
		public TwitchVoteGroup(string name)
		{
			this.Name = name;
		}

		// Token: 0x0600C3C6 RID: 50118 RVA: 0x00482008 File Offset: 0x00480208
		public TwitchVoteType GetNextVoteType()
		{
			this.index++;
			if (this.index >= this.VoteTypes.Count)
			{
				this.index = 0;
			}
			return this.VoteTypes[this.index];
		}

		// Token: 0x0600C3C7 RID: 50119 RVA: 0x00482044 File Offset: 0x00480244
		public void ShuffleVoteTypes()
		{
			for (int i = 0; i <= this.VoteTypes.Count * this.VoteTypes.Count; i++)
			{
				int num = global::UnityEngine.Random.Range(0, this.VoteTypes.Count);
				int num2 = global::UnityEngine.Random.Range(0, this.VoteTypes.Count);
				if (num != num2)
				{
					TwitchVoteType twitchVoteType = this.VoteTypes[num];
					this.VoteTypes[num] = this.VoteTypes[num2];
					this.VoteTypes[num2] = twitchVoteType;
				}
			}
		}

		// Token: 0x040093D7 RID: 37847
		public string Name = "";

		// Token: 0x040093D8 RID: 37848
		public List<TwitchVoteType> VoteTypes = new List<TwitchVoteType>();

		// Token: 0x040093D9 RID: 37849
		[PublicizedFrom(EAccessModifier.Private)]
		public int index;

		// Token: 0x040093DA RID: 37850
		public bool SkippedThisVote;
	}
}
