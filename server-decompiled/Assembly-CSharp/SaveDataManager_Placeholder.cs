using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// Token: 0x02000A40 RID: 2624
public class SaveDataManager_Placeholder : ISaveDataManager
{
	// Token: 0x06004EA3 RID: 20131 RVA: 0x000027FC File Offset: 0x000009FC
	public void Init()
	{
	}

	// Token: 0x06004EA4 RID: 20132 RVA: 0x00010C96 File Offset: 0x0000EE96
	public SaveDataWriteMode GetWriteMode()
	{
		return SaveDataWriteMode.None;
	}

	// Token: 0x06004EA5 RID: 20133 RVA: 0x000027FC File Offset: 0x000009FC
	public void SetWriteMode(SaveDataWriteMode writeMode)
	{
	}

	// Token: 0x06004EA6 RID: 20134 RVA: 0x000027FC File Offset: 0x000009FC
	public void Cleanup()
	{
	}

	// Token: 0x06004EA7 RID: 20135 RVA: 0x000027FC File Offset: 0x000009FC
	public void RegisterRegionFileManager(RegionFileManager regionFileManager)
	{
	}

	// Token: 0x06004EA8 RID: 20136 RVA: 0x000027FC File Offset: 0x000009FC
	public void DeregisterRegionFileManager(RegionFileManager regionFileManager)
	{
	}

	// Token: 0x1700088F RID: 2191
	// (get) Token: 0x06004EA9 RID: 20137 RVA: 0x00010C96 File Offset: 0x0000EE96
	public bool AppliesSaveSizeLimit
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004EAA RID: 20138 RVA: 0x00010C96 File Offset: 0x0000EE96
	public int CommitAsync()
	{
		return 0;
	}

	// Token: 0x06004EAB RID: 20139 RVA: 0x00010C96 File Offset: 0x0000EE96
	public bool IsCommitPending(int token)
	{
		return false;
	}

	// Token: 0x06004EAC RID: 20140 RVA: 0x000027FC File Offset: 0x000009FC
	public void CommitSync()
	{
	}

	// Token: 0x06004EAD RID: 20141 RVA: 0x001E2231 File Offset: 0x001E0431
	public IEnumerator CommitCoroutine(Action<double> progressFeedback = null)
	{
		yield break;
	}

	// Token: 0x1400007C RID: 124
	// (add) Token: 0x06004EAE RID: 20142 RVA: 0x000027FC File Offset: 0x000009FC
	// (remove) Token: 0x06004EAF RID: 20143 RVA: 0x000027FC File Offset: 0x000009FC
	public event Action CommitStarted
	{
		add
		{
		}
		remove
		{
		}
	}

	// Token: 0x1400007D RID: 125
	// (add) Token: 0x06004EB0 RID: 20144 RVA: 0x000027FC File Offset: 0x000009FC
	// (remove) Token: 0x06004EB1 RID: 20145 RVA: 0x000027FC File Offset: 0x000009FC
	public event Action CommitFinished
	{
		add
		{
		}
		remove
		{
		}
	}

	// Token: 0x06004EB2 RID: 20146 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool ShouldLimitSize()
	{
		return false;
	}

	// Token: 0x06004EB3 RID: 20147 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void UpdateSizes()
	{
	}

	// Token: 0x06004EB4 RID: 20148 RVA: 0x001E223C File Offset: 0x001E043C
	public virtual SaveDataSizes GetSizes()
	{
		return default(SaveDataSizes);
	}

	// Token: 0x06004EB5 RID: 20149 RVA: 0x001E2252 File Offset: 0x001E0452
	public virtual Stream ManagedFileOpen(SaveDataManagedPath path, FileMode mode, FileAccess access, FileShare share)
	{
		return File.Open(path.GetOriginalPath(), mode, access, share);
	}

	// Token: 0x06004EB6 RID: 20150 RVA: 0x001E2263 File Offset: 0x001E0463
	public virtual void ManagedFileDelete(SaveDataManagedPath path)
	{
		File.Delete(path.GetOriginalPath());
	}

	// Token: 0x06004EB7 RID: 20151 RVA: 0x001E2270 File Offset: 0x001E0470
	public virtual bool ManagedFileExists(SaveDataManagedPath path)
	{
		return File.Exists(path.GetOriginalPath());
	}

	// Token: 0x06004EB8 RID: 20152 RVA: 0x001E227D File Offset: 0x001E047D
	public virtual DateTime ManagedFileGetLastWriteTimeUtc(SaveDataManagedPath path)
	{
		return File.GetLastWriteTimeUtc(path.GetOriginalPath());
	}

	// Token: 0x06004EB9 RID: 20153 RVA: 0x001E228A File Offset: 0x001E048A
	public virtual SdDirectoryInfo ManagedDirectoryCreateDirectory(SaveDataManagedPath path)
	{
		return new SdDirectoryInfo(Directory.CreateDirectory(path.GetOriginalPath()));
	}

	// Token: 0x06004EBA RID: 20154 RVA: 0x001E229C File Offset: 0x001E049C
	public virtual DateTime ManagedDirectoryGetLastWriteTimeUtc(SaveDataManagedPath path)
	{
		return Directory.GetLastWriteTimeUtc(path.GetOriginalPath());
	}

	// Token: 0x06004EBB RID: 20155 RVA: 0x001E22A9 File Offset: 0x001E04A9
	public virtual bool ManagedDirectoryExists(SaveDataManagedPath path)
	{
		return Directory.Exists(path.GetOriginalPath());
	}

	// Token: 0x06004EBC RID: 20156 RVA: 0x001E22B6 File Offset: 0x001E04B6
	public virtual IEnumerable<SaveDataManagedPath> ManagedDirectoryEnumerateDirectories(SaveDataManagedPath path, string searchPattern, SearchOption searchOption)
	{
		return SaveDataManager_Placeholder.ConvertPathsToManagedPaths(Directory.EnumerateDirectories(path.GetOriginalPath(), searchPattern, searchOption));
	}

	// Token: 0x06004EBD RID: 20157 RVA: 0x001E22CA File Offset: 0x001E04CA
	public virtual IEnumerable<SaveDataManagedPath> ManagedDirectoryEnumerateFiles(SaveDataManagedPath path, string searchPattern, SearchOption searchOption)
	{
		return SaveDataManager_Placeholder.ConvertPathsToManagedPaths(Directory.EnumerateFiles(path.GetOriginalPath(), searchPattern, searchOption));
	}

	// Token: 0x06004EBE RID: 20158 RVA: 0x001E22DE File Offset: 0x001E04DE
	public virtual IEnumerable<SaveDataManagedPath> ManagedDirectoryEnumerateFileSystemEntries(SaveDataManagedPath path, string searchPattern, SearchOption searchOption)
	{
		return SaveDataManager_Placeholder.ConvertPathsToManagedPaths(Directory.EnumerateFileSystemEntries(path.GetOriginalPath(), searchPattern, searchOption));
	}

	// Token: 0x06004EBF RID: 20159 RVA: 0x001E22F2 File Offset: 0x001E04F2
	[PublicizedFrom(EAccessModifier.Private)]
	public static IEnumerable<SaveDataManagedPath> ConvertPathsToManagedPaths(IEnumerable<string> paths)
	{
		using (IEnumerator<string> enumerator = paths.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SaveDataManagedPath saveDataManagedPath;
				if (SaveDataUtils.TryGetManagedPath(enumerator.Current, out saveDataManagedPath))
				{
					yield return saveDataManagedPath;
				}
			}
		}
		IEnumerator<string> enumerator = null;
		yield break;
		yield break;
	}

	// Token: 0x06004EC0 RID: 20160 RVA: 0x001E2302 File Offset: 0x001E0502
	public virtual void ManagedDirectoryDelete(SaveDataManagedPath path, bool recursive)
	{
		Directory.Delete(path.GetOriginalPath(), recursive);
	}

	// Token: 0x06004EC1 RID: 20161 RVA: 0x001E2310 File Offset: 0x001E0510
	public long ManagedFileInfoLength(SaveDataManagedPath path)
	{
		return new FileInfo(path.GetOriginalPath()).Length;
	}

	// Token: 0x06004EC2 RID: 20162 RVA: 0x001E2322 File Offset: 0x001E0522
	public virtual IEnumerable<SdDirectoryInfo> ManagedDirectoryInfoEnumerateDirectories(SaveDataManagedPath path, string searchPattern, SearchOption searchOption)
	{
		return from x in new DirectoryInfo(path.GetOriginalPath()).EnumerateDirectories(searchPattern, searchOption)
			select new SdDirectoryInfo(x);
	}

	// Token: 0x06004EC3 RID: 20163 RVA: 0x001E235A File Offset: 0x001E055A
	public virtual IEnumerable<SdFileInfo> ManagedDirectoryInfoEnumerateFiles(SaveDataManagedPath path, string searchPattern, SearchOption searchOption)
	{
		return from x in new DirectoryInfo(path.GetOriginalPath()).EnumerateFiles(searchPattern, searchOption)
			select new SdFileInfo(x);
	}

	// Token: 0x06004EC4 RID: 20164 RVA: 0x001E2392 File Offset: 0x001E0592
	public virtual IEnumerable<SdFileSystemInfo> ManagedDirectoryInfoEnumerateFileSystemInfos(SaveDataManagedPath path, string searchPattern, SearchOption searchOption)
	{
		return new DirectoryInfo(path.GetOriginalPath()).EnumerateFileSystemInfos(searchPattern, searchOption).Select<FileSystemInfo, SdFileSystemInfo>(new Func<FileSystemInfo, SdFileSystemInfo>(SdDirectoryInfo.WrapFileSystemInfo));
	}

	// Token: 0x04003CF8 RID: 15608
	public static readonly SaveDataManager_Placeholder Instance = new SaveDataManager_Placeholder();
}
