using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020007EC RID: 2028
[Preserve]
public class NetPackageEntityMapMarkerRemove : NetPackage
{
	// Token: 0x1700065B RID: 1627
	// (get) Token: 0x06003BEA RID: 15338 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003BEB RID: 15339 RVA: 0x001812C3 File Offset: 0x0017F4C3
	public NetPackageEntityMapMarkerRemove Setup(EnumMapObjectType _mapObjectType, int _entityId)
	{
		this.mapObjectType = _mapObjectType;
		this.entityId = _entityId;
		this.RemoveByType = NetPackageEntityMapMarkerRemove.RemoveByTypes.EntityID;
		return this;
	}

	// Token: 0x06003BEC RID: 15340 RVA: 0x001812DB File Offset: 0x0017F4DB
	public NetPackageEntityMapMarkerRemove Setup(EnumMapObjectType _mapObjectType, Vector3 _position)
	{
		this.mapObjectType = _mapObjectType;
		this.position = _position;
		this.RemoveByType = NetPackageEntityMapMarkerRemove.RemoveByTypes.Position;
		return this;
	}

	// Token: 0x06003BED RID: 15341 RVA: 0x001812F3 File Offset: 0x0017F4F3
	public override void read(PooledBinaryReader _reader)
	{
		this.RemoveByType = (NetPackageEntityMapMarkerRemove.RemoveByTypes)_reader.ReadInt32();
		if (this.RemoveByType == NetPackageEntityMapMarkerRemove.RemoveByTypes.EntityID)
		{
			this.entityId = _reader.ReadInt32();
		}
		else
		{
			this.position = StreamUtils.ReadVector3(_reader);
		}
		this.mapObjectType = (EnumMapObjectType)_reader.ReadInt32();
	}

	// Token: 0x06003BEE RID: 15342 RVA: 0x00181330 File Offset: 0x0017F530
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write((int)this.RemoveByType);
		if (this.RemoveByType == NetPackageEntityMapMarkerRemove.RemoveByTypes.EntityID)
		{
			_writer.Write(this.entityId);
		}
		else
		{
			StreamUtils.Write(_writer, this.position);
		}
		_writer.Write((int)this.mapObjectType);
	}

	// Token: 0x06003BEF RID: 15343 RVA: 0x0018137E File Offset: 0x0017F57E
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (this.RemoveByType == NetPackageEntityMapMarkerRemove.RemoveByTypes.EntityID)
		{
			_world.ObjectOnMapRemove(this.mapObjectType, this.entityId);
			return;
		}
		_world.ObjectOnMapRemove(this.mapObjectType, this.position);
	}

	// Token: 0x040030B3 RID: 12467
	[PublicizedFrom(EAccessModifier.Private)]
	public int entityId;

	// Token: 0x040030B4 RID: 12468
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 position;

	// Token: 0x040030B5 RID: 12469
	[PublicizedFrom(EAccessModifier.Private)]
	public EnumMapObjectType mapObjectType;

	// Token: 0x040030B6 RID: 12470
	[PublicizedFrom(EAccessModifier.Private)]
	public NetPackageEntityMapMarkerRemove.RemoveByTypes RemoveByType;

	// Token: 0x020007ED RID: 2029
	[PublicizedFrom(EAccessModifier.Private)]
	public enum RemoveByTypes
	{
		// Token: 0x040030B8 RID: 12472
		EntityID,
		// Token: 0x040030B9 RID: 12473
		Position
	}
}
