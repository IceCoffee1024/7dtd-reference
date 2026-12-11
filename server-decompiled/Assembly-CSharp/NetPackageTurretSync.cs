using System;
using UnityEngine.Scripting;

// Token: 0x0200086A RID: 2154
[Preserve]
public class NetPackageTurretSync : NetPackage
{
	// Token: 0x06003E76 RID: 15990 RVA: 0x0018C7F1 File Offset: 0x0018A9F1
	public NetPackageTurretSync Setup(int _entityId, int _targetEntityId, bool _isOn, ItemValue _originalItemValue)
	{
		this.entityId = _entityId;
		this.targetEntityId = _targetEntityId;
		this.isOn = _isOn;
		this.itemValue = _originalItemValue;
		return this;
	}

	// Token: 0x06003E77 RID: 15991 RVA: 0x0018C811 File Offset: 0x0018AA11
	public override void read(PooledBinaryReader _reader)
	{
		this.entityId = _reader.ReadInt32();
		this.targetEntityId = _reader.ReadInt32();
		this.isOn = _reader.ReadBoolean();
		this.itemValue = ItemValue.None;
		this.itemValue.Read(_reader);
	}

	// Token: 0x06003E78 RID: 15992 RVA: 0x0018C84E File Offset: 0x0018AA4E
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.entityId);
		_writer.Write(this.targetEntityId);
		_writer.Write(this.isOn);
		this.itemValue.Write(_writer);
	}

	// Token: 0x06003E79 RID: 15993 RVA: 0x0018C888 File Offset: 0x0018AA88
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityTurret entityTurret = GameManager.Instance.World.GetEntity(this.entityId) as EntityTurret;
		if (entityTurret != null)
		{
			entityTurret.TargetEntityId = this.targetEntityId;
			entityTurret.OriginalItemValue = this.itemValue;
			entityTurret.IsOn = this.isOn;
		}
	}

	// Token: 0x170006A3 RID: 1699
	// (get) Token: 0x06003E7A RID: 15994 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x040032BF RID: 12991
	public int entityId;

	// Token: 0x040032C0 RID: 12992
	public int targetEntityId;

	// Token: 0x040032C1 RID: 12993
	public bool isOn;

	// Token: 0x040032C2 RID: 12994
	public ItemValue itemValue;
}
