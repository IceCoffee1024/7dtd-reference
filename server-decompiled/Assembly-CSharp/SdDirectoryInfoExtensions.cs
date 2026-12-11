using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x02000A1B RID: 2587
public static class SdDirectoryInfoExtensions
{
	// Token: 0x06004D02 RID: 19714 RVA: 0x001DC7A8 File Offset: 0x001DA9A8
	public static bool IsDirEmpty(this SdDirectoryInfo possiblyEmptyDir)
	{
		bool flag;
		using (IEnumerator<SdFileSystemInfo> enumerator = possiblyEmptyDir.EnumerateFileSystemInfos("*", SearchOption.AllDirectories).GetEnumerator())
		{
			flag = !enumerator.MoveNext();
		}
		return flag;
	}
}
