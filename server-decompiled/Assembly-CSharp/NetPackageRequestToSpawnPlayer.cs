using System;
using UnityEngine.Scripting;

// Token: 0x0200084F RID: 2127
[Preserve]
public class NetPackageRequestToSpawnPlayer : NetPackage
{
	// Token: 0x1700069B RID: 1691
	// (get) Token: 0x06003DEE RID: 15854 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToServer;
		}
	}

	// Token: 0x06003DEF RID: 15855 RVA: 0x0018A4A2 File Offset: 0x001886A2
	public NetPackageRequestToSpawnPlayer Setup(int _chunkViewDim, PlayerProfile _playerProfile, int _nearEntityId)
	{
		this.chunkViewDim = _chunkViewDim;
		this.playerProfile = _playerProfile;
		this.nearEntityId = _nearEntityId;
		return this;
	}

	// Token: 0x06003DF0 RID: 15856 RVA: 0x0018A4BA File Offset: 0x001886BA
	public override void read(PooledBinaryReader _reader)
	{
		this.chunkViewDim = (int)_reader.ReadInt16();
		this.playerProfile = PlayerProfile.Read(_reader);
		this.nearEntityId = _reader.ReadInt32();
	}

	// Token: 0x06003DF1 RID: 15857 RVA: 0x0018A4E0 File Offset: 0x001886E0
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write((short)this.chunkViewDim);
		this.playerProfile.Write(_writer);
		_writer.Write(this.nearEntityId);
	}

	// Token: 0x06003DF2 RID: 15858 RVA: 0x0018A50E File Offset: 0x0018870E
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		_callbacks.RequestToSpawnPlayer(base.Sender, this.chunkViewDim, this.playerProfile, this.nearEntityId);
	}

	// Token: 0x0400326F RID: 12911
	[PublicizedFrom(EAccessModifier.Private)]
	public int chunkViewDim;

	// Token: 0x04003270 RID: 12912
	[PublicizedFrom(EAccessModifier.Private)]
	public PlayerProfile playerProfile;

	// Token: 0x04003271 RID: 12913
	[PublicizedFrom(EAccessModifier.Private)]
	public int nearEntityId;
}
