using System;
using UnityEngine.Scripting;

// Token: 0x0200083F RID: 2111
[Preserve]
public class NetPackagePOIMetadataRequest : NetPackage
{
	// Token: 0x17000693 RID: 1683
	// (get) Token: 0x06003D9D RID: 15773 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06003D9E RID: 15774 RVA: 0x0012BD11 File Offset: 0x00129F11
	public NetPackagePOIMetadataRequest Setup()
	{
		return this;
	}

	// Token: 0x06003D9F RID: 15775 RVA: 0x000027FC File Offset: 0x000009FC
	public override void read(PooledBinaryReader _br)
	{
	}

	// Token: 0x06003DA0 RID: 15776 RVA: 0x0017DB13 File Offset: 0x0017BD13
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
	}

	// Token: 0x06003DA1 RID: 15777 RVA: 0x0018803B File Offset: 0x0018623B
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		GameManager.Instance.GetDynamicPrefabDecorator().SendPOIMetadataToClient(base.Sender);
	}
}
