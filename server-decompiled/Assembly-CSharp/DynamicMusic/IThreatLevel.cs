using System;
using MusicUtils.Enums;

namespace DynamicMusic
{
	// Token: 0x02001AF5 RID: 6901
	public interface IThreatLevel
	{
		// Token: 0x17001A29 RID: 6697
		// (get) Token: 0x0600CFDE RID: 53214
		ThreatLevelType Category { get; }

		// Token: 0x17001A2A RID: 6698
		// (get) Token: 0x0600CFDF RID: 53215
		// (set) Token: 0x0600CFE0 RID: 53216
		float Numeric { get; set; }
	}
}
