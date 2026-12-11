using System;

// Token: 0x02000BB6 RID: 2998
public class RegionFileDebugUtilSectorBased : IRegionFileDebugUtil
{
	// Token: 0x06005A1E RID: 23070 RVA: 0x0022A718 File Offset: 0x00228918
	public string GetLocationString(int chunkX, int chunkZ)
	{
		int num = (int)Math.Floor((double)chunkX / 32.0);
		int num2 = (int)Math.Floor((double)chunkZ / 32.0);
		return string.Format("XZ: {0}/{1}  Region: r.{2}.{3}", new object[] { chunkX, chunkZ, num, num2 });
	}
}
