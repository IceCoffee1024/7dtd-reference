using System;
using UnityEngine.Scripting;

// Token: 0x02000810 RID: 2064
[Preserve]
public class NetPackageItemReload : NetPackage
{
	// Token: 0x06003CA4 RID: 15524 RVA: 0x00184480 File Offset: 0x00182680
	public NetPackageItemReload Setup(int _entityId)
	{
		this.entityId = _entityId;
		return this;
	}

	// Token: 0x06003CA5 RID: 15525 RVA: 0x0018448A File Offset: 0x0018268A
	public override void read(PooledBinaryReader _br)
	{
		this.entityId = _br.ReadInt32();
	}

	// Token: 0x06003CA6 RID: 15526 RVA: 0x00184498 File Offset: 0x00182698
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.entityId);
	}

	// Token: 0x06003CA7 RID: 15527 RVA: 0x001844AD File Offset: 0x001826AD
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (!_world.IsRemote())
		{
			_world.GetGameManager().ItemReloadServer(this.entityId);
			return;
		}
		_world.GetGameManager().ItemReloadClient(this.entityId);
	}

	// Token: 0x0400314E RID: 12622
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityId;
}
