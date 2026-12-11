using System;
using UnityEngine;

// Token: 0x02000BD7 RID: 3031
public class SpawnPoint
{
	// Token: 0x06005B1C RID: 23324 RVA: 0x00233C03 File Offset: 0x00231E03
	public SpawnPoint()
	{
		this.spawnPosition = SpawnPosition.Undef;
		this.team = 0;
		this.activeInGameMode = 0;
	}

	// Token: 0x06005B1D RID: 23325 RVA: 0x00233C24 File Offset: 0x00231E24
	public SpawnPoint(Vector3i _blockPos)
	{
		this.spawnPosition = new SpawnPosition(_blockPos, 0f);
		this.team = 0;
		this.activeInGameMode = -1;
	}

	// Token: 0x06005B1E RID: 23326 RVA: 0x00233C4B File Offset: 0x00231E4B
	public SpawnPoint(Vector3 _position, float _heading)
	{
		this.spawnPosition = new SpawnPosition(_position, _heading);
		this.team = 0;
		this.activeInGameMode = -1;
	}

	// Token: 0x06005B1F RID: 23327 RVA: 0x00233C6E File Offset: 0x00231E6E
	public void Read(IBinaryReaderOrWriter _readerOrWriter, uint _version)
	{
		this.spawnPosition.Read(_readerOrWriter, _version);
		this.team = _readerOrWriter.ReadWrite(0);
		this.activeInGameMode = _readerOrWriter.ReadWrite(0);
	}

	// Token: 0x06005B20 RID: 23328 RVA: 0x00233C97 File Offset: 0x00231E97
	public void Read(PooledBinaryReader _br, uint _version)
	{
		this.spawnPosition.Read(_br, _version);
		this.team = _br.ReadInt32();
		this.activeInGameMode = _br.ReadInt32();
	}

	// Token: 0x06005B21 RID: 23329 RVA: 0x00233CBE File Offset: 0x00231EBE
	public void Write(PooledBinaryWriter _bw)
	{
		this.spawnPosition.Write(_bw);
		_bw.Write(this.team);
		_bw.Write(this.activeInGameMode);
	}

	// Token: 0x06005B22 RID: 23330 RVA: 0x00233CE4 File Offset: 0x00231EE4
	public override int GetHashCode()
	{
		return this.spawnPosition.ToBlockPos().GetHashCode();
	}

	// Token: 0x040046EB RID: 18155
	public SpawnPosition spawnPosition;

	// Token: 0x040046EC RID: 18156
	public int team;

	// Token: 0x040046ED RID: 18157
	public int activeInGameMode;
}
