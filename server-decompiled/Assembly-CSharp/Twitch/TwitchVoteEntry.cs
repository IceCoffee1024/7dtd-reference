using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x020018D3 RID: 6355
	public class TwitchVoteEntry
	{
		// Token: 0x0600C3C4 RID: 50116 RVA: 0x00481FA9 File Offset: 0x004801A9
		public TwitchVoteEntry(string voteCommand, TwitchVote voteClass)
		{
			this.VoteCommand = voteCommand;
			this.VoteClass = voteClass;
		}

		// Token: 0x040093CE RID: 37838
		public TwitchVote VoteClass;

		// Token: 0x040093CF RID: 37839
		public string VoteCommand;

		// Token: 0x040093D0 RID: 37840
		public TwitchVotingManager Owner;

		// Token: 0x040093D1 RID: 37841
		public int VoteCount;

		// Token: 0x040093D2 RID: 37842
		public int Index = -1;

		// Token: 0x040093D3 RID: 37843
		public bool UIDirty = true;

		// Token: 0x040093D4 RID: 37844
		public bool Complete;

		// Token: 0x040093D5 RID: 37845
		public List<string> VoterNames = new List<string>();

		// Token: 0x040093D6 RID: 37846
		public List<int> ActiveSpawns = new List<int>();
	}
}
