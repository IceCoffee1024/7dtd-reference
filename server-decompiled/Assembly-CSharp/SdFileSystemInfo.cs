using System;
using System.IO;

// Token: 0x02000A20 RID: 2592
public abstract class SdFileSystemInfo
{
	// Token: 0x1700085A RID: 2138
	// (get) Token: 0x06004D5E RID: 19806 RVA: 0x001DD76B File Offset: 0x001DB96B
	// (set) Token: 0x06004D5F RID: 19807 RVA: 0x001DD773 File Offset: 0x001DB973
	public bool IsManaged
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700085B RID: 2139
	// (get) Token: 0x06004D60 RID: 19808 RVA: 0x001DD77C File Offset: 0x001DB97C
	// (set) Token: 0x06004D61 RID: 19809 RVA: 0x001DD784 File Offset: 0x001DB984
	public SaveDataManagedPath ManagedPath
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x06004D62 RID: 19810 RVA: 0x001DD78D File Offset: 0x001DB98D
	[PublicizedFrom(EAccessModifier.Protected)]
	public SdFileSystemInfo(FileSystemInfo fileSystemInfo)
	{
		this.Reinitialize(fileSystemInfo);
	}

	// Token: 0x06004D63 RID: 19811 RVA: 0x001DD79C File Offset: 0x001DB99C
	[PublicizedFrom(EAccessModifier.Protected)]
	public SdFileSystemInfo(FileSystemInfo fileSystemInfo, SaveDataManagedPath managedPath)
	{
		this.m_fileSystemInfo = fileSystemInfo;
		this.IsManaged = true;
		this.ManagedPath = managedPath;
	}

	// Token: 0x06004D64 RID: 19812 RVA: 0x001DD7BC File Offset: 0x001DB9BC
	[PublicizedFrom(EAccessModifier.Protected)]
	public void Reinitialize(FileSystemInfo fileSystemInfo)
	{
		this.m_fileSystemInfo = fileSystemInfo;
		SaveDataManagedPath saveDataManagedPath;
		this.IsManaged = SaveDataUtils.TryGetManagedPath(fileSystemInfo.FullName, out saveDataManagedPath);
		this.ManagedPath = saveDataManagedPath;
	}

	// Token: 0x1700085C RID: 2140
	// (get) Token: 0x06004D65 RID: 19813 RVA: 0x001DD7EA File Offset: 0x001DB9EA
	public virtual string FullName
	{
		get
		{
			return this.m_fileSystemInfo.FullName;
		}
	}

	// Token: 0x1700085D RID: 2141
	// (get) Token: 0x06004D66 RID: 19814 RVA: 0x001DD7F7 File Offset: 0x001DB9F7
	public string Extension
	{
		get
		{
			return this.m_fileSystemInfo.Extension;
		}
	}

	// Token: 0x1700085E RID: 2142
	// (get) Token: 0x06004D67 RID: 19815
	public abstract string Name { get; }

	// Token: 0x1700085F RID: 2143
	// (get) Token: 0x06004D68 RID: 19816
	public abstract bool Exists { get; }

	// Token: 0x06004D69 RID: 19817
	public abstract void Delete();

	// Token: 0x17000860 RID: 2144
	// (get) Token: 0x06004D6A RID: 19818 RVA: 0x001DD804 File Offset: 0x001DBA04
	public DateTime LastWriteTime
	{
		get
		{
			return this.LastWriteTimeUtc.ToLocalTime();
		}
	}

	// Token: 0x17000861 RID: 2145
	// (get) Token: 0x06004D6B RID: 19819 RVA: 0x001DD81F File Offset: 0x001DBA1F
	public DateTime LastWriteTimeUtc
	{
		get
		{
			if (!this.IsManaged)
			{
				return this.m_fileSystemInfo.LastWriteTimeUtc;
			}
			if (this.m_fileSystemInfo is DirectoryInfo)
			{
				return SdDirectory.ManagedGetLastWriteTimeUtc(this.ManagedPath);
			}
			return SdFile.ManagedGetLastWriteTimeUtc(this.ManagedPath);
		}
	}

	// Token: 0x06004D6C RID: 19820 RVA: 0x001DD859 File Offset: 0x001DBA59
	public void Refresh()
	{
		this.m_fileSystemInfo.Refresh();
		this.Reinitialize(this.m_fileSystemInfo);
	}

	// Token: 0x04003C4C RID: 15436
	[PublicizedFrom(EAccessModifier.Private)]
	public FileSystemInfo m_fileSystemInfo;
}
