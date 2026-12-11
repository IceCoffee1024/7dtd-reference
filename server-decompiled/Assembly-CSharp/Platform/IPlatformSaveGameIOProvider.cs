using System;
using System.Collections.Generic;
using System.IO;

namespace Platform
{
	// Token: 0x02001C00 RID: 7168
	public interface IPlatformSaveGameIOProvider
	{
		// Token: 0x0600D5DB RID: 54747
		void ManagedFileRead(SaveDataManagedPath path, Stream dest);

		// Token: 0x0600D5DC RID: 54748
		void ManagedFileWrite(SaveDataManagedPath path, Stream src);

		// Token: 0x0600D5DD RID: 54749
		void ManagedFileCopy(SaveDataManagedPath sourceFileName, SaveDataManagedPath destFileName, bool overwrite = false);

		// Token: 0x0600D5DE RID: 54750
		void ManagedFileDelete(SaveDataManagedPath path);

		// Token: 0x0600D5DF RID: 54751
		bool ManagedFileExists(SaveDataManagedPath path);

		// Token: 0x0600D5E0 RID: 54752
		DateTime ManagedFileGetLastWriteTimeUtc(SaveDataManagedPath path);

		// Token: 0x0600D5E1 RID: 54753
		void ManagedFileMove(SaveDataManagedPath sourceFileName, SaveDataManagedPath destFileName);

		// Token: 0x0600D5E2 RID: 54754
		SdDirectoryInfo ManagedDirectoryCreateDirectory(SaveDataManagedPath path);

		// Token: 0x0600D5E3 RID: 54755
		DateTime ManagedDirectoryGetLastWriteTimeUtc(SaveDataManagedPath path);

		// Token: 0x0600D5E4 RID: 54756
		bool ManagedDirectoryExists(SaveDataManagedPath path);

		// Token: 0x0600D5E5 RID: 54757
		IEnumerable<SaveDataManagedPath> ManagedDirectoryEnumerateDirectories(SaveDataManagedPath path, string searchPattern, SearchOption searchOption);

		// Token: 0x0600D5E6 RID: 54758
		IEnumerable<SaveDataManagedPath> ManagedDirectoryEnumerateFiles(SaveDataManagedPath path, string searchPattern, SearchOption searchOption);

		// Token: 0x0600D5E7 RID: 54759
		IEnumerable<SaveDataManagedPath> ManagedDirectoryEnumerateFileSystemEntries(SaveDataManagedPath path, string searchPattern, SearchOption searchOption);

		// Token: 0x0600D5E8 RID: 54760
		void ManagedDirectoryDelete(SaveDataManagedPath path, bool recursive);

		// Token: 0x0600D5E9 RID: 54761
		long ManagedFileInfoLength(SaveDataManagedPath path);

		// Token: 0x0600D5EA RID: 54762
		IEnumerable<SdDirectoryInfo> ManagedDirectoryInfoEnumerateDirectories(SaveDataManagedPath path, string searchPattern, SearchOption searchOption);

		// Token: 0x0600D5EB RID: 54763
		IEnumerable<SdFileInfo> ManagedDirectoryInfoEnumerateFiles(SaveDataManagedPath path, string searchPattern, SearchOption searchOption);

		// Token: 0x0600D5EC RID: 54764
		IEnumerable<SdFileSystemInfo> ManagedDirectoryInfoEnumerateFileSystemInfos(SaveDataManagedPath path, string searchPattern, SearchOption searchOption);
	}
}
