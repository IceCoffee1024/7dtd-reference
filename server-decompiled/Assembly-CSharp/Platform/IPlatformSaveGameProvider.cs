using System;

namespace Platform
{
	// Token: 0x02001BFF RID: 7167
	public interface IPlatformSaveGameProvider : IPlatformSaveGameIOProvider
	{
		// Token: 0x17001B18 RID: 6936
		// (get) Token: 0x0600D5CE RID: 54734
		ESaveGameProviderStatus Status { get; }

		// Token: 0x17001B19 RID: 6937
		// (get) Token: 0x0600D5CF RID: 54735
		IPlatformSaveGameIOProvider Cache { get; }

		// Token: 0x14000124 RID: 292
		// (add) Token: 0x0600D5D0 RID: 54736
		// (remove) Token: 0x0600D5D1 RID: 54737
		event Action Initialized;

		// Token: 0x0600D5D2 RID: 54738
		void Init(IPlatform _owner);

		// Token: 0x0600D5D3 RID: 54739
		void Destroy();

		// Token: 0x0600D5D4 RID: 54740
		bool ShouldBackup();

		// Token: 0x0600D5D5 RID: 54741
		bool ShouldCommit();

		// Token: 0x0600D5D6 RID: 54742
		double GetCommitProgress();

		// Token: 0x0600D5D7 RID: 54743
		void Flush(bool waitForFlush);

		// Token: 0x0600D5D8 RID: 54744
		bool ShouldLimitSize();

		// Token: 0x0600D5D9 RID: 54745
		void UpdateSizes();

		// Token: 0x0600D5DA RID: 54746
		SaveDataSizes GetSizes();
	}
}
