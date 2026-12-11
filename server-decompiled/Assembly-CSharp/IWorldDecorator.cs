using System;

// Token: 0x02000C64 RID: 3172
public interface IWorldDecorator
{
	// Token: 0x0600600C RID: 24588
	void DecorateChunkOverlapping(World _world, Chunk chunk, Chunk cXp1Z, Chunk cXZp1, Chunk cXp1Zp1, int seed);
}
