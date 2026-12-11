using System;
using UnityEngine.Scripting;

// Token: 0x0200085B RID: 2139
[Preserve]
public class NetPackageSignDataRequest : NetPackage
{
	// Token: 0x1700069D RID: 1693
	// (get) Token: 0x06003E28 RID: 15912 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06003E29 RID: 15913 RVA: 0x000027FC File Offset: 0x000009FC
	public override void read(PooledBinaryReader _reader)
	{
	}

	// Token: 0x06003E2A RID: 15914 RVA: 0x0017DB13 File Offset: 0x0017BD13
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
	}

	// Token: 0x06003E2B RID: 15915 RVA: 0x0018B4C3 File Offset: 0x001896C3
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		SignDataManager.Instance.SendSignDataToClient(base.Sender);
	}
}
