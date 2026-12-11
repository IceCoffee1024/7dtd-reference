using System;

// Token: 0x02000BC1 RID: 3009
public static class RegionFilePlatform
{
	// Token: 0x06005A7C RID: 23164 RVA: 0x0022EFA0 File Offset: 0x0022D1A0
	public static IRegionFilePlatformFactory CreateFactory()
	{
		return new RegionFileFactorySectorBased();
	}
}
