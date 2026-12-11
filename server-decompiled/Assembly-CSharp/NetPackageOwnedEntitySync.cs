using System;
using UnityEngine.Scripting;

// Token: 0x02000821 RID: 2081
[Preserve]
public class NetPackageOwnedEntitySync : NetPackage
{
	// Token: 0x06003D06 RID: 15622 RVA: 0x00185C1E File Offset: 0x00183E1E
	public NetPackageOwnedEntitySync Setup(int _ownerId, int _entityId, int _entityClassId, NetPackageOwnedEntitySync.SyncType _syncType)
	{
		this.ownerId = _ownerId;
		this.entityId = _entityId;
		this.entityClassId = _entityClassId;
		this.syncType = _syncType;
		return this;
	}

	// Token: 0x06003D07 RID: 15623 RVA: 0x00185C3E File Offset: 0x00183E3E
	public override void read(PooledBinaryReader _reader)
	{
		this.ownerId = _reader.ReadInt32();
		this.entityId = _reader.ReadInt32();
		this.entityClassId = _reader.ReadInt32();
		this.syncType = (NetPackageOwnedEntitySync.SyncType)_reader.ReadByte();
	}

	// Token: 0x06003D08 RID: 15624 RVA: 0x00185C70 File Offset: 0x00183E70
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.ownerId);
		_writer.Write(this.entityId);
		_writer.Write(this.entityClassId);
		_writer.Write((byte)this.syncType);
	}

	// Token: 0x06003D09 RID: 15625 RVA: 0x00185CAC File Offset: 0x00183EAC
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityAlive entityAlive = GameManager.Instance.World.GetEntity(this.ownerId) as EntityAlive;
		if (entityAlive)
		{
			NetPackageOwnedEntitySync.SyncType syncType = this.syncType;
			if (syncType != NetPackageOwnedEntitySync.SyncType.Remove)
			{
				if (syncType == NetPackageOwnedEntitySync.SyncType.Add)
				{
					entityAlive.AddOwnedEntity(new OwnedEntityData(this.entityId, this.entityClassId));
					return;
				}
			}
			else
			{
				entityAlive.RemoveOwnedEntity(this.entityId);
			}
		}
	}

	// Token: 0x1700067F RID: 1663
	// (get) Token: 0x06003D0A RID: 15626 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x04003195 RID: 12693
	public int ownerId;

	// Token: 0x04003196 RID: 12694
	public int entityId;

	// Token: 0x04003197 RID: 12695
	public int entityClassId;

	// Token: 0x04003198 RID: 12696
	public NetPackageOwnedEntitySync.SyncType syncType;

	// Token: 0x02000822 RID: 2082
	public enum SyncType : byte
	{
		// Token: 0x0400319A RID: 12698
		Remove,
		// Token: 0x0400319B RID: 12699
		Add
	}
}
