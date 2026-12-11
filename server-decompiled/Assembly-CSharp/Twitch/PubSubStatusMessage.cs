using System;
using System.Collections.Generic;

namespace Twitch
{
	// Token: 0x02001851 RID: 6225
	[Serializable]
	public class PubSubStatusMessage
	{
		// Token: 0x0400901C RID: 36892
		public string opaqueId;

		// Token: 0x0400901D RID: 36893
		public string displayName;

		// Token: 0x0400901E RID: 36894
		public string status;

		// Token: 0x0400901F RID: 36895
		public List<string> party;

		// Token: 0x04009020 RID: 36896
		public string commands;

		// Token: 0x04009021 RID: 36897
		public string language;

		// Token: 0x04009022 RID: 36898
		public List<string> actionTypes;
	}
}
