using System;
using System.Collections.Generic;
using System.Linq;

namespace Platform.XBL.Save
{
	// Token: 0x02001CB5 RID: 7349
	public sealed class PathEnumerationInfo
	{
		// Token: 0x0600D969 RID: 55657 RVA: 0x004DE1E2 File Offset: 0x004DC3E2
		public PathEnumerationInfo(string relativePath, bool isDirectory, bool isFile)
		{
			this.RelativePath = relativePath;
			this.IsDirectory = isDirectory;
			this.IsFile = isFile;
		}

		// Token: 0x0600D96A RID: 55658 RVA: 0x004DE200 File Offset: 0x004DC400
		public override string ToString()
		{
			return string.Format("{0}[{1}=\"{2}\", {3}={4}, {5}={6}]", new object[] { "PathEnumerationInfo", "RelativePath", this.RelativePath, "IsDirectory", this.IsDirectory, "IsFile", this.IsFile });
		}

		// Token: 0x0600D96B RID: 55659 RVA: 0x004DE264 File Offset: 0x004DC464
		public void UsedOnlyForAOTCodeGeneration()
		{
			IEnumerable<SaveDataManagedPath> enumerable = from _ in Enumerable.Empty<PathEnumerationInfo>()
				select null;
			enumerable.Select<SaveDataManagedPath, SdFileSystemInfo>((SaveDataManagedPath _) => null);
			enumerable.Select<SaveDataManagedPath, SdDirectoryInfo>((SaveDataManagedPath _) => null);
			enumerable.Select<SaveDataManagedPath, SdFileInfo>((SaveDataManagedPath _) => null);
			throw new InvalidOperationException("This method is used for AOT code generation only. Do not call it at runtime.");
		}

		// Token: 0x0400A570 RID: 42352
		public readonly string RelativePath;

		// Token: 0x0400A571 RID: 42353
		public readonly bool IsDirectory;

		// Token: 0x0400A572 RID: 42354
		public readonly bool IsFile;
	}
}
