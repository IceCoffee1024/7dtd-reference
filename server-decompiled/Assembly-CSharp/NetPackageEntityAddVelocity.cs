using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020007E6 RID: 2022
[Preserve]
public class NetPackageEntityAddVelocity : NetPackage
{
	// Token: 0x06003BC6 RID: 15302 RVA: 0x00180C4F File Offset: 0x0017EE4F
	public NetPackageEntityAddVelocity Setup(int _entityId, Vector3 _addVelocity)
	{
		this.entityId = _entityId;
		this.addVelocity = _addVelocity;
		return this;
	}

	// Token: 0x06003BC7 RID: 15303 RVA: 0x00180C60 File Offset: 0x0017EE60
	public override void read(PooledBinaryReader _br)
	{
		this.entityId = _br.ReadInt32();
		this.addVelocity = StreamUtils.ReadVector3(_br);
	}

	// Token: 0x06003BC8 RID: 15304 RVA: 0x00180C7A File Offset: 0x0017EE7A
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.entityId);
		StreamUtils.Write(_bw, this.addVelocity);
	}

	// Token: 0x06003BC9 RID: 15305 RVA: 0x00180C9B File Offset: 0x0017EE9B
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		_world.GetGameManager().AddVelocityToEntityServer(this.entityId, this.addVelocity);
	}

	// Token: 0x17000658 RID: 1624
	// (get) Token: 0x06003BCA RID: 15306 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x040030A0 RID: 12448
	public int entityId;

	// Token: 0x040030A1 RID: 12449
	public Vector3 addVelocity;
}
