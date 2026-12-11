using System;
using UnityEngine;

// Token: 0x020004BF RID: 1215
public class EntityInstanceAssets
{
	// Token: 0x1700043B RID: 1083
	// (get) Token: 0x06002652 RID: 9810 RVA: 0x000EA969 File Offset: 0x000E8B69
	// (set) Token: 0x06002653 RID: 9811 RVA: 0x000EA971 File Offset: 0x000E8B71
	public Transform PrefabT
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700043C RID: 1084
	// (get) Token: 0x06002654 RID: 9812 RVA: 0x000EA97A File Offset: 0x000E8B7A
	public bool IsLoadComplete
	{
		get
		{
			return this.prefabHandle.IsDone;
		}
	}

	// Token: 0x1700043D RID: 1085
	// (get) Token: 0x06002655 RID: 9813 RVA: 0x000EA987 File Offset: 0x000E8B87
	public bool IsLoadSuccessful
	{
		get
		{
			return this.IsLoadComplete && !(this.PrefabT == null);
		}
	}

	// Token: 0x06002656 RID: 9814 RVA: 0x000EA9A4 File Offset: 0x000E8BA4
	public void Load(bool _loadSync, EntityClass _ec, bool isLocalPlayer)
	{
		if (isLocalPlayer)
		{
			this.prefabHandle = LoadManager.LoadAsset<GameObject>("Prefabs/prefabEntityPlayerLocal", null, null, false, true, false);
			this.PrefabT = this.prefabHandle.Asset.transform;
			return;
		}
		this.prefabHandle = LoadManager.LoadAsset<GameObject>(_ec.prefabPath, new Action<GameObject>(this.OnPrefabLoaded), null, false, _loadSync, false);
	}

	// Token: 0x06002657 RID: 9815 RVA: 0x000EAA01 File Offset: 0x000E8C01
	public void OnPrefabLoaded(GameObject prefab)
	{
		this.PrefabT = prefab.transform;
	}

	// Token: 0x06002658 RID: 9816 RVA: 0x000EAA0F File Offset: 0x000E8C0F
	public void WaitForComplete()
	{
		if (!this.prefabHandle.IsDone)
		{
			this.prefabHandle.WaitForComplete();
		}
	}

	// Token: 0x06002659 RID: 9817 RVA: 0x000EAA29 File Offset: 0x000E8C29
	public void Release()
	{
		LoadManager.AssetRequestTask<GameObject> assetRequestTask = this.prefabHandle;
		if (assetRequestTask == null)
		{
			return;
		}
		assetRequestTask.Release();
	}

	// Token: 0x04001C8B RID: 7307
	[PublicizedFrom(EAccessModifier.Private)]
	public LoadManager.AssetRequestTask<GameObject> prefabHandle;
}
