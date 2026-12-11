using System;
using UnityEngine.Scripting;

// Token: 0x02000819 RID: 2073
[Preserve]
public class NetPackageMapPosition : NetPackage
{
	// Token: 0x1700067C RID: 1660
	// (get) Token: 0x06003CDE RID: 15582 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06003CDF RID: 15583 RVA: 0x00184F91 File Offset: 0x00183191
	public NetPackageMapPosition Setup(int _entityId, Vector2i _mapMiddlePosition)
	{
		this.entityId = _entityId;
		this.mapMiddlePosition = _mapMiddlePosition;
		return this;
	}

	// Token: 0x06003CE0 RID: 15584 RVA: 0x00184FA2 File Offset: 0x001831A2
	public override void read(PooledBinaryReader _br)
	{
		this.entityId = _br.ReadInt32();
		this.mapMiddlePosition = StreamUtils.ReadVector2i(_br);
	}

	// Token: 0x06003CE1 RID: 15585 RVA: 0x00184FBC File Offset: 0x001831BC
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.entityId);
		StreamUtils.Write(_bw, this.mapMiddlePosition);
	}

	// Token: 0x06003CE2 RID: 15586 RVA: 0x00184FE0 File Offset: 0x001831E0
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (!base.ValidEntityIdForSender(this.entityId, false))
		{
			return;
		}
		EntityPlayer entityPlayer = _world.GetEntity(this.entityId) as EntityPlayer;
		if (entityPlayer != null && entityPlayer.ChunkObserver.mapDatabase != null)
		{
			entityPlayer.ChunkObserver.mapDatabase.SetClientMapMiddlePosition(this.mapMiddlePosition);
		}
	}

	// Token: 0x0400316A RID: 12650
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityId;

	// Token: 0x0400316B RID: 12651
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2i mapMiddlePosition;
}
