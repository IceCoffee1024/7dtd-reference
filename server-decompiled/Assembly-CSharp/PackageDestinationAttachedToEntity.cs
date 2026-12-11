using System;

// Token: 0x0200088F RID: 2191
public class PackageDestinationAttachedToEntity : IPackageDestinationFilter
{
	// Token: 0x06003F40 RID: 16192 RVA: 0x0018FB09 File Offset: 0x0018DD09
	public bool Exclude(ClientInfo _cInfo)
	{
		return !_cInfo.bAttachedToEntity;
	}
}
