using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x0200083A RID: 2106
[Preserve]
public class NetPackagePlayerSetBackpackPosition : NetPackage
{
	// Token: 0x06003D81 RID: 15745 RVA: 0x001879EA File Offset: 0x00185BEA
	public NetPackagePlayerSetBackpackPosition Setup(int _playerId, List<Vector3i> _positions)
	{
		this.playerId = _playerId;
		this.positions = _positions;
		return this;
	}

	// Token: 0x06003D82 RID: 15746 RVA: 0x001879FC File Offset: 0x00185BFC
	public override void read(PooledBinaryReader _br)
	{
		this.playerId = _br.ReadInt32();
		int num = (int)_br.ReadByte();
		this.positions = new List<Vector3i>();
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				this.positions.Add(StreamUtils.ReadVector3i(_br));
			}
		}
	}

	// Token: 0x06003D83 RID: 15747 RVA: 0x00187A48 File Offset: 0x00185C48
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.playerId);
		if (this.positions == null)
		{
			_bw.Write(0);
			return;
		}
		_bw.Write((byte)this.positions.Count);
		for (int i = 0; i < this.positions.Count; i++)
		{
			StreamUtils.Write(_bw, this.positions[i]);
		}
	}

	// Token: 0x06003D84 RID: 15748 RVA: 0x00187AB4 File Offset: 0x00185CB4
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (GameManager.Instance.World == null)
		{
			return;
		}
		EntityPlayerLocal entityPlayerLocal = GameManager.Instance.World.GetEntity(this.playerId) as EntityPlayerLocal;
		if (entityPlayerLocal != null)
		{
			entityPlayerLocal.SetDroppedBackpackPositions(this.positions);
		}
	}

	// Token: 0x17000691 RID: 1681
	// (get) Token: 0x06003D85 RID: 15749 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x040031F1 RID: 12785
	[PublicizedFrom(EAccessModifier.Private)]
	public int playerId;

	// Token: 0x040031F2 RID: 12786
	[PublicizedFrom(EAccessModifier.Private)]
	public List<Vector3i> positions;
}
