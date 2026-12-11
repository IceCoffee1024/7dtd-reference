using System;

// Token: 0x02000BB2 RID: 2994
public interface IRegionFileChunkSnapshot
{
	// Token: 0x17000997 RID: 2455
	// (get) Token: 0x06005A12 RID: 23058
	long Size { get; }

	// Token: 0x06005A13 RID: 23059
	void Update(Chunk chunk, bool saveIfUnchanged);

	// Token: 0x06005A14 RID: 23060
	void Write(RegionFileChunkWriter writer, string dir, int chunkX, int chunkZ);

	// Token: 0x06005A15 RID: 23061
	void Reset();
}
