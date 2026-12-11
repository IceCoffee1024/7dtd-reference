using System;
using System.IO;
using UnityEngine.Scripting;

// Token: 0x0200082F RID: 2095
[Preserve]
public class NetPackagePlayerEquipment : NetPackageEntityTargeted
{
	// Token: 0x06003D46 RID: 15686 RVA: 0x00186E10 File Offset: 0x00185010
	public NetPackagePlayerEquipment Setup(EntityAlive _entity)
	{
		base.Setup(_entity.entityId);
		this.equipmentData = StreamUtils.ToBlob(delegate(PooledBinaryWriter pbw)
		{
			_entity.equipment.Write(pbw, SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer ? StreamModeWrite.ToClient : StreamModeWrite.ToServer);
		});
		return this;
	}

	// Token: 0x06003D47 RID: 15687 RVA: 0x00186E53 File Offset: 0x00185053
	public override void read(PooledBinaryReader _reader)
	{
		base.read(_reader);
		this.equipmentData = StreamUtils.ReadBlob(_reader);
	}

	// Token: 0x06003D48 RID: 15688 RVA: 0x00186E68 File Offset: 0x00185068
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		StreamUtils.WriteBlob(_writer, this.equipmentData);
	}

	// Token: 0x06003D49 RID: 15689 RVA: 0x00186E80 File Offset: 0x00185080
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityAlive ea = _world.GetEntity(this.entityId) as EntityAlive;
		if (!ea)
		{
			Log.Out("Discarding " + base.GetType().Name + " for entity Id=" + this.entityId.ToString());
			return;
		}
		if (!base.ValidEntityIdForSender(this.entityId, true))
		{
			return;
		}
		StreamUtils.FromBlob(this.equipmentData, delegate(PooledBinaryReader pbr)
		{
			ea.equipment.ReadInto(pbr, SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer ? StreamModeRead.FromClient : StreamModeRead.FromServer);
		});
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackagePlayerEquipment>().Setup(ea), false, -1, base.Sender.entityId, -1, null, 192, false);
		}
	}

	// Token: 0x040031D2 RID: 12754
	public MemoryStream equipmentData;
}
