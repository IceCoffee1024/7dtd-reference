using System;

namespace Platform.XBL.Save.Storage
{
	// Token: 0x02001CC4 RID: 7364
	public interface ISaveStorageProvider : IDisposable
	{
		// Token: 0x17001B9F RID: 7071
		// (get) Token: 0x0600D9CC RID: 55756
		SizeTracker SizeTracker { get; }

		// Token: 0x17001BA0 RID: 7072
		// (get) Token: 0x0600D9CD RID: 55757
		ISaveStorageContainer RootSaveStorageContainer { get; }

		// Token: 0x0600D9CE RID: 55758
		void InitializeAsync(IPlatform owner, long maxSizeBytes, SingleThreadTaskScheduler taskScheduler, OnGameSaveProviderStatusChanged statusChanged);

		// Token: 0x0600D9CF RID: 55759
		void Flush(bool waitForFlush);
	}
}
