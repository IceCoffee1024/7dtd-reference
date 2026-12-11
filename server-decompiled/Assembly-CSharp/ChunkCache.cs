using System;

// Token: 0x02000B2F RID: 2863
public class ChunkCache : IBlockAccess
{
	// Token: 0x060055D1 RID: 21969 RVA: 0x0020FD3C File Offset: 0x0020DF3C
	public ChunkCache(int _dim)
	{
		this.chunkArray = new Chunk[_dim, _dim];
	}

	// Token: 0x060055D2 RID: 21970 RVA: 0x0020FD54 File Offset: 0x0020DF54
	public void Init(World world, int x, int y, int z, int sx, int sy, int sz)
	{
		this.worldObj = world;
		this.chunkX = x >> 4;
		this.chunkZ = z >> 4;
		int num = sx >> 4;
		int num2 = sz >> 4;
		for (int i = this.chunkX; i <= num; i++)
		{
			for (int j = this.chunkZ; j <= num2; j++)
			{
				Chunk chunkSync = world.ChunkCache.GetChunkSync(i, j);
				if (chunkSync != null)
				{
					this.chunkArray[i - this.chunkX, j - this.chunkZ] = chunkSync;
				}
			}
		}
	}

	// Token: 0x060055D3 RID: 21971 RVA: 0x0020FDD7 File Offset: 0x0020DFD7
	public void Clear()
	{
		Array.Clear(this.chunkArray, 0, this.chunkArray.GetLength(0) * this.chunkArray.GetLength(1));
	}

	// Token: 0x060055D4 RID: 21972 RVA: 0x0020FDFE File Offset: 0x0020DFFE
	[PublicizedFrom(EAccessModifier.Private)]
	public bool IsChunkValid(Chunk _chunk)
	{
		return _chunk != null && _chunk.IsInitialized;
	}

	// Token: 0x060055D5 RID: 21973 RVA: 0x0020FE0C File Offset: 0x0020E00C
	[PublicizedFrom(EAccessModifier.Private)]
	public bool TryGetChunk(int _cX, int _cY, out Chunk _chunk)
	{
		int num = _cX - this.chunkX;
		int num2 = _cY - this.chunkZ;
		Chunk chunk;
		if (num < 0 || num >= this.chunkArray.GetLength(0) || num2 < 0 || num2 >= this.chunkArray.GetLength(1))
		{
			chunk = this.worldObj.ChunkCache.GetChunkSync(_cX, _cY);
		}
		else
		{
			chunk = this.chunkArray[num, num2];
		}
		if (!this.IsChunkValid(chunk))
		{
			_chunk = null;
			return false;
		}
		_chunk = chunk;
		return true;
	}

	// Token: 0x060055D6 RID: 21974 RVA: 0x0020FE88 File Offset: 0x0020E088
	public BlockValue GetBlock(int _x, int _y, int _z)
	{
		if (_y < 0)
		{
			return BlockValue.Air;
		}
		if (_y >= 256)
		{
			return BlockValue.Air;
		}
		Chunk chunk;
		if (!this.TryGetChunk(World.toChunkXZ(_x), World.toChunkXZ(_z), out chunk))
		{
			return BlockValue.Air;
		}
		return chunk.GetBlock(_x & 15, _y, _z & 15);
	}

	// Token: 0x060055D7 RID: 21975 RVA: 0x001B4190 File Offset: 0x001B2390
	public BlockValue GetBlock(Vector3i pos)
	{
		return IBlockAccess.DefaultGetBlock(this, pos);
	}

	// Token: 0x060055D8 RID: 21976 RVA: 0x001B4199 File Offset: 0x001B2399
	public BlockValue GetBlock(BlockValueRef bvRef)
	{
		return IBlockAccess.DefaultGetBlock(this, bvRef);
	}

	// Token: 0x060055D9 RID: 21977 RVA: 0x0020FED8 File Offset: 0x0020E0D8
	public PropValue GetProp(int chunkX, int chunkZ, int propId)
	{
		Chunk chunk;
		if (!this.TryGetChunk(chunkX, chunkZ, out chunk))
		{
			return PropValue.AIR;
		}
		return chunk.GetProp(chunkX, chunkZ, propId);
	}

	// Token: 0x060055DA RID: 21978 RVA: 0x0020FF00 File Offset: 0x0020E100
	public PropValue GetProp(long chunkKey, int propId)
	{
		return this.GetProp(WorldChunkCache.extractX(chunkKey), WorldChunkCache.extractZ(chunkKey), propId);
	}

	// Token: 0x060055DB RID: 21979 RVA: 0x001B4325 File Offset: 0x001B2525
	public PropValue GetProp(Vector2i chunkPos, int propId)
	{
		return IBlockAccess.DefaultGetProp(this, chunkPos, propId);
	}

	// Token: 0x060055DC RID: 21980 RVA: 0x001B432F File Offset: 0x001B252F
	public PropValue GetProp(PropRef propRef)
	{
		return IBlockAccess.DefaultGetProp(this, propRef);
	}

	// Token: 0x040042BD RID: 17085
	[PublicizedFrom(EAccessModifier.Private)]
	public int chunkX;

	// Token: 0x040042BE RID: 17086
	[PublicizedFrom(EAccessModifier.Private)]
	public int chunkZ;

	// Token: 0x040042BF RID: 17087
	[PublicizedFrom(EAccessModifier.Private)]
	public Chunk[,] chunkArray;

	// Token: 0x040042C0 RID: 17088
	[PublicizedFrom(EAccessModifier.Private)]
	public World worldObj;
}
