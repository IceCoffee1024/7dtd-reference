using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020007EF RID: 2031
[Preserve]
public class NetPackageEntityPosAndRot : NetPackageEntityTargeted
{
	// Token: 0x1700065C RID: 1628
	// (get) Token: 0x06003BF7 RID: 15351 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool ReliableDelivery
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003BF8 RID: 15352 RVA: 0x00181780 File Offset: 0x0017F980
	public NetPackageEntityPosAndRot Setup(Entity _entity)
	{
		base.Setup(_entity.entityId);
		this.pos = _entity.position;
		this.rot = _entity.rotation;
		this.onGround = _entity.onGround;
		this.qrot = _entity.qrotation;
		this.bUseQRotation = _entity.IsQRotationUsed();
		return this;
	}

	// Token: 0x06003BF9 RID: 15353 RVA: 0x001817D8 File Offset: 0x0017F9D8
	public override void read(PooledBinaryReader _br)
	{
		base.read(_br);
		this.pos = new Vector3(_br.ReadSingle(), _br.ReadSingle(), _br.ReadSingle());
		this.bUseQRotation = _br.ReadBoolean();
		if (!this.bUseQRotation)
		{
			this.rot = new Vector3(_br.ReadSingle(), _br.ReadSingle(), _br.ReadSingle());
		}
		else
		{
			this.qrot = new Quaternion(_br.ReadSingle(), _br.ReadSingle(), _br.ReadSingle(), _br.ReadSingle());
		}
		this.onGround = _br.ReadBoolean();
	}

	// Token: 0x06003BFA RID: 15354 RVA: 0x0018186C File Offset: 0x0017FA6C
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.pos.x);
		_bw.Write(this.pos.y);
		_bw.Write(this.pos.z);
		_bw.Write(this.bUseQRotation);
		if (!this.bUseQRotation)
		{
			_bw.Write(this.rot.x);
			_bw.Write(this.rot.y);
			_bw.Write(this.rot.z);
		}
		else
		{
			_bw.Write(this.qrot.x);
			_bw.Write(this.qrot.y);
			_bw.Write(this.qrot.z);
			_bw.Write(this.qrot.w);
		}
		_bw.Write(this.onGround);
	}

	// Token: 0x06003BFB RID: 15355 RVA: 0x00181958 File Offset: 0x0017FB58
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (!base.ValidEntityIdForSender(this.entityId, true))
		{
			return;
		}
		Entity entity = _world.GetEntity(this.entityId);
		if (entity == null)
		{
			return;
		}
		Entity attachedMainEntity = entity.AttachedMainEntity;
		if (attachedMainEntity != null && _world.GetPrimaryPlayerId() == attachedMainEntity.entityId)
		{
			return;
		}
		entity.serverPos = NetEntityDistributionEntry.EncodePos(this.pos);
		if (this.bUseQRotation)
		{
			entity.SetPosAndQRotFromNetwork(this.pos, this.qrot, 3);
		}
		else
		{
			entity.SetPosAndRotFromNetwork(this.pos, this.rot, 3);
		}
		entity.onGround = this.onGround;
	}

	// Token: 0x040030C3 RID: 12483
	[PublicizedFrom(EAccessModifier.Protected)]
	public Vector3 pos;

	// Token: 0x040030C4 RID: 12484
	[PublicizedFrom(EAccessModifier.Protected)]
	public Vector3 rot;

	// Token: 0x040030C5 RID: 12485
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool onGround;

	// Token: 0x040030C6 RID: 12486
	[PublicizedFrom(EAccessModifier.Protected)]
	public Quaternion qrot;

	// Token: 0x040030C7 RID: 12487
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool bUseQRotation;
}
