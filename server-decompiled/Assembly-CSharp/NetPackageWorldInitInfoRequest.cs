using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000889 RID: 2185
[Preserve]
public class NetPackageWorldInitInfoRequest : NetPackage
{
	// Token: 0x170006BD RID: 1725
	// (get) Token: 0x06003F28 RID: 16168 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06003F29 RID: 16169 RVA: 0x0012BD11 File Offset: 0x00129F11
	public NetPackageWorldInitInfoRequest Setup()
	{
		return this;
	}

	// Token: 0x06003F2A RID: 16170 RVA: 0x000027FC File Offset: 0x000009FC
	public override void read(PooledBinaryReader _br)
	{
	}

	// Token: 0x06003F2B RID: 16171 RVA: 0x0017DB13 File Offset: 0x0017BD13
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
	}

	// Token: 0x06003F2C RID: 16172 RVA: 0x0018F9B4 File Offset: 0x0018DBB4
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			Log.Error("[NetPackageWorldInitInfoRequest] world is null");
			return;
		}
		IChunkProvider chunkProvider = _world.ChunkCache.ChunkProvider;
		EventPrefabs eventPrefabs = ((chunkProvider != null) ? chunkProvider.GetEventPrefabs() : null);
		List<PrefabInstance.Serializable> list;
		if (eventPrefabs != null)
		{
			list = eventPrefabs.GetPrefabsSerialized();
		}
		else
		{
			list = new List<PrefabInstance.Serializable>();
			Log.Error("[NetPackageWorldInitInfoRequest] EventPrefabs not available");
		}
		List<ValueTuple<int, WallVolume>> allWallVolumes = _world.GetAllWallVolumes();
		base.Sender.SendPackage(NetPackageManager.GetPackage<NetPackageWorldInitInfo>().Setup(list, allWallVolumes));
	}
}
