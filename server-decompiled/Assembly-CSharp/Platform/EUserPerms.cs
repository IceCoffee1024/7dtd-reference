using System;

namespace Platform
{
	// Token: 0x02001C22 RID: 7202
	[Flags]
	public enum EUserPerms
	{
		// Token: 0x0400A32D RID: 41773
		Multiplayer = 1,
		// Token: 0x0400A32E RID: 41774
		Communication = 2,
		// Token: 0x0400A32F RID: 41775
		Crossplay = 4,
		// Token: 0x0400A330 RID: 41776
		HostMultiplayer = 8,
		// Token: 0x0400A331 RID: 41777
		All = 15
	}
}
