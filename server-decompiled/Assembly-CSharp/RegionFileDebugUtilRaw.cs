using System;

// Token: 0x02000BB7 RID: 2999
public class RegionFileDebugUtilRaw : IRegionFileDebugUtil
{
	// Token: 0x06005A20 RID: 23072 RVA: 0x0022A780 File Offset: 0x00228980
	public string GetLocationString(int chunkX, int chunkZ)
	{
		int num = (int)Math.Floor((double)chunkX / 8.0);
		int num2 = (int)Math.Floor((double)chunkZ / 8.0);
		return string.Format("XZ: {0}/{1}  Region: r.{2}.{3}", new object[] { chunkX, chunkZ, num, num2 });
	}
}
