using System;

// Token: 0x0200088E RID: 2190
public class PackageDestinationAllButEntityID : IPackageDestinationFilter
{
	// Token: 0x06003F3D RID: 16189 RVA: 0x0018FAE0 File Offset: 0x0018DCE0
	public PackageDestinationAllButEntityID(int _excludedEntityId)
	{
		this.entityId = _excludedEntityId;
	}

	// Token: 0x06003F3E RID: 16190 RVA: 0x0018FAEF File Offset: 0x0018DCEF
	public bool Exclude(ClientInfo _cInfo)
	{
		return !_cInfo.bAttachedToEntity || _cInfo.entityId == this.entityId;
	}

	// Token: 0x0400335C RID: 13148
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityId;
}
