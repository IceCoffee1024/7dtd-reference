using System;

namespace Platform
{
	// Token: 0x02001BDF RID: 7135
	public interface IMasterServerAnnouncer
	{
		// Token: 0x0600D50B RID: 54539
		void Init(IPlatform _owner);

		// Token: 0x0600D50C RID: 54540
		void Update();

		// Token: 0x17001AE1 RID: 6881
		// (get) Token: 0x0600D50D RID: 54541
		bool GameServerInitialized { get; }

		// Token: 0x0600D50E RID: 54542
		string GetServerPorts();

		// Token: 0x0600D50F RID: 54543
		void AdvertiseServer(Action _onServerRegistered);

		// Token: 0x0600D510 RID: 54544
		void StopServer();
	}
}
