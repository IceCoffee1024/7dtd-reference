using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020007F1 RID: 2033
[Preserve]
public class NetPackageEntityRagdoll : NetPackage
{
	// Token: 0x06003C03 RID: 15363 RVA: 0x00181A7D File Offset: 0x0017FC7D
	public NetPackageEntityRagdoll Setup(Entity _entity, byte _state)
	{
		this.entityId = _entity.entityId;
		this.flags = 4;
		this.state = _state;
		return this;
	}

	// Token: 0x06003C04 RID: 15364 RVA: 0x00181A9C File Offset: 0x0017FC9C
	public NetPackageEntityRagdoll Setup(Entity _entity, byte _mode, float _duration, EnumBodyPartHit _bodyPart, Vector3 _forceVec, Vector3 _forceWorldPos)
	{
		this.entityId = _entity.entityId;
		this.flags = 1;
		if (_mode != 0)
		{
			this.flags |= 2;
			this.mode = _mode;
		}
		this.duration = _duration;
		this.bodyPart = _bodyPart;
		this.forceVec = _forceVec;
		this.forceWorldPos = _forceWorldPos;
		this.hipPos = _entity.emodel.GetHipPosition();
		return this;
	}

	// Token: 0x06003C05 RID: 15365 RVA: 0x00181B08 File Offset: 0x0017FD08
	public override void read(PooledBinaryReader _br)
	{
		this.entityId = _br.ReadInt32();
		this.flags = _br.ReadByte();
		if ((this.flags & 1) > 0)
		{
			this.duration = _br.ReadSingle();
			this.bodyPart = (EnumBodyPartHit)_br.ReadInt16();
			this.forceVec = StreamUtils.ReadVector3(_br);
			this.forceWorldPos = StreamUtils.ReadVector3(_br);
			this.hipPos = StreamUtils.ReadVector3(_br);
		}
		this.mode = 0;
		if ((this.flags & 2) > 0)
		{
			this.mode = _br.ReadByte();
		}
		this.state = 0;
		if ((this.flags & 4) > 0)
		{
			this.state = _br.ReadByte();
		}
	}

	// Token: 0x06003C06 RID: 15366 RVA: 0x00181BB0 File Offset: 0x0017FDB0
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.entityId);
		_bw.Write(this.flags);
		if ((this.flags & 1) > 0)
		{
			_bw.Write(this.duration);
			_bw.Write((short)this.bodyPart);
			StreamUtils.Write(_bw, this.forceVec);
			StreamUtils.Write(_bw, this.forceWorldPos);
			StreamUtils.Write(_bw, this.hipPos);
		}
		if ((this.flags & 2) > 0)
		{
			_bw.Write(this.mode);
		}
		if ((this.flags & 4) > 0)
		{
			_bw.Write(this.state);
		}
	}

	// Token: 0x06003C07 RID: 15367 RVA: 0x00181C54 File Offset: 0x0017FE54
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityAlive entityAlive = _world.GetEntity(this.entityId) as EntityAlive;
		if (entityAlive == null)
		{
			Log.Out("Discarding " + base.GetType().Name + " for entity Id=" + this.entityId.ToString());
			return;
		}
		if ((this.flags & 1) > 0)
		{
			entityAlive.emodel.DoRagdoll((EModelBase.RagdollMode)this.mode, this.duration, this.bodyPart, this.forceVec, this.forceWorldPos, true);
		}
		if ((this.flags & 4) > 0)
		{
			entityAlive.emodel.SetRagdollState((int)this.state);
		}
	}

	// Token: 0x040030C9 RID: 12489
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityId;

	// Token: 0x040030CA RID: 12490
	[PublicizedFrom(EAccessModifier.Private)]
	public const byte cFlagsForce = 1;

	// Token: 0x040030CB RID: 12491
	[PublicizedFrom(EAccessModifier.Private)]
	public const byte cFlagsMode = 2;

	// Token: 0x040030CC RID: 12492
	[PublicizedFrom(EAccessModifier.Private)]
	public const byte cFlagsState = 4;

	// Token: 0x040030CD RID: 12493
	[PublicizedFrom(EAccessModifier.Private)]
	public byte flags;

	// Token: 0x040030CE RID: 12494
	[PublicizedFrom(EAccessModifier.Private)]
	public float duration;

	// Token: 0x040030CF RID: 12495
	[PublicizedFrom(EAccessModifier.Private)]
	public EnumBodyPartHit bodyPart;

	// Token: 0x040030D0 RID: 12496
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 forceVec;

	// Token: 0x040030D1 RID: 12497
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 forceWorldPos;

	// Token: 0x040030D2 RID: 12498
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 hipPos;

	// Token: 0x040030D3 RID: 12499
	[PublicizedFrom(EAccessModifier.Private)]
	public byte mode;

	// Token: 0x040030D4 RID: 12500
	[PublicizedFrom(EAccessModifier.Private)]
	public byte state;
}
