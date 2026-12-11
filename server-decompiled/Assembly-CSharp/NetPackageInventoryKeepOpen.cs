using System;
using UnityEngine.Scripting;

// Token: 0x0200080D RID: 2061
[Preserve]
public class NetPackageInventoryKeepOpen : NetPackage
{
	// Token: 0x1700066F RID: 1647
	// (get) Token: 0x06003C94 RID: 15508 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06003C95 RID: 15509 RVA: 0x0012BD11 File Offset: 0x00129F11
	public NetPackageInventoryKeepOpen Setup()
	{
		return this;
	}

	// Token: 0x06003C96 RID: 15510 RVA: 0x000027FC File Offset: 0x000009FC
	public override void read(PooledBinaryReader _br)
	{
	}

	// Token: 0x06003C97 RID: 15511 RVA: 0x001840F8 File Offset: 0x001822F8
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		LockManager.Instance.ProcessKeepOpen(base.Sender.entityId);
	}
}
