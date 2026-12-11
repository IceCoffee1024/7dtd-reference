using System;
using System.Collections.Generic;

namespace MusicUtils
{
	// Token: 0x02001A86 RID: 6790
	public static class FileCleanupUtils
	{
		// Token: 0x0600CDF1 RID: 52721 RVA: 0x004B0E34 File Offset: 0x004AF034
		public static void CleanUpAllWaveFiles()
		{
			for (int i = 0; i < FileCleanupUtils.paths.Count; i++)
			{
				FileCleanupUtils.CleanUpWaveFile(FileCleanupUtils.paths[i]);
			}
		}

		// Token: 0x0600CDF2 RID: 52722 RVA: 0x004B0E66 File Offset: 0x004AF066
		public static void CleanUpWaveFile(string file)
		{
			WaveCleanUp.Create().GetComponent<WaveCleanUp>().FilePath = file;
		}

		// Token: 0x04009C6E RID: 40046
		public static List<string> paths = new List<string>();
	}
}
