using System;

// Token: 0x020008B3 RID: 2227
public readonly struct WorldAddress
{
	// Token: 0x0600401A RID: 16410 RVA: 0x00193715 File Offset: 0x00191915
	[PublicizedFrom(EAccessModifier.Private)]
	public WorldAddress(WorldAddress.WorldObjectType _type, Vector3i _pos, string _featureName, int _entityId)
	{
		this.type = _type;
		this.pos = _pos;
		this.featureName = _featureName;
		this.entityId = _entityId;
	}

	// Token: 0x0600401B RID: 16411 RVA: 0x00193734 File Offset: 0x00191934
	public static WorldAddress Create(IHasWorldAddress _target)
	{
		if (_target == null)
		{
			return default(WorldAddress);
		}
		return _target.GetAddress();
	}

	// Token: 0x0600401C RID: 16412 RVA: 0x00193754 File Offset: 0x00191954
	public static WorldAddress CreateForTileEntity(Vector3i _pos)
	{
		return new WorldAddress(WorldAddress.WorldObjectType.TileEntity, _pos, null, -1);
	}

	// Token: 0x0600401D RID: 16413 RVA: 0x0019375F File Offset: 0x0019195F
	public static WorldAddress CreateForTEFeature(Vector3i _pos, string _featureName)
	{
		return new WorldAddress(WorldAddress.WorldObjectType.TEFeature, _pos, _featureName ?? string.Empty, -1);
	}

	// Token: 0x0600401E RID: 16414 RVA: 0x00193773 File Offset: 0x00191973
	public static WorldAddress CreateForEntity(int _entityId)
	{
		return new WorldAddress(WorldAddress.WorldObjectType.Entity, Vector3i.zero, null, _entityId);
	}

	// Token: 0x0600401F RID: 16415 RVA: 0x00193784 File Offset: 0x00191984
	public T Resolve<T>() where T : class, IHasWorldAddress
	{
		object obj = null;
		switch (this.type)
		{
		case WorldAddress.WorldObjectType.TileEntity:
			obj = GameManager.Instance.World.GetTileEntity(this.pos);
			if (obj == null)
			{
				Log.Warning(string.Format("[{0}] {1} not found (pos={2}).", "WorldAddress", "TileEntity", this.pos));
			}
			break;
		case WorldAddress.WorldObjectType.TEFeature:
		{
			TileEntityComposite tileEntityComposite = GameManager.Instance.World.GetTileEntity(this.pos) as TileEntityComposite;
			if (tileEntityComposite == null)
			{
				Log.Warning(string.Format("[{0}] {1} not found (pos={2}, name='{3}').", new object[] { "WorldAddress", "TileEntityComposite", this.pos, this.featureName }));
				return default(T);
			}
			obj = tileEntityComposite.GetFeature(this.featureName.AsMemory());
			if (obj == null)
			{
				Log.Warning(string.Format("[{0}] Feature '{1}' not found on parent (pos={2}).", "WorldAddress", this.featureName, this.pos));
			}
			break;
		}
		case WorldAddress.WorldObjectType.Entity:
			obj = ((this.entityId != -1) ? GameManager.Instance.World.GetEntity(this.entityId) : null);
			if (obj == null)
			{
				Log.Warning(string.Format("[{0}] {1} not found (id={2}).", "WorldAddress", "Entity", this.entityId));
			}
			break;
		}
		T t = obj as T;
		if (t != null)
		{
			return t;
		}
		Log.Warning("[WorldAddress] could not resolve world object to type " + typeof(T).Name + ".");
		return default(T);
	}

	// Token: 0x06004020 RID: 16416 RVA: 0x00193928 File Offset: 0x00191B28
	public void Write(PooledBinaryWriter _bw)
	{
		_bw.Write((byte)this.type);
		switch (this.type)
		{
		case WorldAddress.WorldObjectType.TileEntity:
			StreamUtils.Write(_bw, this.pos);
			return;
		case WorldAddress.WorldObjectType.TEFeature:
			StreamUtils.Write(_bw, this.pos);
			_bw.Write(this.featureName ?? string.Empty);
			return;
		case WorldAddress.WorldObjectType.Entity:
			_bw.Write(this.entityId);
			return;
		default:
			return;
		}
	}

	// Token: 0x06004021 RID: 16417 RVA: 0x00193998 File Offset: 0x00191B98
	public static WorldAddress Read(PooledBinaryReader _br)
	{
		WorldAddress.WorldObjectType worldObjectType = (WorldAddress.WorldObjectType)_br.ReadByte();
		switch (worldObjectType)
		{
		case WorldAddress.WorldObjectType.None:
			return default(WorldAddress);
		case WorldAddress.WorldObjectType.TileEntity:
			return new WorldAddress(worldObjectType, StreamUtils.ReadVector3i(_br), null, -1);
		case WorldAddress.WorldObjectType.TEFeature:
		{
			Vector3i vector3i = StreamUtils.ReadVector3i(_br);
			return new WorldAddress(worldObjectType, vector3i, _br.ReadString(), -1);
		}
		case WorldAddress.WorldObjectType.Entity:
			return new WorldAddress(worldObjectType, Vector3i.zero, null, _br.ReadInt32());
		default:
			Log.Warning(string.Format("[{0}] Unsupported type {1}.", "WorldAddress", worldObjectType));
			return default(WorldAddress);
		}
	}

	// Token: 0x040033FB RID: 13307
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly WorldAddress.WorldObjectType type;

	// Token: 0x040033FC RID: 13308
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Vector3i pos;

	// Token: 0x040033FD RID: 13309
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly string featureName;

	// Token: 0x040033FE RID: 13310
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly int entityId;

	// Token: 0x020008B4 RID: 2228
	public enum WorldObjectType : byte
	{
		// Token: 0x04003400 RID: 13312
		None,
		// Token: 0x04003401 RID: 13313
		TileEntity,
		// Token: 0x04003402 RID: 13314
		TEFeature,
		// Token: 0x04003403 RID: 13315
		Entity
	}
}
