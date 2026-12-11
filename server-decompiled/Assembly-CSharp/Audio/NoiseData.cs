using System;

namespace Audio
{
	// Token: 0x02001B89 RID: 7049
	public class NoiseData
	{
		// Token: 0x0600D311 RID: 54033 RVA: 0x004C7CA7 File Offset: 0x004C5EA7
		public NoiseData()
		{
			this.volume = 0f;
			this.time = 1f;
			this.heatMapStrength = 0f;
			this.heatMapTime = 100UL;
			this.crouchMuffle = 1f;
		}

		// Token: 0x0400A0B7 RID: 41143
		public float volume;

		// Token: 0x0400A0B8 RID: 41144
		public float time;

		// Token: 0x0400A0B9 RID: 41145
		public float heatMapStrength;

		// Token: 0x0400A0BA RID: 41146
		public ulong heatMapTime;

		// Token: 0x0400A0BB RID: 41147
		public float crouchMuffle;
	}
}
