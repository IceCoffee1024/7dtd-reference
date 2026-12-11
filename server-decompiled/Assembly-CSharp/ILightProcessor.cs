using System;

// Token: 0x02000B70 RID: 2928
public interface ILightProcessor
{
	// Token: 0x0600583E RID: 22590
	void LightChunk(Chunk _chunk);

	// Token: 0x0600583F RID: 22591
	void GenerateSunlight(Chunk chunk, bool bSpreadLight);

	// Token: 0x06005840 RID: 22592
	void SpreadLight(Chunk c, int blockX, int blockY, int blockZ, byte lightValue, Chunk.LIGHT_TYPE type, bool bSetAtStarterPos = true);

	// Token: 0x06005841 RID: 22593
	void UnspreadLight(Chunk c, int x, int y, int z, byte lightValue, Chunk.LIGHT_TYPE type);

	// Token: 0x06005842 RID: 22594
	void RefreshSunlightAtLocalPos(Chunk c, int x, int y, bool _isSpread);

	// Token: 0x06005843 RID: 22595
	byte RefreshLightAtLocalPos(Chunk c, int x, int y, int z, Chunk.LIGHT_TYPE type);
}
