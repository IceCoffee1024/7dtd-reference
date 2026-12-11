using System;
using UnityEngine.Scripting;

// Token: 0x02000873 RID: 2163
[Preserve]
public class NetPackageWallVolume : NetPackage
{
	// Token: 0x06003EA1 RID: 16033 RVA: 0x0018D1E0 File Offset: 0x0018B3E0
	public NetPackageWallVolume Setup(int _id, WallVolume _wallVolume)
	{
		this.id = _id;
		this.wallVolume = _wallVolume;
		return this;
	}

	// Token: 0x170006A4 RID: 1700
	// (get) Token: 0x06003EA2 RID: 16034 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003EA3 RID: 16035 RVA: 0x0018D1F1 File Offset: 0x0018B3F1
	public override void read(PooledBinaryReader _reader)
	{
		this.id = _reader.ReadInt32();
		this.wallVolume = WallVolume.Read(_reader);
	}

	// Token: 0x06003EA4 RID: 16036 RVA: 0x0018D20B File Offset: 0x0018B40B
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.id);
		this.wallVolume.Write(_writer);
	}

	// Token: 0x06003EA5 RID: 16037 RVA: 0x0018D22C File Offset: 0x0018B42C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null || !_callbacks.worldInitInfoReceived)
		{
			return;
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsClient)
		{
			_world.AddWallVolumeAt(this.id, this.wallVolume);
		}
	}

	// Token: 0x040032DA RID: 13018
	[PublicizedFrom(EAccessModifier.Private)]
	public int id;

	// Token: 0x040032DB RID: 13019
	[PublicizedFrom(EAccessModifier.Private)]
	public WallVolume wallVolume;
}
