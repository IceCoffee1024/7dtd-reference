using System;
using UnityEngine.Scripting;

// Token: 0x020007EA RID: 2026
[Preserve]
public class NetPackageEntityCollect : NetPackage
{
	// Token: 0x06003BDF RID: 15327 RVA: 0x00181103 File Offset: 0x0017F303
	public NetPackageEntityCollect Setup(int _entityId, int _playerId)
	{
		this.entityId = _entityId;
		this.playerId = _playerId;
		return this;
	}

	// Token: 0x06003BE0 RID: 15328 RVA: 0x00181114 File Offset: 0x0017F314
	public override void read(PooledBinaryReader _br)
	{
		this.entityId = _br.ReadInt32();
		this.playerId = _br.ReadInt32();
	}

	// Token: 0x06003BE1 RID: 15329 RVA: 0x0018112E File Offset: 0x0017F32E
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.entityId);
		_bw.Write(this.playerId);
	}

	// Token: 0x06003BE2 RID: 15330 RVA: 0x00181150 File Offset: 0x0017F350
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (!base.ValidEntityIdForSender(this.playerId, false))
		{
			return;
		}
		Entity entity = _world.GetEntity(this.entityId);
		if (entity == null)
		{
			return;
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageEntityCollect>().Setup(this.entityId, this.playerId), false, this.playerId, -1, -1, null, 192, false);
			entity.OnCollectServer(this.playerId);
			return;
		}
		entity.OnCollectLocal(this.playerId);
	}

	// Token: 0x040030B0 RID: 12464
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityId;

	// Token: 0x040030B1 RID: 12465
	[PublicizedFrom(EAccessModifier.Private)]
	public int playerId;
}
