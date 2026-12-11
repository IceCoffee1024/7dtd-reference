using System;
using MusicUtils.Enums;
using UnityEngine;

namespace DynamicMusic
{
	// Token: 0x02001AF9 RID: 6905
	public struct ThreatLevel : IThreatLevel
	{
		// Token: 0x17001A30 RID: 6704
		// (get) Token: 0x0600CFED RID: 53229 RVA: 0x004B5F9F File Offset: 0x004B419F
		// (set) Token: 0x0600CFEE RID: 53230 RVA: 0x004B5FA7 File Offset: 0x004B41A7
		public ThreatLevelType Category
		{
			readonly get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001A31 RID: 6705
		// (get) Token: 0x0600CFEF RID: 53231 RVA: 0x004B5FB0 File Offset: 0x004B41B0
		// (set) Token: 0x0600CFF0 RID: 53232 RVA: 0x004B5FB8 File Offset: 0x004B41B8
		public float Numeric
		{
			get
			{
				return this.numeric;
			}
			set
			{
				if (value < 0.3f && Time.time - this.suspenseTimer <= 30f)
				{
					this.numeric = 0.3f;
					this.Category = ThreatLevelType.Spooked;
					return;
				}
				this.numeric = value;
				this.Category = ((value < 0.3f) ? ThreatLevelType.Safe : ((value < 0.7f) ? ThreatLevelType.Spooked : ThreatLevelType.Panicked));
				if (this.Category == ThreatLevelType.Spooked)
				{
					this.suspenseTimer = Time.time;
					return;
				}
				if (this.Category == ThreatLevelType.Panicked)
				{
					this.suspenseTimer = 0f;
				}
			}
		}

		// Token: 0x04009D91 RID: 40337
		public const float SPOOKED_THRESHOLD = 0.3f;

		// Token: 0x04009D92 RID: 40338
		public const float PANICKED_THRESHOLD = 0.7f;

		// Token: 0x04009D93 RID: 40339
		[PublicizedFrom(EAccessModifier.Private)]
		public const float SPOOKED_DECAY_TIME = 30f;

		// Token: 0x04009D94 RID: 40340
		[PublicizedFrom(EAccessModifier.Private)]
		public float suspenseTimer;

		// Token: 0x04009D96 RID: 40342
		[PublicizedFrom(EAccessModifier.Private)]
		public float numeric;
	}
}
