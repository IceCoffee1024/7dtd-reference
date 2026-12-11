using System;
using UnityEngine.Scripting;

// Token: 0x020007E4 RID: 2020
[Preserve]
public class NetPackageEntityAddScoreClient : NetPackage
{
	// Token: 0x17000656 RID: 1622
	// (get) Token: 0x06003BBC RID: 15292 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003BBD RID: 15293 RVA: 0x00180B01 File Offset: 0x0017ED01
	public NetPackageEntityAddScoreClient Setup(int _entityId, int _zombieKills, int _playerKills, int _otherTeamNumber, int _conditions)
	{
		this.entityId = _entityId;
		this.zombieKills = _zombieKills;
		this.playerKills = _playerKills;
		this.otherTeamNumber = _otherTeamNumber;
		this.conditions = _conditions;
		return this;
	}

	// Token: 0x06003BBE RID: 15294 RVA: 0x00180B29 File Offset: 0x0017ED29
	public override void read(PooledBinaryReader _reader)
	{
		this.entityId = _reader.ReadInt32();
		this.zombieKills = (int)_reader.ReadInt16();
		this.playerKills = (int)_reader.ReadInt16();
		this.otherTeamNumber = (int)_reader.ReadInt16();
		this.conditions = _reader.ReadInt32();
	}

	// Token: 0x06003BBF RID: 15295 RVA: 0x00180B68 File Offset: 0x0017ED68
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.entityId);
		_writer.Write((short)this.zombieKills);
		_writer.Write((short)this.playerKills);
		_writer.Write((short)this.otherTeamNumber);
		_writer.Write(this.conditions);
	}

	// Token: 0x06003BC0 RID: 15296 RVA: 0x00180BBC File Offset: 0x0017EDBC
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityAlive entityAlive = (EntityAlive)_world.GetEntity(this.entityId);
		if (entityAlive != null)
		{
			entityAlive.AddScore(0, this.zombieKills, this.playerKills, this.otherTeamNumber, this.conditions);
		}
	}

	// Token: 0x0400309B RID: 12443
	[PublicizedFrom(EAccessModifier.Protected)]
	public int entityId;

	// Token: 0x0400309C RID: 12444
	[PublicizedFrom(EAccessModifier.Protected)]
	public int zombieKills;

	// Token: 0x0400309D RID: 12445
	[PublicizedFrom(EAccessModifier.Protected)]
	public int playerKills;

	// Token: 0x0400309E RID: 12446
	[PublicizedFrom(EAccessModifier.Protected)]
	public int otherTeamNumber;

	// Token: 0x0400309F RID: 12447
	[PublicizedFrom(EAccessModifier.Protected)]
	public int conditions;
}
