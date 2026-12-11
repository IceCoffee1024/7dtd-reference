using System;

// Token: 0x0200088D RID: 2189
public class PackageDestinationSingleEntityID : IPackageDestinationFilter
{
	// Token: 0x06003F3B RID: 16187 RVA: 0x0018FAB4 File Offset: 0x0018DCB4
	public PackageDestinationSingleEntityID(int _entityId)
	{
		this.entityId = _entityId;
	}

	// Token: 0x06003F3C RID: 16188 RVA: 0x0018FAC3 File Offset: 0x0018DCC3
	public bool Exclude(ClientInfo _cInfo)
	{
		return !_cInfo.bAttachedToEntity || _cInfo.entityId != this.entityId;
	}

	// Token: 0x0400335B RID: 13147
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityId;
}
