using System;
using UnityEngine.Scripting;

// Token: 0x02000800 RID: 2048
[Preserve]
public class NetPackageEventPrefab : NetPackage
{
	// Token: 0x17000665 RID: 1637
	// (get) Token: 0x06003C4F RID: 15439 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003C50 RID: 15440 RVA: 0x00182CA1 File Offset: 0x00180EA1
	public NetPackageEventPrefab Setup(NetPackageEventPrefab.Operation _operation, PrefabInstance _pi)
	{
		this.operation = _operation;
		this.serializablePi = new PrefabInstance.Serializable(_pi);
		return this;
	}

	// Token: 0x06003C51 RID: 15441 RVA: 0x00182CB7 File Offset: 0x00180EB7
	public override void read(PooledBinaryReader _br)
	{
		this.operation = (NetPackageEventPrefab.Operation)_br.ReadByte();
		this.serializablePi = new PrefabInstance.Serializable(_br);
	}

	// Token: 0x06003C52 RID: 15442 RVA: 0x00182CD1 File Offset: 0x00180ED1
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write((byte)this.operation);
		this.serializablePi.Write(_bw);
	}

	// Token: 0x06003C53 RID: 15443 RVA: 0x00182CF4 File Offset: 0x00180EF4
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsClient)
		{
			if (!_callbacks.worldInitInfoReceived)
			{
				return;
			}
			int id = this.serializablePi.id;
			string prefabName = this.serializablePi.prefabName;
			Vector3i position = this.serializablePi.position;
			byte rotation = this.serializablePi.rotation;
			NetPackageEventPrefab.Operation operation = this.operation;
			if (operation == NetPackageEventPrefab.Operation.Add)
			{
				_world.m_EventPrefabsClient.TryAdd(id, prefabName, rotation, position);
				return;
			}
			if (operation != NetPackageEventPrefab.Operation.Remove)
			{
				return;
			}
			_world.m_EventPrefabsClient.Remove(id, prefabName, rotation, position);
		}
	}

	// Token: 0x040030F7 RID: 12535
	[PublicizedFrom(EAccessModifier.Private)]
	public NetPackageEventPrefab.Operation operation;

	// Token: 0x040030F8 RID: 12536
	[PublicizedFrom(EAccessModifier.Private)]
	public PrefabInstance.Serializable serializablePi;

	// Token: 0x02000801 RID: 2049
	public enum Operation
	{
		// Token: 0x040030FA RID: 12538
		Add,
		// Token: 0x040030FB RID: 12539
		Remove
	}
}
