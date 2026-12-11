using System;

// Token: 0x020011B6 RID: 4534
public static class BundleTags
{
	// Token: 0x17001191 RID: 4497
	// (get) Token: 0x060090D1 RID: 37073 RVA: 0x00368B04 File Offset: 0x00366D04
	public static string Tag
	{
		get
		{
			if (!PlatformOptimizations.LoadHalfResAssets)
			{
				return string.Empty;
			}
			return "_halfres";
		}
	}

	// Token: 0x04006A0E RID: 27150
	public const string TagHalfRes = "_halfres";
}
