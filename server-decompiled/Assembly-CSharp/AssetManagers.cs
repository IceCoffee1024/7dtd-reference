using System;
using AssetManagement;

// Token: 0x020000AE RID: 174
public static class AssetManagers
{
	// Token: 0x06000350 RID: 848 RVA: 0x000185C8 File Offset: 0x000167C8
	public static void Initialize(AssetLoaderManager managerOfManagers)
	{
		AssetManagerLifetimed assetManagerLifetimed = new AssetManagerLifetimed(0, 5.0, int.MaxValue);
		managerOfManagers.Add(assetManagerLifetimed);
		AssetManagers.Items = assetManagerLifetimed;
	}

	// Token: 0x040003C8 RID: 968
	public static IAssetManager Items;
}
