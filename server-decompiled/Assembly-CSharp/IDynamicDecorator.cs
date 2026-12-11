using System;

// Token: 0x02000B68 RID: 2920
public interface IDynamicDecorator
{
	// Token: 0x0600581C RID: 22556
	void DecorateChunk(World _world, Chunk _chunk);

	// Token: 0x0600581D RID: 22557
	void Cleanup();
}
