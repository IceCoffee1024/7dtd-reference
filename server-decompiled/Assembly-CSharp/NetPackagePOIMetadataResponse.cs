using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000840 RID: 2112
[Preserve]
public class NetPackagePOIMetadataResponse : NetPackage
{
	// Token: 0x17000694 RID: 1684
	// (get) Token: 0x06003DA3 RID: 15779 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x17000695 RID: 1685
	// (get) Token: 0x06003DA4 RID: 15780 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool Compress
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003DA5 RID: 15781 RVA: 0x00188054 File Offset: 0x00186254
	public NetPackagePOIMetadataResponse Setup(List<PrefabInstance> _pois)
	{
		this.metadatas = new List<PrefabInstance.POIMetadata>(_pois.Count);
		for (int i = 0; i < _pois.Count; i++)
		{
			PrefabInstance prefabInstance = _pois[i];
			if (prefabInstance != null && prefabInstance.prefab != null)
			{
				PrefabInstance.POIMetadata poimetadata = prefabInstance.GetPOIMetadata();
				this.metadatas.Add(poimetadata);
			}
		}
		return this;
	}

	// Token: 0x06003DA6 RID: 15782 RVA: 0x001880AC File Offset: 0x001862AC
	public override void read(PooledBinaryReader _br)
	{
		int num = _br.ReadInt32();
		this.metadatas = new List<PrefabInstance.POIMetadata>(num);
		for (int i = 0; i < num; i++)
		{
			this.metadatas.Add(new PrefabInstance.POIMetadata(_br));
		}
	}

	// Token: 0x06003DA7 RID: 15783 RVA: 0x001880EC File Offset: 0x001862EC
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		int count = this.metadatas.Count;
		_bw.Write(count);
		for (int i = 0; i < count; i++)
		{
			this.metadatas[i].Write(_bw);
		}
	}

	// Token: 0x06003DA8 RID: 15784 RVA: 0x00188131 File Offset: 0x00186331
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		GameManager.Instance.GetDynamicPrefabDecorator().ProcessPOIMetadataReceived(this.metadatas);
	}

	// Token: 0x040031FF RID: 12799
	[PublicizedFrom(EAccessModifier.Private)]
	public List<PrefabInstance.POIMetadata> metadatas;
}
