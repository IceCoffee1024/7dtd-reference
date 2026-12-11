using System;
using UnityEngine.Scripting;

// Token: 0x020007E7 RID: 2023
[Preserve]
public class NetPackageEntityAliveFlags : NetPackageEntityTargeted
{
	// Token: 0x06003BCC RID: 15308 RVA: 0x00180CB8 File Offset: 0x0017EEB8
	public NetPackageEntityAliveFlags Setup(EntityAlive _entity)
	{
		base.Setup(_entity.entityId);
		this.flags = 0;
		if (_entity.AimingGun)
		{
			this.flags |= 4;
		}
		if (_entity.Spawned)
		{
			this.flags |= 8;
		}
		if (_entity.Jumping)
		{
			this.flags |= 16;
		}
		if (_entity.IsBreakingBlocks)
		{
			this.flags |= 32;
		}
		if (_entity.IsAlert)
		{
			this.flags |= 64;
		}
		if (_entity.IsGodMode.Value)
		{
			this.flags |= 128;
		}
		if (_entity.IsCrouching)
		{
			this.flags |= 256;
		}
		return this;
	}

	// Token: 0x06003BCD RID: 15309 RVA: 0x00180D8A File Offset: 0x0017EF8A
	public override void read(PooledBinaryReader _reader)
	{
		base.read(_reader);
		this.flags = _reader.ReadUInt16();
	}

	// Token: 0x06003BCE RID: 15310 RVA: 0x00180D9F File Offset: 0x0017EF9F
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.flags);
	}

	// Token: 0x06003BCF RID: 15311 RVA: 0x00180DB4 File Offset: 0x0017EFB4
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
		EntityAlive entityAlive = _world.GetEntity(this.entityId) as EntityAlive;
		if (entityAlive)
		{
			entityAlive.AimingGun = (this.flags & 4) > 0;
			entityAlive.Spawned = (this.flags & 8) > 0;
			entityAlive.Jumping = (this.flags & 16) > 0;
			entityAlive.IsBreakingBlocks = (this.flags & 32) > 0;
			entityAlive.IsGodMode.Value = (this.flags & 128) > 0;
			entityAlive.Crouching = (this.flags & 256) > 0;
			if (entityAlive.isEntityRemote)
			{
				entityAlive.bReplicatedAlertFlag = (this.flags & 64) > 0;
			}
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageEntityAliveFlags>().Setup(entityAlive), false, -1, base.Sender.entityId, -1, null, 192, false);
			}
		}
	}

	// Token: 0x040030A2 RID: 12450
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort cFApproachingEnemy = 1;

	// Token: 0x040030A3 RID: 12451
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort cFApproachingPlayer = 2;

	// Token: 0x040030A4 RID: 12452
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort cFAimingGun = 4;

	// Token: 0x040030A5 RID: 12453
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort cFSpawned = 8;

	// Token: 0x040030A6 RID: 12454
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort cFJumping = 16;

	// Token: 0x040030A7 RID: 12455
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort cFIsBreakingBlocks = 32;

	// Token: 0x040030A8 RID: 12456
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort cFIsAlert = 64;

	// Token: 0x040030A9 RID: 12457
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort cFIsGodMode = 128;

	// Token: 0x040030AA RID: 12458
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort cFCrouching = 256;

	// Token: 0x040030AB RID: 12459
	[PublicizedFrom(EAccessModifier.Private)]
	public ushort flags;
}
