using System;
using UnityEngine.Scripting;

// Token: 0x0200086D RID: 2157
[Preserve]
public class NetPackageVehicleCount : NetPackage
{
	// Token: 0x06003E87 RID: 16007 RVA: 0x0018C9FB File Offset: 0x0018ABFB
	public NetPackageVehicleCount Setup()
	{
		this.vehicleCount = VehicleManager.GetServerVehicleCount();
		this.turretCount = TurretTracker.GetServerTurretCount();
		this.droneCount = DroneManager.GetServerDroneCount();
		return this;
	}

	// Token: 0x06003E88 RID: 16008 RVA: 0x0018CA1F File Offset: 0x0018AC1F
	public override void read(PooledBinaryReader _reader)
	{
		this.vehicleCount = _reader.ReadInt32();
		this.turretCount = _reader.ReadInt32();
		this.droneCount = _reader.ReadInt32();
	}

	// Token: 0x06003E89 RID: 16009 RVA: 0x0018CA45 File Offset: 0x0018AC45
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.vehicleCount);
		_writer.Write(this.turretCount);
		_writer.Write(this.droneCount);
	}

	// Token: 0x06003E8A RID: 16010 RVA: 0x0018CA72 File Offset: 0x0018AC72
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		VehicleManager.SetServerVehicleCount(this.vehicleCount);
		TurretTracker.SetServerTurretCount(this.turretCount);
		DroneManager.SetServerDroneCount(this.droneCount);
	}

	// Token: 0x040032C4 RID: 12996
	public int vehicleCount;

	// Token: 0x040032C5 RID: 12997
	public int turretCount;

	// Token: 0x040032C6 RID: 12998
	public int droneCount;
}
