using System;
using UnityEngine;

// Token: 0x020003F3 RID: 1011
public class EModelInstanceAssets
{
	// Token: 0x1700039D RID: 925
	// (get) Token: 0x06001E8B RID: 7819 RVA: 0x000B9A91 File Offset: 0x000B7C91
	// (set) Token: 0x06001E8C RID: 7820 RVA: 0x000B9A99 File Offset: 0x000B7C99
	public Transform Mesh
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700039E RID: 926
	// (get) Token: 0x06001E8D RID: 7821 RVA: 0x000B9AA2 File Offset: 0x000B7CA2
	// (set) Token: 0x06001E8E RID: 7822 RVA: 0x000B9AAA File Offset: 0x000B7CAA
	public Material AltMaterial
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700039F RID: 927
	// (get) Token: 0x06001E8F RID: 7823 RVA: 0x000B9AB3 File Offset: 0x000B7CB3
	public bool IsLoadComplete
	{
		get
		{
			LoadManager.AssetRequestTask<GameObject> assetRequestTask = this.meshHandle;
			if (assetRequestTask == null || assetRequestTask.IsDone)
			{
				LoadManager.AssetRequestTask<Material> assetRequestTask2 = this.altMaterialHandle;
				return assetRequestTask2 == null || assetRequestTask2.IsDone;
			}
			return false;
		}
	}

	// Token: 0x170003A0 RID: 928
	// (get) Token: 0x06001E90 RID: 7824 RVA: 0x000B9ADC File Offset: 0x000B7CDC
	public bool IsLoadSuccessful
	{
		get
		{
			return this.IsLoadComplete && (this.meshHandle == null || !(this.Mesh == null));
		}
	}

	// Token: 0x06001E91 RID: 7825 RVA: 0x000B9B04 File Offset: 0x000B7D04
	public void Load(bool _loadSync, EntityCreationData _ecd, EntityClass _ec)
	{
		if (!string.IsNullOrEmpty(_ec.meshPath))
		{
			this.meshHandle = LoadManager.LoadAsset<GameObject>(_ec.meshPath, delegate(GameObject mesh)
			{
				this.OnMeshLoaded(mesh, _ec.meshPath, _ec.entityClassName);
			}, null, false, _loadSync, false);
		}
		if (_ec.AltMatNames != null)
		{
			GameRandom gameRandom = GameRandomManager.Instance.CreateGameRandom(_ecd.id);
			int num = gameRandom.RandomRange(_ec.AltMatNames.Length + 1) - 1;
			GameRandomManager.Instance.FreeGameRandom(gameRandom);
			if (num >= 0)
			{
				string assetPath = _ec.AltMatNames[num];
				this.altMaterialHandle = LoadManager.LoadAsset<Material>(assetPath, delegate(Material mat)
				{
					this.OnAltMaterialLoaded(mat, assetPath, _ec.entityClassName);
				}, null, false, _loadSync, false);
			}
		}
	}

	// Token: 0x06001E92 RID: 7826 RVA: 0x000B9BE8 File Offset: 0x000B7DE8
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnMeshLoaded(GameObject mesh, string assetPath, string entityClassName)
	{
		if (mesh == null)
		{
			Log.Error(string.Concat(new string[] { "Could not load mesh '", assetPath, "' for entity_class '", entityClassName, "'" }));
			return;
		}
		this.Mesh = mesh.transform;
	}

	// Token: 0x06001E93 RID: 7827 RVA: 0x000B9C3C File Offset: 0x000B7E3C
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnAltMaterialLoaded(Material material, string assetPath, string entityClassName)
	{
		if (material == null)
		{
			Log.Error(string.Concat(new string[] { "Could not load alt material '", assetPath, "' for entity_class '", entityClassName, "'" }));
			return;
		}
		this.AltMaterial = material;
	}

	// Token: 0x06001E94 RID: 7828 RVA: 0x000B9C8C File Offset: 0x000B7E8C
	public void WaitForComplete()
	{
		if (this.meshHandle != null && !this.meshHandle.IsDone)
		{
			this.meshHandle.WaitForComplete();
		}
		if (this.altMaterialHandle != null && !this.altMaterialHandle.IsDone)
		{
			this.altMaterialHandle.WaitForComplete();
		}
	}

	// Token: 0x06001E95 RID: 7829 RVA: 0x000B9CD9 File Offset: 0x000B7ED9
	public void Release()
	{
		LoadManager.AssetRequestTask<GameObject> assetRequestTask = this.meshHandle;
		if (assetRequestTask != null)
		{
			assetRequestTask.Release();
		}
		LoadManager.AssetRequestTask<Material> assetRequestTask2 = this.altMaterialHandle;
		if (assetRequestTask2 == null)
		{
			return;
		}
		assetRequestTask2.Release();
	}

	// Token: 0x04001480 RID: 5248
	[PublicizedFrom(EAccessModifier.Private)]
	public LoadManager.AssetRequestTask<GameObject> meshHandle;

	// Token: 0x04001481 RID: 5249
	[PublicizedFrom(EAccessModifier.Private)]
	public LoadManager.AssetRequestTask<Material> altMaterialHandle;
}
