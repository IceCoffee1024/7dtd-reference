using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020007F4 RID: 2036
[Preserve]
public class NetPackageEntityRotation : NetPackageEntityTargeted
{
	// Token: 0x17000660 RID: 1632
	// (get) Token: 0x06003C15 RID: 15381 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool ReliableDelivery
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003C16 RID: 15382 RVA: 0x00181F6A File Offset: 0x0018016A
	public NetPackageEntityRotation Setup(int _entityId, Vector3i _rot, Quaternion _qrot, bool _bUseQRot)
	{
		base.Setup(_entityId);
		this.rot = _rot;
		this.qrot = _qrot;
		this.bUseQRotation = _bUseQRot;
		return this;
	}

	// Token: 0x06003C17 RID: 15383 RVA: 0x00181F8C File Offset: 0x0018018C
	public override void read(PooledBinaryReader _br)
	{
		base.read(_br);
		this.bUseQRotation = _br.ReadBoolean();
		if (!this.bUseQRotation)
		{
			this.rot = new Vector3i((int)_br.ReadInt16(), (int)_br.ReadInt16(), (int)_br.ReadInt16());
			return;
		}
		this.qrot = new Quaternion(_br.ReadSingle(), _br.ReadSingle(), _br.ReadSingle(), _br.ReadSingle());
	}

	// Token: 0x06003C18 RID: 15384 RVA: 0x00181FF8 File Offset: 0x001801F8
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.bUseQRotation);
		if (!this.bUseQRotation)
		{
			_bw.Write((short)this.rot.x);
			_bw.Write((short)this.rot.y);
			_bw.Write((short)this.rot.z);
			return;
		}
		_bw.Write(this.qrot.x);
		_bw.Write(this.qrot.y);
		_bw.Write(this.qrot.z);
		_bw.Write(this.qrot.w);
	}

	// Token: 0x06003C19 RID: 15385 RVA: 0x001820A0 File Offset: 0x001802A0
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
		if (this.bUseQRotation)
		{
			entity.SetQRotFromNetwork(this.qrot, 3);
			return;
		}
		Vector3 vector = new Vector3((float)(this.rot.x * 360) / 256f, (float)(this.rot.y * 360) / 256f, (float)(this.rot.z * 360) / 256f);
		entity.SetRotFromNetwork(vector, 3);
	}

	// Token: 0x040030D9 RID: 12505
	[PublicizedFrom(EAccessModifier.Protected)]
	public Vector3i rot;

	// Token: 0x040030DA RID: 12506
	[PublicizedFrom(EAccessModifier.Protected)]
	public Quaternion qrot;

	// Token: 0x040030DB RID: 12507
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool bUseQRotation;
}
