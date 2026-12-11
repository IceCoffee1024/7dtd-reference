using System;
using UnityEngine.Scripting;

// Token: 0x02000862 RID: 2146
[Preserve]
public class NetPackageSleeperPassiveChange : NetPackageEntityTargeted
{
	// Token: 0x170006A0 RID: 1696
	// (get) Token: 0x06003E49 RID: 15945 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003E4A RID: 15946 RVA: 0x0018BB6B File Offset: 0x00189D6B
	public new NetPackageSleeperPassiveChange Setup(int targetId)
	{
		base.Setup(targetId);
		return this;
	}

	// Token: 0x06003E4B RID: 15947 RVA: 0x0018BB78 File Offset: 0x00189D78
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null || !_world.IsRemote())
		{
			return;
		}
		EntityAlive entityAlive = _world.GetEntity(this.entityId) as EntityAlive;
		if (entityAlive == null)
		{
			return;
		}
		entityAlive.IsSleeperPassive = false;
	}
}
