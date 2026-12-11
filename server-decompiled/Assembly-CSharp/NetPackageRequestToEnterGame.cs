using System;
using UnityEngine.Scripting;

// Token: 0x0200084D RID: 2125
[Preserve]
public class NetPackageRequestToEnterGame : NetPackage
{
	// Token: 0x17000699 RID: 1689
	// (get) Token: 0x06003DE3 RID: 15843 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06003DE4 RID: 15844 RVA: 0x000027FC File Offset: 0x000009FC
	public override void read(PooledBinaryReader _reader)
	{
	}

	// Token: 0x06003DE5 RID: 15845 RVA: 0x0017DB13 File Offset: 0x0017BD13
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
	}

	// Token: 0x06003DE6 RID: 15846 RVA: 0x0018A43D File Offset: 0x0018863D
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		ThreadManager.StartCoroutine(_callbacks.RequestToEnterGame(base.Sender));
	}
}
