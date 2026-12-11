using System;
using UnityEngine.Scripting;

// Token: 0x0200088A RID: 2186
[Preserve]
public class NetPackageWorldSpawnPoints : NetPackage
{
	// Token: 0x06003F2E RID: 16174 RVA: 0x0018FA23 File Offset: 0x0018DC23
	public NetPackageWorldSpawnPoints Setup(SpawnPointList _spawnPoints)
	{
		this.spawnPoints = _spawnPoints;
		return this;
	}

	// Token: 0x06003F2F RID: 16175 RVA: 0x0018FA2D File Offset: 0x0018DC2D
	public override void read(PooledBinaryReader _reader)
	{
		this.spawnPoints = new SpawnPointList();
		this.spawnPoints.Read(_reader);
	}

	// Token: 0x06003F30 RID: 16176 RVA: 0x0018FA46 File Offset: 0x0018DC46
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		this.spawnPoints.Write(_writer);
	}

	// Token: 0x06003F31 RID: 16177 RVA: 0x0018FA5B File Offset: 0x0018DC5B
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		_callbacks.SetSpawnPointList(this.spawnPoints);
	}

	// Token: 0x170006BE RID: 1726
	// (get) Token: 0x06003F32 RID: 16178 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x04003359 RID: 13145
	[PublicizedFrom(EAccessModifier.Protected)]
	public SpawnPointList spawnPoints;
}
