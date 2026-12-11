using System;
using MusicUtils.Enums;

namespace DynamicMusic
{
	// Token: 0x02001A95 RID: 6805
	public abstract class AbstractMusicTimeTracker : AbstractFilter, IFilter<SectionType>
	{
		// Token: 0x0600CE07 RID: 52743 RVA: 0x004B1033 File Offset: 0x004AF233
		[PublicizedFrom(EAccessModifier.Protected)]
		public AbstractMusicTimeTracker()
		{
		}

		// Token: 0x04009CB1 RID: 40113
		[PublicizedFrom(EAccessModifier.Protected)]
		public float dailyAllottedPlayTime;

		// Token: 0x04009CB2 RID: 40114
		[PublicizedFrom(EAccessModifier.Protected)]
		public float dailyPlayTimeUsed;

		// Token: 0x04009CB3 RID: 40115
		[PublicizedFrom(EAccessModifier.Protected)]
		public float musicStartTime;

		// Token: 0x04009CB4 RID: 40116
		[PublicizedFrom(EAccessModifier.Protected)]
		public bool IsMusicPlaying;

		// Token: 0x04009CB5 RID: 40117
		[PublicizedFrom(EAccessModifier.Protected)]
		public float pauseDuration;

		// Token: 0x04009CB6 RID: 40118
		[PublicizedFrom(EAccessModifier.Protected)]
		public float pauseStartTime;
	}
}
