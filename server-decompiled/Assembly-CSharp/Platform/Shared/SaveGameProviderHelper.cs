using System;
using System.Collections.Generic;

namespace Platform.Shared
{
	// Token: 0x02001D2B RID: 7467
	public static class SaveGameProviderHelper
	{
		// Token: 0x0600DD21 RID: 56609 RVA: 0x004EE7BF File Offset: 0x004EC9BF
		public static IEnumerable<SaveDataManagedPath> GetManagedPathsFromBaseAndSubPaths(SaveDataManagedPath path, string basePath, IEnumerable<string> subPaths)
		{
			foreach (string text in subPaths)
			{
				yield return SaveGameProviderHelper.GetManagedPathFromBaseAndSubPath(path, basePath, text);
			}
			IEnumerator<string> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x0600DD22 RID: 56610 RVA: 0x004EE7E0 File Offset: 0x004EC9E0
		public static SaveDataManagedPath GetManagedPathFromBaseAndSubPath(SaveDataManagedPath path, string basePath, string subPath)
		{
			ReadOnlySpan<char> readOnlySpan = subPath.AsSpan(basePath.Length).TrimStart("\\/");
			return path.GetChildPath(readOnlySpan);
		}
	}
}
