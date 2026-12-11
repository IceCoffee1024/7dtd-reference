using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000B1D RID: 2845
public interface IChunk : IBlockAccess
{
	// Token: 0x17000937 RID: 2359
	// (get) Token: 0x0600542E RID: 21550
	// (set) Token: 0x0600542F RID: 21551
	int X { get; set; }

	// Token: 0x17000938 RID: 2360
	// (get) Token: 0x06005430 RID: 21552
	int Y { get; }

	// Token: 0x17000939 RID: 2361
	// (get) Token: 0x06005431 RID: 21553
	// (set) Token: 0x06005432 RID: 21554
	int Z { get; set; }

	// Token: 0x1700093A RID: 2362
	// (get) Token: 0x06005433 RID: 21555
	// (set) Token: 0x06005434 RID: 21556
	Vector3i ChunkPos { get; set; }

	// Token: 0x06005435 RID: 21557
	bool GetAvailable();

	// Token: 0x06005436 RID: 21558
	BlockValue GetBlockNoDamage(int _x, int _y, int _z);

	// Token: 0x06005437 RID: 21559
	void GetBlockColumn(int _x, int _y, int _z, BlockValue[] _blocks);

	// Token: 0x06005438 RID: 21560
	bool IsOnlyTerrain(int _y);

	// Token: 0x06005439 RID: 21561
	bool IsOnlyTerrainLayer(int _idx);

	// Token: 0x0600543A RID: 21562
	bool IsEmpty();

	// Token: 0x0600543B RID: 21563
	bool IsEmpty(int _y);

	// Token: 0x0600543C RID: 21564
	bool IsEmptyLayer(int _idx);

	// Token: 0x0600543D RID: 21565
	byte GetStability(int _x, int _y, int _z);

	// Token: 0x0600543E RID: 21566
	void SetStability(int _x, int _y, int _z, byte _v);

	// Token: 0x0600543F RID: 21567
	byte GetLight(int x, int y, int z, Chunk.LIGHT_TYPE type);

	// Token: 0x06005440 RID: 21568
	int GetLightValue(int x, int y, int z, int _darknessV);

	// Token: 0x06005441 RID: 21569
	float GetLightBrightness(int x, int y, int z, int _ss);

	// Token: 0x06005442 RID: 21570
	Vector3i GetWorldPos();

	// Token: 0x06005443 RID: 21571
	byte GetHeight(int _blockOffset);

	// Token: 0x06005444 RID: 21572
	byte GetHeight(int _x, int _z);

	// Token: 0x06005445 RID: 21573
	sbyte GetDensity(int _x, int _y, int _z);

	// Token: 0x06005446 RID: 21574
	bool HasSameDensityValue(int _y);

	// Token: 0x06005447 RID: 21575
	sbyte GetSameDensityValue(int _y);

	// Token: 0x06005448 RID: 21576
	int GetBlockFaceTexture(int _x, int _y, int _z, BlockFace _blockFace, int channel);

	// Token: 0x06005449 RID: 21577
	long GetTextureFull(int _x, int _y, int _z, int channel = 0);

	// Token: 0x0600544A RID: 21578 RVA: 0x00206124 File Offset: 0x00204324
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	TextureFullArray GetTextureFullArray(int _x, int _y, int _z)
	{
		TextureFullArray textureFullArray;
		for (int i = 0; i < 1; i++)
		{
			textureFullArray[i] = this.GetTextureFull(_x, _y, _z, i);
		}
		return textureFullArray;
	}

	// Token: 0x0600544B RID: 21579
	BlockEntityData GetBlockEntity(Vector3i _blockPos);

	// Token: 0x0600544C RID: 21580
	BlockEntityData GetBlockEntity(Transform _transform);

	// Token: 0x0600544D RID: 21581
	void SetTopSoilBroken(int _x, int _z);

	// Token: 0x0600544E RID: 21582
	bool IsTopSoil(int _x, int _z);

	// Token: 0x0600544F RID: 21583
	byte GetTerrainHeight(int _x, int _z);

	// Token: 0x06005450 RID: 21584
	WaterValue GetWater(int _x, int _y, int _z);

	// Token: 0x06005451 RID: 21585
	bool IsWater(int _x, int _y, int _z);

	// Token: 0x06005452 RID: 21586
	bool IsAir(int _x, int _y, int _z);
}
