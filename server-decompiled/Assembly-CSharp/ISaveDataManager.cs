using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

// Token: 0x02000A13 RID: 2579
public interface ISaveDataManager
{
	// Token: 0x06004C6A RID: 19562
	void Init();

	// Token: 0x06004C6B RID: 19563
	void Cleanup();

	// Token: 0x06004C6C RID: 19564
	SaveDataWriteMode GetWriteMode();

	// Token: 0x06004C6D RID: 19565
	void SetWriteMode(SaveDataWriteMode writeMode);

	// Token: 0x06004C6E RID: 19566
	void RegisterRegionFileManager(RegionFileManager regionFileManager);

	// Token: 0x06004C6F RID: 19567
	void DeregisterRegionFileManager(RegionFileManager regionFileManager);

	// Token: 0x1700084C RID: 2124
	// (get) Token: 0x06004C70 RID: 19568
	bool AppliesSaveSizeLimit { get; }

	// Token: 0x06004C71 RID: 19569
	int CommitAsync();

	// Token: 0x06004C72 RID: 19570
	bool IsCommitPending(int token);

	// Token: 0x06004C73 RID: 19571
	void CommitSync();

	// Token: 0x06004C74 RID: 19572
	IEnumerator CommitCoroutine(Action<double> progressFeedback = null);

	// Token: 0x14000078 RID: 120
	// (add) Token: 0x06004C75 RID: 19573
	// (remove) Token: 0x06004C76 RID: 19574
	event Action CommitStarted;

	// Token: 0x14000079 RID: 121
	// (add) Token: 0x06004C77 RID: 19575
	// (remove) Token: 0x06004C78 RID: 19576
	event Action CommitFinished;

	// Token: 0x06004C79 RID: 19577
	bool ShouldLimitSize();

	// Token: 0x06004C7A RID: 19578
	void UpdateSizes();

	// Token: 0x06004C7B RID: 19579
	SaveDataSizes GetSizes();

	// Token: 0x06004C7C RID: 19580
	Stream ManagedFileOpen(SaveDataManagedPath path, FileMode mode, FileAccess access, FileShare share);

	// Token: 0x06004C7D RID: 19581
	void ManagedFileDelete(SaveDataManagedPath path);

	// Token: 0x06004C7E RID: 19582
	bool ManagedFileExists(SaveDataManagedPath path);

	// Token: 0x06004C7F RID: 19583
	DateTime ManagedFileGetLastWriteTimeUtc(SaveDataManagedPath path);

	// Token: 0x06004C80 RID: 19584
	SdDirectoryInfo ManagedDirectoryCreateDirectory(SaveDataManagedPath path);

	// Token: 0x06004C81 RID: 19585
	DateTime ManagedDirectoryGetLastWriteTimeUtc(SaveDataManagedPath path);

	// Token: 0x06004C82 RID: 19586
	bool ManagedDirectoryExists(SaveDataManagedPath path);

	// Token: 0x06004C83 RID: 19587
	IEnumerable<SaveDataManagedPath> ManagedDirectoryEnumerateDirectories(SaveDataManagedPath path, string searchPattern, SearchOption searchOption);

	// Token: 0x06004C84 RID: 19588
	IEnumerable<SaveDataManagedPath> ManagedDirectoryEnumerateFiles(SaveDataManagedPath path, string searchPattern, SearchOption searchOption);

	// Token: 0x06004C85 RID: 19589
	IEnumerable<SaveDataManagedPath> ManagedDirectoryEnumerateFileSystemEntries(SaveDataManagedPath path, string searchPattern, SearchOption searchOption);

	// Token: 0x06004C86 RID: 19590
	void ManagedDirectoryDelete(SaveDataManagedPath path, bool recursive);

	// Token: 0x06004C87 RID: 19591
	long ManagedFileInfoLength(SaveDataManagedPath path);

	// Token: 0x06004C88 RID: 19592
	IEnumerable<SdDirectoryInfo> ManagedDirectoryInfoEnumerateDirectories(SaveDataManagedPath path, string searchPattern, SearchOption searchOption);

	// Token: 0x06004C89 RID: 19593
	IEnumerable<SdFileInfo> ManagedDirectoryInfoEnumerateFiles(SaveDataManagedPath path, string searchPattern, SearchOption searchOption);

	// Token: 0x06004C8A RID: 19594
	IEnumerable<SdFileSystemInfo> ManagedDirectoryInfoEnumerateFileSystemInfos(SaveDataManagedPath path, string searchPattern, SearchOption searchOption);
}
