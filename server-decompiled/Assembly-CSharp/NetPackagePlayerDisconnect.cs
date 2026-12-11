using System;
using UnityEngine.Scripting;

// Token: 0x0200082E RID: 2094
[Preserve]
public class NetPackagePlayerDisconnect : NetPackagePlayerData
{
	// Token: 0x17000688 RID: 1672
	// (get) Token: 0x06003D42 RID: 15682 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06003D43 RID: 15683 RVA: 0x00186DE7 File Offset: 0x00184FE7
	public new NetPackagePlayerDisconnect Setup(EntityPlayer _player)
	{
		base.Setup(_player);
		return this;
	}

	// Token: 0x06003D44 RID: 15684 RVA: 0x00186DF2 File Offset: 0x00184FF2
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		base.ProcessPackage(_world, _callbacks);
		_callbacks.PlayerDisconnected(base.Sender);
	}
}
