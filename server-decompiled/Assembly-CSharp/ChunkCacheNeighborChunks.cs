using System;

// Token: 0x02000B32 RID: 2866
public class ChunkCacheNeighborChunks
{
	// Token: 0x060055F3 RID: 22003 RVA: 0x002106AC File Offset: 0x0020E8AC
	public ChunkCacheNeighborChunks(IChunkAccess _chunkAccess)
	{
		IChunk[,] array = new Chunk[3, 3];
		this.chunks = array;
		base..ctor();
		this.chunkAccess = _chunkAccess;
	}

	// Token: 0x060055F4 RID: 22004 RVA: 0x002106D8 File Offset: 0x0020E8D8
	public void Init(IChunk _chunk, IChunk[] _chunkArr)
	{
		this[0, 0] = _chunk;
		this[-1, 0] = _chunkArr[1];
		this[1, 0] = _chunkArr[0];
		this[0, -1] = _chunkArr[3];
		this[0, 1] = _chunkArr[2];
		this[-1, -1] = _chunkArr[5];
		this[1, -1] = _chunkArr[7];
		this[-1, 1] = _chunkArr[6];
		this[1, 1] = _chunkArr[4];
	}

	// Token: 0x060055F5 RID: 22005 RVA: 0x00210746 File Offset: 0x0020E946
	public void Clear()
	{
		Array.Clear(this.chunks, 0, this.chunks.GetLength(0) * this.chunks.GetLength(1));
	}

	// Token: 0x1700094E RID: 2382
	public IChunk this[int x, int y]
	{
		get
		{
			return this.chunks[x + 1, y + 1];
		}
		set
		{
			this.chunks[x + 1, y + 1] = value;
		}
	}

	// Token: 0x040042C8 RID: 17096
	[PublicizedFrom(EAccessModifier.Private)]
	public IChunk[,] chunks;

	// Token: 0x040042C9 RID: 17097
	[PublicizedFrom(EAccessModifier.Private)]
	public IChunkAccess chunkAccess;
}
