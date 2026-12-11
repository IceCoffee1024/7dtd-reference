using System;
using UnityEngine.Scripting;

// Token: 0x020007F0 RID: 2032
[Preserve]
public class NetPackageEntityPrimeDetonator : NetPackage
{
	// Token: 0x1700065D RID: 1629
	// (get) Token: 0x06003BFD RID: 15357 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003BFE RID: 15358 RVA: 0x001819FC File Offset: 0x0017FBFC
	public NetPackageEntityPrimeDetonator Setup(EntityZombieCop entity)
	{
		this.id = entity.entityId;
		return this;
	}

	// Token: 0x06003BFF RID: 15359 RVA: 0x00181A0B File Offset: 0x0017FC0B
	public override void read(PooledBinaryReader _br)
	{
		this.id = _br.ReadInt32();
	}

	// Token: 0x06003C00 RID: 15360 RVA: 0x00181A19 File Offset: 0x0017FC19
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.id);
	}

	// Token: 0x06003C01 RID: 15361 RVA: 0x00181A30 File Offset: 0x0017FC30
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityZombieCop entityZombieCop = _world.GetEntity(this.id) as EntityZombieCop;
		if (entityZombieCop == null)
		{
			Log.Out("Discarding " + base.GetType().Name);
			return;
		}
		entityZombieCop.PrimeDetonator();
	}

	// Token: 0x040030C8 RID: 12488
	[PublicizedFrom(EAccessModifier.Private)]
	public int id;
}
