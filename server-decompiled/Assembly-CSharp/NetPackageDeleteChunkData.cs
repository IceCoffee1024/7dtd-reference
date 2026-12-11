using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020007D4 RID: 2004
[Preserve]
public class NetPackageDeleteChunkData : NetPackage
{
	// Token: 0x06003B73 RID: 15219 RVA: 0x0017FE48 File Offset: 0x0017E048
	public NetPackageDeleteChunkData Setup(ICollection<long> _chunkKeys)
	{
		this.chunkKeys.Clear();
		this.chunkKeys.AddRange(_chunkKeys);
		this.length = 4 + 8 * this.chunkKeys.Count;
		return this;
	}

	// Token: 0x06003B74 RID: 15220 RVA: 0x0017FE78 File Offset: 0x0017E078
	public override void read(PooledBinaryReader _br)
	{
		int num = _br.ReadInt32();
		this.chunkKeys = new List<long>();
		for (int i = 0; i < num; i++)
		{
			this.chunkKeys.Add(_br.ReadInt64());
		}
	}

	// Token: 0x06003B75 RID: 15221 RVA: 0x0017FEB4 File Offset: 0x0017E0B4
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.chunkKeys.Count);
		for (int i = 0; i < this.chunkKeys.Count; i++)
		{
			_bw.Write(this.chunkKeys[i]);
		}
	}

	// Token: 0x06003B76 RID: 15222 RVA: 0x0017FF04 File Offset: 0x0017E104
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		DynamicMeshUnity.DeleteDynamicMeshData(this.chunkKeys);
		WaterSimulationNative instance = WaterSimulationNative.Instance;
		if (instance != null)
		{
			WaterSimulationApplyChanges changeApplier = instance.changeApplier;
			if (changeApplier != null)
			{
				changeApplier.DiscardChangesForChunks(this.chunkKeys);
			}
		}
		MultiBlockManager.Instance.CullChunklessDataOnClient(this.chunkKeys);
	}

	// Token: 0x1700064B RID: 1611
	// (get) Token: 0x06003B77 RID: 15223 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x04003069 RID: 12393
	public List<long> chunkKeys = new List<long>();

	// Token: 0x0400306A RID: 12394
	[PublicizedFrom(EAccessModifier.Private)]
	public int length;
}
