using System;
using UnityEngine.Scripting;

// Token: 0x020007F9 RID: 2041
[Preserve]
public class NetPackageEntitySpeeds : NetPackageEntityTargeted
{
	// Token: 0x17000662 RID: 1634
	// (get) Token: 0x06003C2D RID: 15405 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool ReliableDelivery
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003C2E RID: 15406 RVA: 0x001825AC File Offset: 0x001807AC
	public NetPackageEntitySpeeds Setup(Entity _entity)
	{
		this.entityId = _entity.entityId;
		this.movementState = _entity.MovementState;
		this.speedForward = _entity.speedForward;
		this.speedStrafe = _entity.speedStrafe;
		return this;
	}

	// Token: 0x06003C2F RID: 15407 RVA: 0x001825DF File Offset: 0x001807DF
	public override void read(PooledBinaryReader _reader)
	{
		base.read(_reader);
		this.movementState = (int)_reader.ReadByte();
		this.speedForward = _reader.ReadSingle();
		this.speedStrafe = _reader.ReadSingle();
	}

	// Token: 0x06003C30 RID: 15408 RVA: 0x0018260C File Offset: 0x0018080C
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write((byte)this.movementState);
		_writer.Write(this.speedForward);
		_writer.Write(this.speedStrafe);
	}

	// Token: 0x06003C31 RID: 15409 RVA: 0x0018263C File Offset: 0x0018083C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		Entity entity = _world.GetEntity(this.entityId);
		if (entity != null)
		{
			entity.MovementState = this.movementState;
			entity.speedForward = this.speedForward;
			entity.speedStrafe = this.speedStrafe;
			if (!_world.IsRemote())
			{
				_world.entityDistributer.SendPacketToTrackedPlayers(this.entityId, this.entityId, this, true);
			}
		}
	}

	// Token: 0x040030E3 RID: 12515
	[PublicizedFrom(EAccessModifier.Private)]
	public int movementState;

	// Token: 0x040030E4 RID: 12516
	[PublicizedFrom(EAccessModifier.Private)]
	public float speedForward;

	// Token: 0x040030E5 RID: 12517
	[PublicizedFrom(EAccessModifier.Private)]
	public float speedStrafe;
}
