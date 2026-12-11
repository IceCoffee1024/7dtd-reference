using System;
using UnityEngine.Scripting;

// Token: 0x020007D6 RID: 2006
[Preserve]
public class NetPackageDroneRecoveryResponse : NetPackage
{
	// Token: 0x06003B7F RID: 15231 RVA: 0x00180030 File Offset: 0x0017E230
	public NetPackageDroneRecoveryResponse Setup(int _playerId, int _droneId)
	{
		this.playerId = _playerId;
		this.droneId = _droneId;
		return this;
	}

	// Token: 0x06003B80 RID: 15232 RVA: 0x00180041 File Offset: 0x0017E241
	public override void read(PooledBinaryReader _reader)
	{
		this.playerId = _reader.ReadInt32();
		this.droneId = _reader.ReadInt32();
	}

	// Token: 0x06003B81 RID: 15233 RVA: 0x0018005B File Offset: 0x0017E25B
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.playerId);
		_writer.Write(this.droneId);
	}

	// Token: 0x06003B82 RID: 15234 RVA: 0x0018007C File Offset: 0x0017E27C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (this.droneId != -1)
		{
			EntityPlayer entityPlayer = _world.GetEntity(this.playerId) as EntityPlayer;
			if (entityPlayer)
			{
				EntityDrone entityDrone = _world.GetEntity(this.droneId) as EntityDrone;
				if (entityDrone)
				{
					entityPlayer.AddOwnedEntity(entityDrone);
				}
			}
		}
	}

	// Token: 0x1700064D RID: 1613
	// (get) Token: 0x06003B83 RID: 15235 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x0400306D RID: 12397
	[PublicizedFrom(EAccessModifier.Private)]
	public int playerId;

	// Token: 0x0400306E RID: 12398
	[PublicizedFrom(EAccessModifier.Private)]
	public int droneId;
}
