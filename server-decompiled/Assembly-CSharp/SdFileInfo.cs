using System;
using System.IO;

// Token: 0x02000A1F RID: 2591
public class SdFileInfo : SdFileSystemInfo
{
	// Token: 0x06004D47 RID: 19783 RVA: 0x001DD463 File Offset: 0x001DB663
	public SdFileInfo(string fileName)
		: this(new FileInfo(fileName))
	{
	}

	// Token: 0x06004D48 RID: 19784 RVA: 0x001DD471 File Offset: 0x001DB671
	[PublicizedFrom(EAccessModifier.Internal)]
	public SdFileInfo(SaveDataManagedPath managedPath)
		: this(new FileInfo(managedPath.GetOriginalPath()), managedPath)
	{
	}

	// Token: 0x06004D49 RID: 19785 RVA: 0x001DD485 File Offset: 0x001DB685
	[PublicizedFrom(EAccessModifier.Internal)]
	public SdFileInfo(FileInfo fileInfo)
		: base(fileInfo)
	{
		this.m_fileInfo = fileInfo;
	}

	// Token: 0x06004D4A RID: 19786 RVA: 0x001DD495 File Offset: 0x001DB695
	[PublicizedFrom(EAccessModifier.Private)]
	public SdFileInfo(FileInfo fileInfo, SaveDataManagedPath managedPath)
		: base(fileInfo, managedPath)
	{
		this.m_fileInfo = fileInfo;
	}

	// Token: 0x06004D4B RID: 19787 RVA: 0x001DD4A6 File Offset: 0x001DB6A6
	[PublicizedFrom(EAccessModifier.Private)]
	public void Reinitialize(FileInfo fileInfo)
	{
		base.Reinitialize(fileInfo);
		this.m_fileInfo = fileInfo;
	}

	// Token: 0x17000855 RID: 2133
	// (get) Token: 0x06004D4C RID: 19788 RVA: 0x001DD4B6 File Offset: 0x001DB6B6
	public override string Name
	{
		get
		{
			return this.m_fileInfo.Name;
		}
	}

	// Token: 0x17000856 RID: 2134
	// (get) Token: 0x06004D4D RID: 19789 RVA: 0x001DD4C3 File Offset: 0x001DB6C3
	public long Length
	{
		get
		{
			if (base.IsManaged)
			{
				return SaveDataUtils.SaveDataManager.ManagedFileInfoLength(base.ManagedPath);
			}
			return this.m_fileInfo.Length;
		}
	}

	// Token: 0x17000857 RID: 2135
	// (get) Token: 0x06004D4E RID: 19790 RVA: 0x001DD4E9 File Offset: 0x001DB6E9
	public string DirectoryName
	{
		get
		{
			return this.m_fileInfo.DirectoryName;
		}
	}

	// Token: 0x17000858 RID: 2136
	// (get) Token: 0x06004D4F RID: 19791 RVA: 0x001DD4F6 File Offset: 0x001DB6F6
	public SdDirectoryInfo Directory
	{
		get
		{
			return new SdDirectoryInfo(this.m_fileInfo.Directory);
		}
	}

	// Token: 0x06004D50 RID: 19792 RVA: 0x001DD508 File Offset: 0x001DB708
	public StreamReader OpenText()
	{
		if (!base.IsManaged)
		{
			return this.m_fileInfo.OpenText();
		}
		return SdFile.ManagedOpenText(base.ManagedPath);
	}

	// Token: 0x06004D51 RID: 19793 RVA: 0x001DD529 File Offset: 0x001DB729
	public StreamWriter CreateText()
	{
		if (!base.IsManaged)
		{
			return this.m_fileInfo.CreateText();
		}
		return SdFile.ManagedCreateText(base.ManagedPath);
	}

	// Token: 0x06004D52 RID: 19794 RVA: 0x001DD54A File Offset: 0x001DB74A
	public StreamWriter AppendText()
	{
		if (!base.IsManaged)
		{
			return this.m_fileInfo.AppendText();
		}
		return SdFile.ManagedAppendText(base.ManagedPath);
	}

	// Token: 0x06004D53 RID: 19795 RVA: 0x001DD56C File Offset: 0x001DB76C
	public SdFileInfo CopyTo(string destFileName)
	{
		bool isManaged = base.IsManaged;
		SaveDataManagedPath saveDataManagedPath;
		bool flag = SaveDataUtils.TryGetManagedPath(destFileName, out saveDataManagedPath);
		if (isManaged && flag)
		{
			SdFile.ManagedToManagedCopy(base.ManagedPath, saveDataManagedPath, false);
		}
		else if (isManaged)
		{
			SdFile.ManagedToUnmanagedCopy(base.ManagedPath, destFileName, false);
		}
		else if (flag)
		{
			SdFile.UnmanagedToManagedCopy(this.FullName, saveDataManagedPath, false);
		}
		else
		{
			this.m_fileInfo.CopyTo(destFileName, false);
		}
		return new SdFileInfo(destFileName);
	}

	// Token: 0x06004D54 RID: 19796 RVA: 0x001DD5D8 File Offset: 0x001DB7D8
	public SdFileInfo CopyTo(string destFileName, bool overwrite)
	{
		bool isManaged = base.IsManaged;
		SaveDataManagedPath saveDataManagedPath;
		bool flag = SaveDataUtils.TryGetManagedPath(destFileName, out saveDataManagedPath);
		if (isManaged && flag)
		{
			SdFile.ManagedToManagedCopy(base.ManagedPath, saveDataManagedPath, overwrite);
		}
		else if (isManaged)
		{
			SdFile.ManagedToUnmanagedCopy(base.ManagedPath, destFileName, overwrite);
		}
		else if (flag)
		{
			SdFile.UnmanagedToManagedCopy(this.FullName, saveDataManagedPath, overwrite);
		}
		else
		{
			this.m_fileInfo.CopyTo(destFileName, overwrite);
		}
		return new SdFileInfo(destFileName);
	}

	// Token: 0x06004D55 RID: 19797 RVA: 0x001DD641 File Offset: 0x001DB841
	public Stream Create()
	{
		if (!base.IsManaged)
		{
			return this.m_fileInfo.Create();
		}
		return SdFile.ManagedCreate(base.ManagedPath);
	}

	// Token: 0x06004D56 RID: 19798 RVA: 0x001DD662 File Offset: 0x001DB862
	public override void Delete()
	{
		if (base.IsManaged)
		{
			SdFile.ManagedDelete(base.ManagedPath);
			return;
		}
		this.m_fileInfo.Delete();
	}

	// Token: 0x17000859 RID: 2137
	// (get) Token: 0x06004D57 RID: 19799 RVA: 0x001DD683 File Offset: 0x001DB883
	public override bool Exists
	{
		get
		{
			if (!base.IsManaged)
			{
				return this.m_fileInfo.Exists;
			}
			return SdFile.ManagedExists(base.ManagedPath);
		}
	}

	// Token: 0x06004D58 RID: 19800 RVA: 0x001DD6A4 File Offset: 0x001DB8A4
	public Stream Open(FileMode mode)
	{
		if (base.IsManaged)
		{
			return SdFile.ManagedOpen(base.ManagedPath, mode, FileAccess.ReadWrite, FileShare.None);
		}
		return this.m_fileInfo.Open(mode);
	}

	// Token: 0x06004D59 RID: 19801 RVA: 0x001DD6C9 File Offset: 0x001DB8C9
	public Stream Open(FileMode mode, FileAccess access)
	{
		if (base.IsManaged)
		{
			return SdFile.ManagedOpen(base.ManagedPath, mode, access, FileShare.None);
		}
		return this.m_fileInfo.Open(mode, access);
	}

	// Token: 0x06004D5A RID: 19802 RVA: 0x001DD6EF File Offset: 0x001DB8EF
	public Stream Open(FileMode mode, FileAccess access, FileShare share)
	{
		if (base.IsManaged)
		{
			return SdFile.ManagedOpen(base.ManagedPath, mode, access, share);
		}
		return this.m_fileInfo.Open(mode, access, share);
	}

	// Token: 0x06004D5B RID: 19803 RVA: 0x001DD716 File Offset: 0x001DB916
	public Stream OpenRead()
	{
		if (base.IsManaged)
		{
			return SdFile.ManagedOpen(base.ManagedPath, FileMode.Open, FileAccess.Read, FileShare.Read);
		}
		return this.m_fileInfo.OpenRead();
	}

	// Token: 0x06004D5C RID: 19804 RVA: 0x001DD73A File Offset: 0x001DB93A
	public Stream OpenWrite()
	{
		if (base.IsManaged)
		{
			return SdFile.ManagedOpen(base.ManagedPath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
		}
		return this.m_fileInfo.OpenWrite();
	}

	// Token: 0x06004D5D RID: 19805 RVA: 0x001DD75E File Offset: 0x001DB95E
	public override string ToString()
	{
		return this.m_fileInfo.ToString();
	}

	// Token: 0x04003C4B RID: 15435
	[PublicizedFrom(EAccessModifier.Private)]
	public FileInfo m_fileInfo;
}
