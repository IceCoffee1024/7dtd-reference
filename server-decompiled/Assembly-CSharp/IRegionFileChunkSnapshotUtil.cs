using System;

// Token: 0x02000BB3 RID: 2995
public interface IRegionFileChunkSnapshotUtil
{
	// Token: 0x06005A16 RID: 23062
	IRegionFileChunkSnapshot TakeSnapshot(Chunk chunk, bool saveIfUnchanged);

	// Token: 0x06005A17 RID: 23063
	void WriteSnapshot(IRegionFileChunkSnapshot snapshot, string dir, int chunkX, int chunkZ);

	// Token: 0x06005A18 RID: 23064
	Chunk LoadChunk(string dir, long key);

	// Token: 0x06005A19 RID: 23065
	void Free(IRegionFileChunkSnapshot snapshot);

	// Token: 0x06005A1A RID: 23066
	void Cleanup();
}
