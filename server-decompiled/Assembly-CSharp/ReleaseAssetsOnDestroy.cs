using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020014C7 RID: 5319
public class ReleaseAssetsOnDestroy : MonoBehaviour
{
	// Token: 0x0600A67A RID: 42618 RVA: 0x003E1522 File Offset: 0x003DF722
	public void AddAssetHandle(LoadManager.IAssetHandle handle)
	{
		this.assetHandles.Add(handle);
	}

	// Token: 0x0600A67B RID: 42619 RVA: 0x003E1530 File Offset: 0x003DF730
	public void CopyTo(ReleaseAssetsOnDestroy other)
	{
		foreach (LoadManager.IAssetHandle assetHandle in other.assetHandles)
		{
			this.assetHandles.Add(assetHandle.Copy());
		}
	}

	// Token: 0x0600A67C RID: 42620 RVA: 0x003E1590 File Offset: 0x003DF790
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDestroy()
	{
		foreach (LoadManager.IAssetHandle assetHandle in this.assetHandles)
		{
			assetHandle.Release();
		}
		this.assetHandles.Clear();
	}

	// Token: 0x04007BFB RID: 31739
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public List<LoadManager.IAssetHandle> assetHandles = new List<LoadManager.IAssetHandle>();
}
