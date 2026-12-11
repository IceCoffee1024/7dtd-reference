using System;

// Token: 0x02000890 RID: 2192
public class PackageDestinationInRangeOf : IPackageDestinationFilter
{
	// Token: 0x06003F41 RID: 16193 RVA: 0x0018FB14 File Offset: 0x0018DD14
	public PackageDestinationInRangeOf(int _entityId, int _range)
	{
		this.entityId = _entityId;
		this.range = _range;
	}

	// Token: 0x06003F42 RID: 16194 RVA: 0x0018FB2A File Offset: 0x0018DD2A
	public bool Exclude(ClientInfo _cInfo)
	{
		return !GameManager.Instance.World.IsEntityInRange(this.entityId, _cInfo.entityId, this.range);
	}

	// Token: 0x0400335D RID: 13149
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityId;

	// Token: 0x0400335E RID: 13150
	[PublicizedFrom(EAccessModifier.Private)]
	public int range;
}
