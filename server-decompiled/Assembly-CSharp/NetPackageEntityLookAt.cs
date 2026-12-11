using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020007EB RID: 2027
[Preserve]
public class NetPackageEntityLookAt : NetPackageEntityTargeted
{
	// Token: 0x1700065A RID: 1626
	// (get) Token: 0x06003BE4 RID: 15332 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003BE5 RID: 15333 RVA: 0x001811E5 File Offset: 0x0017F3E5
	public NetPackageEntityLookAt Setup(int _entityId, Vector3 _lookAtPosition)
	{
		base.Setup(_entityId);
		this.lookAtPosition = _lookAtPosition;
		return this;
	}

	// Token: 0x06003BE6 RID: 15334 RVA: 0x001811F6 File Offset: 0x0017F3F6
	public override void read(PooledBinaryReader _reader)
	{
		base.read(_reader);
		this.lookAtPosition = new Vector3((float)_reader.ReadInt32(), (float)_reader.ReadInt32(), (float)_reader.ReadInt32());
	}

	// Token: 0x06003BE7 RID: 15335 RVA: 0x0018121F File Offset: 0x0017F41F
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write((int)this.lookAtPosition.x);
		_writer.Write((int)this.lookAtPosition.y);
		_writer.Write((int)this.lookAtPosition.z);
	}

	// Token: 0x06003BE8 RID: 15336 RVA: 0x00181260 File Offset: 0x0017F460
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityAlive entityAlive = (EntityAlive)_world.GetEntity(this.entityId);
		if (entityAlive != null && entityAlive.emodel != null && entityAlive.emodel.avatarController != null)
		{
			entityAlive.emodel.avatarController.SetLookPosition(this.lookAtPosition);
		}
	}

	// Token: 0x040030B2 RID: 12466
	public Vector3 lookAtPosition;
}
