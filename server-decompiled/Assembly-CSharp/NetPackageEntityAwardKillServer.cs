using System;
using UnityEngine.Scripting;

// Token: 0x020007E9 RID: 2025
[Preserve]
public class NetPackageEntityAwardKillServer : NetPackage
{
	// Token: 0x17000659 RID: 1625
	// (get) Token: 0x06003BD9 RID: 15321 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003BDA RID: 15322 RVA: 0x00181070 File Offset: 0x0017F270
	public NetPackageEntityAwardKillServer Setup(int _killerEntityId, int _killedEntityId)
	{
		this.EntityId = _killerEntityId;
		this.KilledEntityId = _killedEntityId;
		return this;
	}

	// Token: 0x06003BDB RID: 15323 RVA: 0x00181081 File Offset: 0x0017F281
	public override void read(PooledBinaryReader _reader)
	{
		this.EntityId = _reader.ReadInt32();
		this.KilledEntityId = _reader.ReadInt32();
	}

	// Token: 0x06003BDC RID: 15324 RVA: 0x0018109B File Offset: 0x0017F29B
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.EntityId);
		_writer.Write(this.KilledEntityId);
	}

	// Token: 0x06003BDD RID: 15325 RVA: 0x001810BC File Offset: 0x0017F2BC
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityPlayerLocal entityPlayerLocal = _world.GetEntity(this.EntityId) as EntityPlayerLocal;
		if (entityPlayerLocal != null)
		{
			EntityAlive entityAlive = _world.GetEntity(this.KilledEntityId) as EntityAlive;
			if (entityAlive != null)
			{
				QuestEventManager.Current.EntityKilled(entityPlayerLocal, entityAlive);
			}
		}
	}

	// Token: 0x040030AE RID: 12462
	public int EntityId;

	// Token: 0x040030AF RID: 12463
	public int KilledEntityId;
}
