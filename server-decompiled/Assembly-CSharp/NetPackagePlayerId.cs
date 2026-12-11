using System;
using UnityEngine.Scripting;

// Token: 0x02000832 RID: 2098
[Preserve]
public class NetPackagePlayerId : NetPackage
{
	// Token: 0x17000689 RID: 1673
	// (get) Token: 0x06003D4F RID: 15695 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003D50 RID: 15696 RVA: 0x00186F96 File Offset: 0x00185196
	public NetPackagePlayerId Setup(int _id, int _teamNumber, PlayerDataFile _playerDataFile, int _chunkViewDim)
	{
		this.id = _id;
		this.teamNumber = _teamNumber;
		this.playerDataFile = _playerDataFile;
		this.chunkViewDim = _chunkViewDim;
		return this;
	}

	// Token: 0x06003D51 RID: 15697 RVA: 0x00186FB6 File Offset: 0x001851B6
	public override void read(PooledBinaryReader _reader)
	{
		this.id = _reader.ReadInt32();
		this.teamNumber = (int)_reader.ReadInt16();
		this.playerDataFile = new PlayerDataFile();
		this.playerDataFile.ReadNetwork(_reader, StreamModeRead.FromServer);
		this.chunkViewDim = _reader.ReadInt32();
	}

	// Token: 0x06003D52 RID: 15698 RVA: 0x00186FF4 File Offset: 0x001851F4
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.id);
		_writer.Write((short)this.teamNumber);
		this.playerDataFile.WriteNetwork(_writer, StreamModeWrite.ToClient);
		_writer.Write(this.chunkViewDim);
	}

	// Token: 0x06003D53 RID: 15699 RVA: 0x0018702F File Offset: 0x0018522F
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		_callbacks.PlayerId(this.id, this.teamNumber, this.playerDataFile, this.chunkViewDim);
	}

	// Token: 0x040031D5 RID: 12757
	[PublicizedFrom(EAccessModifier.Private)]
	public int id;

	// Token: 0x040031D6 RID: 12758
	[PublicizedFrom(EAccessModifier.Private)]
	public int teamNumber;

	// Token: 0x040031D7 RID: 12759
	[PublicizedFrom(EAccessModifier.Private)]
	public PlayerDataFile playerDataFile;

	// Token: 0x040031D8 RID: 12760
	[PublicizedFrom(EAccessModifier.Private)]
	public int chunkViewDim;
}
