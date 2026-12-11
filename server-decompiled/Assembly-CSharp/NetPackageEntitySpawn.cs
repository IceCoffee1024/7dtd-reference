using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020007F6 RID: 2038
[Preserve]
public class NetPackageEntitySpawn : NetPackageEntityTargeted
{
	// Token: 0x17000661 RID: 1633
	// (get) Token: 0x06003C20 RID: 15392 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003C21 RID: 15393 RVA: 0x00182261 File Offset: 0x00180461
	public NetPackageEntitySpawn Setup(EntityCreationData _es)
	{
		base.Setup(_es.id);
		this.es = _es;
		return this;
	}

	// Token: 0x06003C22 RID: 15394 RVA: 0x00182277 File Offset: 0x00180477
	public override void read(PooledBinaryReader _reader)
	{
		base.read(_reader);
		this.es = new EntityCreationData();
		this.es.read(_reader, StreamModeRead.FromServer);
	}

	// Token: 0x06003C23 RID: 15395 RVA: 0x00182298 File Offset: 0x00180498
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		this.es.write(_writer, StreamModeWrite.ToClient);
	}

	// Token: 0x06003C24 RID: 15396 RVA: 0x001822B0 File Offset: 0x001804B0
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer && this.es.clientEntityId != 0)
		{
			List<EntityPlayerLocal> localPlayers = _world.GetLocalPlayers();
			for (int i = 0; i < localPlayers.Count; i++)
			{
				if (localPlayers[i].entityId == this.es.belongsPlayerId)
				{
					_world.ChangeClientEntityIdToServer(this.es.clientEntityId, this.es.id);
					return;
				}
			}
		}
		_world.entityAsyncManager.StartCreateEntity(this.es, delegate(EntityAsyncManager.EntityCreateHandle op)
		{
			_world.SpawnEntityInWorld(op.Entity);
		});
	}

	// Token: 0x040030DF RID: 12511
	public EntityCreationData es;
}
