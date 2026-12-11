using System;
using UnityEngine.Scripting;

// Token: 0x020007C6 RID: 1990
[Preserve]
public class NetPackageChunkRemove : NetPackage
{
	// Token: 0x1700063C RID: 1596
	// (get) Token: 0x06003B1F RID: 15135 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override int Channel
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x06003B20 RID: 15136 RVA: 0x0017E9A2 File Offset: 0x0017CBA2
	public NetPackageChunkRemove Setup(long _chunkKey)
	{
		this.chunkKey = _chunkKey;
		return this;
	}

	// Token: 0x06003B21 RID: 15137 RVA: 0x0017E9AC File Offset: 0x0017CBAC
	public override void read(PooledBinaryReader _reader)
	{
		this.chunkKey = _reader.ReadInt64();
	}

	// Token: 0x06003B22 RID: 15138 RVA: 0x0017E9BA File Offset: 0x0017CBBA
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.chunkKey);
	}

	// Token: 0x06003B23 RID: 15139 RVA: 0x0017E9CF File Offset: 0x0017CBCF
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		_callbacks.RemoveChunk(this.chunkKey);
	}

	// Token: 0x1700063D RID: 1597
	// (get) Token: 0x06003B24 RID: 15140 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x0400302B RID: 12331
	[PublicizedFrom(EAccessModifier.Private)]
	public long chunkKey;
}
