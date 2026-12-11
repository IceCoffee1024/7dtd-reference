using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020007C5 RID: 1989
[Preserve]
public class NetPackageChunkClusterInfo : NetPackage
{
	// Token: 0x1700063B RID: 1595
	// (get) Token: 0x06003B19 RID: 15129 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003B1A RID: 15130 RVA: 0x0017E850 File Offset: 0x0017CA50
	public NetPackageChunkClusterInfo Setup(ChunkCluster _chunkCluster)
	{
		this.name = _chunkCluster.Name;
		this.cMinPos = _chunkCluster.ChunkMinPos;
		this.cMaxPos = _chunkCluster.ChunkMaxPos;
		this.bInfinite = !_chunkCluster.IsFixedSize;
		this.pos = _chunkCluster.Position;
		return this;
	}

	// Token: 0x06003B1B RID: 15131 RVA: 0x0017E8A0 File Offset: 0x0017CAA0
	public override void read(PooledBinaryReader _br)
	{
		this.name = _br.ReadString();
		this.cMinPos = new Vector2i(_br.ReadInt32(), _br.ReadInt32());
		this.cMaxPos = new Vector2i(_br.ReadInt32(), _br.ReadInt32());
		this.bInfinite = _br.ReadBoolean();
		this.pos = StreamUtils.ReadVector3(_br);
	}

	// Token: 0x06003B1C RID: 15132 RVA: 0x0017E900 File Offset: 0x0017CB00
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.name);
		_bw.Write(this.cMinPos.x);
		_bw.Write(this.cMinPos.y);
		_bw.Write(this.cMaxPos.x);
		_bw.Write(this.cMaxPos.y);
		_bw.Write(this.bInfinite);
		StreamUtils.Write(_bw, this.pos);
	}

	// Token: 0x06003B1D RID: 15133 RVA: 0x0017E97C File Offset: 0x0017CB7C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		_callbacks.ChunkClusterInfo(this.name, this.bInfinite, this.cMinPos, this.cMaxPos, this.pos);
	}

	// Token: 0x04003026 RID: 12326
	[PublicizedFrom(EAccessModifier.Private)]
	public string name;

	// Token: 0x04003027 RID: 12327
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2i cMinPos;

	// Token: 0x04003028 RID: 12328
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2i cMaxPos;

	// Token: 0x04003029 RID: 12329
	[PublicizedFrom(EAccessModifier.Private)]
	public bool bInfinite;

	// Token: 0x0400302A RID: 12330
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 pos;
}
