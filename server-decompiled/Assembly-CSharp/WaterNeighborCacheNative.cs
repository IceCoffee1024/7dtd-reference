using System;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;

// Token: 0x02000CE7 RID: 3303
public struct WaterNeighborCacheNative
{
	// Token: 0x060064E0 RID: 25824 RVA: 0x0027B458 File Offset: 0x00279658
	public static WaterNeighborCacheNative InitializeCache(UnsafeParallelHashMap<ChunkKey, WaterDataHandle> _handles)
	{
		return new WaterNeighborCacheNative
		{
			waterDataHandles = _handles
		};
	}

	// Token: 0x060064E1 RID: 25825 RVA: 0x0027B476 File Offset: 0x00279676
	public void SetChunk(ChunkKey _chunk)
	{
		this.chunkKey = _chunk;
		this.center = this.waterDataHandles[_chunk];
	}

	// Token: 0x060064E2 RID: 25826 RVA: 0x0027B491 File Offset: 0x00279691
	public void SetVoxel(int _x, int _y, int _z)
	{
		this.voxelX = _x;
		this.voxelY = _y;
		this.voxelZ = _z;
	}

	// Token: 0x060064E3 RID: 25827 RVA: 0x0027B4A8 File Offset: 0x002796A8
	public bool TryGetNeighbor(int2 _xzOffset, out ChunkKey _chunkKey, out WaterDataHandle _dataHandle, out int _x, out int _y, out int _z)
	{
		_x = this.voxelX + _xzOffset.x;
		_y = this.voxelY;
		_z = this.voxelZ + _xzOffset.y;
		if (!WaterUtils.IsVoxelOutsideChunk(_x, _z))
		{
			_chunkKey = this.chunkKey;
			_dataHandle = this.center;
			return true;
		}
		int num = _x & 15;
		int num2 = _z & 15;
		int num3 = this.chunkKey.x + (_x - num) / 16;
		int num4 = this.chunkKey.z + (_z - num2) / 16;
		_chunkKey = new ChunkKey(num3, num4);
		if (this.waterDataHandles.TryGetValue(_chunkKey, out _dataHandle))
		{
			_x = num;
			_z = num2;
			return true;
		}
		_chunkKey = default(ChunkKey);
		_dataHandle = default(WaterDataHandle);
		return false;
	}

	// Token: 0x04004EA9 RID: 20137
	public static readonly int2 X_NEG = new int2(-1, 0);

	// Token: 0x04004EAA RID: 20138
	public static readonly int2 X_POS = new int2(1, 0);

	// Token: 0x04004EAB RID: 20139
	public static readonly int2 Z_NEG = new int2(0, -1);

	// Token: 0x04004EAC RID: 20140
	public static readonly int2 Z_POS = new int2(0, 1);

	// Token: 0x04004EAD RID: 20141
	[PublicizedFrom(EAccessModifier.Private)]
	public UnsafeParallelHashMap<ChunkKey, WaterDataHandle> waterDataHandles;

	// Token: 0x04004EAE RID: 20142
	public ChunkKey chunkKey;

	// Token: 0x04004EAF RID: 20143
	public int voxelX;

	// Token: 0x04004EB0 RID: 20144
	public int voxelY;

	// Token: 0x04004EB1 RID: 20145
	public int voxelZ;

	// Token: 0x04004EB2 RID: 20146
	public WaterDataHandle center;
}
