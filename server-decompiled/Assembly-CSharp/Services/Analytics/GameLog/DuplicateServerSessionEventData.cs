using System;
using Newtonsoft.Json;

namespace Services.Analytics.GameLog
{
	// Token: 0x020016BC RID: 5820
	public class DuplicateServerSessionEventData : BaseEventData
	{
		// Token: 0x17001609 RID: 5641
		// (get) Token: 0x0600B5C4 RID: 46532 RVA: 0x0043FF88 File Offset: 0x0043E188
		public override string EventType
		{
			get
			{
				return "Sessions.Duplicate" + (this.ServerJoined ? "Joined" : "Found");
			}
		}

		// Token: 0x0600B5C5 RID: 46533 RVA: 0x0043FFA8 File Offset: 0x0043E1A8
		public DuplicateServerSessionEventData(bool serverJoined, int sessionCount, bool hasEosClientId, bool dedicatedServer, string serverAddress, int serverPort, string serverSessionId, string uniqueId, string serverName)
		{
			this.ServerJoined = serverJoined;
			this.SessionCount = sessionCount;
			this.HasEosClientId = hasEosClientId;
			this.DedicatedServer = dedicatedServer;
			this.ServerAddress = serverAddress;
			this.ServerPort = serverPort;
			this.ServerSessionId = serverSessionId;
			this.UniqueId = uniqueId;
			this.ServerName = serverName;
		}

		// Token: 0x0400882D RID: 34861
		[JsonIgnore]
		public bool ServerJoined;

		// Token: 0x0400882E RID: 34862
		public int SessionCount;

		// Token: 0x0400882F RID: 34863
		public bool HasEosClientId;

		// Token: 0x04008830 RID: 34864
		public bool DedicatedServer;

		// Token: 0x04008831 RID: 34865
		public string ServerAddress;

		// Token: 0x04008832 RID: 34866
		public int ServerPort;

		// Token: 0x04008833 RID: 34867
		public string ServerSessionId;

		// Token: 0x04008834 RID: 34868
		public string UniqueId;

		// Token: 0x04008835 RID: 34869
		public string ServerName;
	}
}
