using System;
using UnityEngine.Scripting;

// Token: 0x02000874 RID: 2164
[Preserve]
public class NetPackageWallVolumeRemove : NetPackage
{
	// Token: 0x06003EA7 RID: 16039 RVA: 0x0018D258 File Offset: 0x0018B458
	public NetPackageWallVolumeRemove Setup(int _index)
	{
		this.index = _index;
		return this;
	}

	// Token: 0x170006A5 RID: 1701
	// (get) Token: 0x06003EA8 RID: 16040 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003EA9 RID: 16041 RVA: 0x0018D262 File Offset: 0x0018B462
	public override void read(PooledBinaryReader _reader)
	{
		this.index = _reader.ReadInt32();
	}

	// Token: 0x06003EAA RID: 16042 RVA: 0x0018D270 File Offset: 0x0018B470
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.index);
	}

	// Token: 0x06003EAB RID: 16043 RVA: 0x0018D285 File Offset: 0x0018B485
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsClient)
		{
			_world.RemoveWallVolumeAt(this.index);
		}
	}

	// Token: 0x040032DC RID: 13020
	[PublicizedFrom(EAccessModifier.Private)]
	public int index;
}
