using System;
using UnityEngine.Scripting;

// Token: 0x020007E2 RID: 2018
[Preserve]
public class NetPackageEntityAddExpServer : NetPackageEntityAddExpClient
{
	// Token: 0x17000654 RID: 1620
	// (get) Token: 0x06003BB4 RID: 15284 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06003BB5 RID: 15285 RVA: 0x00180A2C File Offset: 0x0017EC2C
	public NetPackageEntityAddExpServer Setup(int _entityId, int _experience)
	{
		base.Setup(_entityId, _experience, Progression.XPTypes.Other, null);
		return this;
	}

	// Token: 0x06003BB6 RID: 15286 RVA: 0x00180A3C File Offset: 0x0017EC3C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityPlayer entityPlayer = (EntityPlayer)_world.GetEntity(this.entityId);
		if (entityPlayer == null)
		{
			return;
		}
		if (entityPlayer.isEntityRemote)
		{
			entityPlayer.Progression.AddLevelExp(this.xp, "_xpOther", Progression.XPTypes.Other, true, true, -1, this.usedItem);
		}
	}
}
