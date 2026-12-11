using System;
using UnityEngine;

namespace MapRendering
{
	// Token: 0x02001B1B RID: 6939
	public static class Constants
	{
		// Token: 0x17001A65 RID: 6757
		// (get) Token: 0x0600D0DD RID: 53469 RVA: 0x004B8E75 File Offset: 0x004B7075
		public static int MAP_BLOCK_TO_CHUNK_DIV
		{
			get
			{
				return Constants.MapBlockSize / 16;
			}
		}

		// Token: 0x17001A66 RID: 6758
		// (get) Token: 0x0600D0DE RID: 53470 RVA: 0x00229FD5 File Offset: 0x002281D5
		public static int MAP_REGION_TO_CHUNK_DIV
		{
			get
			{
				return 32;
			}
		}

		// Token: 0x04009E25 RID: 40485
		public static readonly TextureFormat DefaultTextureFormat = TextureFormat.ARGB32;

		// Token: 0x04009E26 RID: 40486
		public static int MapBlockSize = 128;

		// Token: 0x04009E27 RID: 40487
		public const int MapChunkSize = 16;

		// Token: 0x04009E28 RID: 40488
		public const int MapRegionSize = 512;

		// Token: 0x04009E29 RID: 40489
		public static int Zoomlevels = 5;

		// Token: 0x04009E2A RID: 40490
		public static string MapDirectory = string.Empty;
	}
}
