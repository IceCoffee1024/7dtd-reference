using System;

// Token: 0x02000CF2 RID: 3314
public static class ScopedChunkAccess
{
	// Token: 0x06006512 RID: 25874 RVA: 0x0027D05C File Offset: 0x0027B25C
	public static ScopedChunkReadAccess GetChunkReadAccess(ChunkCluster chunks, int x, int z)
	{
		return new ScopedChunkReadAccess(chunks.GetChunkSync(x, z));
	}

	// Token: 0x06006513 RID: 25875 RVA: 0x0027D06B File Offset: 0x0027B26B
	public static ScopedChunkWriteAccess GetChunkWriteAccess(ChunkCluster chunks, int x, int z)
	{
		return new ScopedChunkWriteAccess(chunks.GetChunkSync(x, z));
	}

	// Token: 0x06006514 RID: 25876 RVA: 0x0027D07A File Offset: 0x0027B27A
	public static ScopedChunkWriteAccess GetChunkWriteAccess(ChunkCluster chunks, long key)
	{
		return new ScopedChunkWriteAccess(chunks.GetChunkSync(key));
	}
}
