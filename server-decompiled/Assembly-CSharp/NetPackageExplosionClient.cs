using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000802 RID: 2050
[Preserve]
public class NetPackageExplosionClient : NetPackage
{
	// Token: 0x06003C55 RID: 15445 RVA: 0x00182D78 File Offset: 0x00180F78
	public NetPackageExplosionClient Setup(Vector3 _center, Quaternion _rotation, int _expType, int _blastPower, float _blastRadius, float _blockDamage, int _entityId, List<BlockChangeInfo> _explosionChanges)
	{
		this.center = _center;
		this.rotation = _rotation;
		this.expType = _expType;
		this.blastPower = _blastPower;
		this.blastRadius = (int)_blastRadius;
		this.blockDamage = (int)_blockDamage;
		this.entityId = _entityId;
		this.explosionChanges.Clear();
		this.explosionChanges.AddRange(_explosionChanges);
		return this;
	}

	// Token: 0x06003C56 RID: 15446 RVA: 0x00182DD8 File Offset: 0x00180FD8
	public override void read(PooledBinaryReader _br)
	{
		this.center = StreamUtils.ReadVector3(_br);
		this.rotation = StreamUtils.ReadQuaterion(_br);
		this.expType = (int)_br.ReadInt16();
		this.blastPower = (int)_br.ReadInt16();
		this.blastRadius = (int)_br.ReadInt16();
		this.blockDamage = (int)_br.ReadInt16();
		this.entityId = _br.ReadInt32();
		int num = (int)_br.ReadUInt16();
		this.explosionChanges.Clear();
		for (int i = 0; i < num; i++)
		{
			BlockChangeInfo blockChangeInfo = new BlockChangeInfo();
			blockChangeInfo.Read(_br);
			this.explosionChanges.Add(blockChangeInfo);
		}
	}

	// Token: 0x06003C57 RID: 15447 RVA: 0x00182E70 File Offset: 0x00181070
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		StreamUtils.Write(_bw, this.center);
		StreamUtils.Write(_bw, this.rotation);
		_bw.Write((short)this.expType);
		_bw.Write((ushort)this.blastPower);
		_bw.Write((ushort)this.blastRadius);
		_bw.Write((ushort)this.blockDamage);
		_bw.Write(this.entityId);
		_bw.Write((ushort)this.explosionChanges.Count);
		for (int i = 0; i < this.explosionChanges.Count; i++)
		{
			this.explosionChanges[i].Write(_bw);
		}
	}

	// Token: 0x06003C58 RID: 15448 RVA: 0x00182F18 File Offset: 0x00181118
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		_world.GetGameManager().ExplosionClient(this.center, this.rotation, this.expType, this.blastPower, (float)this.blastRadius, (float)this.blockDamage, this.entityId, this.explosionChanges);
	}

	// Token: 0x17000666 RID: 1638
	// (get) Token: 0x06003C59 RID: 15449 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x040030FC RID: 12540
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 center;

	// Token: 0x040030FD RID: 12541
	[PublicizedFrom(EAccessModifier.Private)]
	public Quaternion rotation;

	// Token: 0x040030FE RID: 12542
	[PublicizedFrom(EAccessModifier.Private)]
	public List<BlockChangeInfo> explosionChanges = new List<BlockChangeInfo>();

	// Token: 0x040030FF RID: 12543
	[PublicizedFrom(EAccessModifier.Private)]
	public int expType;

	// Token: 0x04003100 RID: 12544
	[PublicizedFrom(EAccessModifier.Private)]
	public int blastPower;

	// Token: 0x04003101 RID: 12545
	[PublicizedFrom(EAccessModifier.Private)]
	public int blastRadius;

	// Token: 0x04003102 RID: 12546
	[PublicizedFrom(EAccessModifier.Private)]
	public int blockDamage;

	// Token: 0x04003103 RID: 12547
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityId;
}
