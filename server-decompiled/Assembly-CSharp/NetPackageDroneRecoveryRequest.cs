using System;
using UnityEngine.Scripting;

// Token: 0x020007D5 RID: 2005
[Preserve]
public class NetPackageDroneRecoveryRequest : NetPackage
{
	// Token: 0x06003B79 RID: 15225 RVA: 0x0017FF64 File Offset: 0x0017E164
	public NetPackageDroneRecoveryRequest Setup(int _playerId, string _actionId)
	{
		this.playerId = _playerId;
		this.actionId = _actionId;
		return this;
	}

	// Token: 0x06003B7A RID: 15226 RVA: 0x0017FF75 File Offset: 0x0017E175
	public override void read(PooledBinaryReader _reader)
	{
		this.playerId = _reader.ReadInt32();
		this.actionId = _reader.ReadString();
	}

	// Token: 0x06003B7B RID: 15227 RVA: 0x0017FF8F File Offset: 0x0017E18F
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.playerId);
		_writer.Write(this.actionId);
	}

	// Token: 0x06003B7C RID: 15228 RVA: 0x0017FFB0 File Offset: 0x0017E1B0
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		EntityPlayer entityPlayer = GameManager.Instance.World.GetEntity(this.playerId) as EntityPlayer;
		EntityDrone entityDrone = null;
		if (entityPlayer)
		{
			entityDrone = DroneManager.Instance.RecoverDroneForPlayer(entityPlayer);
		}
		SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageDroneRecoveryResponse>().Setup(this.playerId, entityDrone ? entityDrone.entityId : (-1)), false, -1, -1, -1, null, 192, false);
	}

	// Token: 0x1700064C RID: 1612
	// (get) Token: 0x06003B7D RID: 15229 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x0400306B RID: 12395
	[PublicizedFrom(EAccessModifier.Private)]
	public int playerId;

	// Token: 0x0400306C RID: 12396
	[PublicizedFrom(EAccessModifier.Private)]
	public string actionId;
}
