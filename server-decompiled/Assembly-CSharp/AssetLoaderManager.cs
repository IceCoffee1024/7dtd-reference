using System;
using System.Collections.Generic;
using AssetManagement;

// Token: 0x020000AF RID: 175
public class AssetLoaderManager
{
	// Token: 0x06000351 RID: 849 RVA: 0x000185F7 File Offset: 0x000167F7
	public void Add(AssetManagerLifetimed manager)
	{
		this.managersToUpdate.Add(manager);
		this.managersToCleanup.Add(manager);
	}

	// Token: 0x06000352 RID: 850 RVA: 0x00018611 File Offset: 0x00016811
	public void Add(AssetManager manager)
	{
		this.managersToCleanup.Add(manager);
	}

	// Token: 0x06000353 RID: 851 RVA: 0x00018620 File Offset: 0x00016820
	public void Update()
	{
		foreach (AssetManagerLifetimed assetManagerLifetimed in this.managersToUpdate)
		{
			assetManagerLifetimed.Update();
		}
	}

	// Token: 0x06000354 RID: 852 RVA: 0x00018670 File Offset: 0x00016870
	public void Cleanup()
	{
		foreach (AssetManager assetManager in this.managersToCleanup)
		{
			assetManager.Cleanup();
		}
		this.managersToCleanup.Clear();
		this.managersToUpdate.Clear();
	}

	// Token: 0x040003C9 RID: 969
	[PublicizedFrom(EAccessModifier.Private)]
	public List<AssetManager> managersToCleanup = new List<AssetManager>();

	// Token: 0x040003CA RID: 970
	[PublicizedFrom(EAccessModifier.Private)]
	public List<AssetManagerLifetimed> managersToUpdate = new List<AssetManagerLifetimed>();
}
