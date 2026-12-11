using System;
using UnityEngine.Scripting;

// Token: 0x020007C7 RID: 1991
[Preserve]
public class NetPackageChunkRemoveAll : NetPackage
{
	// Token: 0x1700063E RID: 1598
	// (get) Token: 0x06003B26 RID: 15142 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override int Channel
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x06003B27 RID: 15143 RVA: 0x000027FC File Offset: 0x000009FC
	public override void read(PooledBinaryReader _reader)
	{
	}

	// Token: 0x06003B28 RID: 15144 RVA: 0x0017DB13 File Offset: 0x0017BD13
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
	}

	// Token: 0x06003B29 RID: 15145 RVA: 0x0017E9E1 File Offset: 0x0017CBE1
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		GameManager.Instance.World.m_ChunkManager.RemoveAllChunks();
	}

	// Token: 0x1700063F RID: 1599
	// (get) Token: 0x06003B2A RID: 15146 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}
}
