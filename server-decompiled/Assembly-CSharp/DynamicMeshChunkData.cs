using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;

// Token: 0x02000364 RID: 868
public class DynamicMeshChunkData
{
	// Token: 0x170002EF RID: 751
	// (get) Token: 0x06001919 RID: 6425 RVA: 0x0008D9D2 File Offset: 0x0008BBD2
	// (set) Token: 0x0600191A RID: 6426 RVA: 0x0008D9DA File Offset: 0x0008BBDA
	public int X { get; set; }

	// Token: 0x170002F0 RID: 752
	// (get) Token: 0x0600191B RID: 6427 RVA: 0x0008D9E3 File Offset: 0x0008BBE3
	// (set) Token: 0x0600191C RID: 6428 RVA: 0x0008D9EB File Offset: 0x0008BBEB
	public int OffsetY { get; set; }

	// Token: 0x170002F1 RID: 753
	// (get) Token: 0x0600191D RID: 6429 RVA: 0x0008D9F4 File Offset: 0x0008BBF4
	// (set) Token: 0x0600191E RID: 6430 RVA: 0x0008D9FC File Offset: 0x0008BBFC
	public int Z { get; set; }

	// Token: 0x170002F2 RID: 754
	// (get) Token: 0x0600191F RID: 6431 RVA: 0x0008DA05 File Offset: 0x0008BC05
	// (set) Token: 0x06001920 RID: 6432 RVA: 0x0008DA0D File Offset: 0x0008BC0D
	public int UpdateTime { get; set; }

	// Token: 0x170002F3 RID: 755
	// (get) Token: 0x06001921 RID: 6433 RVA: 0x0008DA16 File Offset: 0x0008BC16
	// (set) Token: 0x06001922 RID: 6434 RVA: 0x0008DA1E File Offset: 0x0008BC1E
	public byte MainBiome { get; set; }

	// Token: 0x170002F4 RID: 756
	// (get) Token: 0x06001923 RID: 6435 RVA: 0x0008DA27 File Offset: 0x0008BC27
	// (set) Token: 0x06001924 RID: 6436 RVA: 0x0008DA2F File Offset: 0x0008BC2F
	public int EndY { get; set; }

	// Token: 0x170002F5 RID: 757
	// (get) Token: 0x06001925 RID: 6437 RVA: 0x0008DA38 File Offset: 0x0008BC38
	// (set) Token: 0x06001926 RID: 6438 RVA: 0x0008DA40 File Offset: 0x0008BC40
	public List<byte> TerrainHeight { get; set; } = new List<byte>();

	// Token: 0x170002F6 RID: 758
	// (get) Token: 0x06001927 RID: 6439 RVA: 0x0008DA49 File Offset: 0x0008BC49
	// (set) Token: 0x06001928 RID: 6440 RVA: 0x0008DA51 File Offset: 0x0008BC51
	public List<byte> Height { get; set; } = new List<byte>();

	// Token: 0x170002F7 RID: 759
	// (get) Token: 0x06001929 RID: 6441 RVA: 0x0008DA5A File Offset: 0x0008BC5A
	// (set) Token: 0x0600192A RID: 6442 RVA: 0x0008DA62 File Offset: 0x0008BC62
	public List<byte> TopSoil { get; set; } = new List<byte>();

	// Token: 0x170002F8 RID: 760
	// (get) Token: 0x0600192B RID: 6443 RVA: 0x0008DA6B File Offset: 0x0008BC6B
	// (set) Token: 0x0600192C RID: 6444 RVA: 0x0008DA73 File Offset: 0x0008BC73
	public List<uint> BlockRaw { get; set; } = new List<uint>();

	// Token: 0x170002F9 RID: 761
	// (get) Token: 0x0600192D RID: 6445 RVA: 0x0008DA7C File Offset: 0x0008BC7C
	// (set) Token: 0x0600192E RID: 6446 RVA: 0x0008DA84 File Offset: 0x0008BC84
	public List<sbyte> Densities { get; set; } = new List<sbyte>();

	// Token: 0x170002FA RID: 762
	// (get) Token: 0x0600192F RID: 6447 RVA: 0x0008DA8D File Offset: 0x0008BC8D
	// (set) Token: 0x06001930 RID: 6448 RVA: 0x0008DA95 File Offset: 0x0008BC95
	public List<long> Textures { get; set; } = new List<long>();

	// Token: 0x170002FB RID: 763
	// (get) Token: 0x06001931 RID: 6449 RVA: 0x0008DA9E File Offset: 0x0008BC9E
	public int TotalBlocks
	{
		get
		{
			return Math.Min((this.EndY - this.OffsetY + 1) * 256, this.BlockRaw.Count);
		}
	}

	// Token: 0x06001932 RID: 6450 RVA: 0x0008DAC5 File Offset: 0x0008BCC5
	public DynamicMeshChunkData.ChunkNeighbourData GetNeighbourData(int x, int z)
	{
		return this._neighbours[x + 1, z + 1];
	}

	// Token: 0x06001933 RID: 6451 RVA: 0x0008DAD8 File Offset: 0x0008BCD8
	public void SetNeighbourData(int x, int z, DynamicMeshChunkData.ChunkNeighbourData data)
	{
		this._neighbours[x + 1, z + 1] = data;
	}

	// Token: 0x06001934 RID: 6452 RVA: 0x0008DAEC File Offset: 0x0008BCEC
	public void Copy(DynamicMeshChunkData other)
	{
		if (other == null)
		{
			return;
		}
		this.Reset();
		this.X = other.X;
		this.OffsetY = other.OffsetY;
		this.MinTerrainHeight = other.MinTerrainHeight;
		this.Z = other.Z;
		this.UpdateTime = other.UpdateTime;
		this.EndY = other.EndY;
		this.MainBiome = other.MainBiome;
		this.TerrainHeight.AddRange(other.TerrainHeight);
		this.Height.AddRange(other.Height);
		this.TopSoil.AddRange(other.TopSoil);
		int totalBlocks = other.TotalBlocks;
		for (int i = 0; i < totalBlocks; i++)
		{
			this.BlockRaw.Add(other.BlockRaw[i]);
		}
		this.Densities.AddRange(other.Densities);
		this.Textures.AddRange(other.Textures);
		for (int j = -1; j < 2; j++)
		{
			for (int k = -1; k < 2; k++)
			{
				if (j != 0 || k != 0)
				{
					this.GetNeighbourData(j, k).Copy(other.GetNeighbourData(j, k));
				}
			}
		}
	}

	// Token: 0x06001935 RID: 6453 RVA: 0x0008DC0C File Offset: 0x0008BE0C
	public static DynamicMeshChunkData LoadFromStream(MemoryStream stream)
	{
		stream.Position = 0L;
		DynamicMeshChunkData fromCache = DynamicMeshChunkData.GetFromCache("_LoadStream_");
		using (PooledBinaryReader pooledBinaryReader = MemoryPools.poolBinaryReader.AllocSync(false))
		{
			pooledBinaryReader.SetBaseStream(stream);
			fromCache.Read(pooledBinaryReader);
		}
		return fromCache;
	}

	// Token: 0x06001936 RID: 6454 RVA: 0x0008DC64 File Offset: 0x0008BE64
	public void RecordCounts()
	{
		this.lastRaw = this.BlockRaw.Count;
		this.lastDen = this.Densities.Count;
		this.lastTex = this.Textures.Count;
	}

	// Token: 0x06001937 RID: 6455 RVA: 0x0008DC9C File Offset: 0x0008BE9C
	public void ClearPreviousLayers()
	{
		if (this.lastRaw > 0)
		{
			this.BlockRaw.RemoveRange(0, this.lastRaw);
		}
		if (this.lastDen > 0)
		{
			this.Densities.RemoveRange(0, this.lastDen);
		}
		if (this.lastTex > 0)
		{
			this.Textures.RemoveRange(0, this.lastTex);
		}
	}

	// Token: 0x06001938 RID: 6456 RVA: 0x0008DCFC File Offset: 0x0008BEFC
	public void Reset()
	{
		this.X = 0;
		this.OffsetY = 0;
		this.Z = 0;
		this.UpdateTime = 0;
		this.MainBiome = 0;
		this.EndY = 0;
		this.TerrainHeight.Clear();
		this.Height.Clear();
		this.TopSoil.Clear();
		this.BlockRaw.Clear();
		this.Densities.Clear();
		this.Textures.Clear();
		this.MinTerrainHeight = 500;
		this.GetNeighbourData(-1, -1).Clear();
		this.GetNeighbourData(-1, 0).Clear();
		this.GetNeighbourData(-1, 1).Clear();
		this.GetNeighbourData(1, 1).Clear();
		this.GetNeighbourData(1, 0).Clear();
		this.GetNeighbourData(1, -1).Clear();
		this.GetNeighbourData(0, -1).Clear();
		this.GetNeighbourData(0, 1).Clear();
	}

	// Token: 0x06001939 RID: 6457 RVA: 0x0008DDE8 File Offset: 0x0008BFE8
	public void SetTopSoil(byte[] soil)
	{
		this.TopSoil.AddRange(soil);
	}

	// Token: 0x0600193A RID: 6458 RVA: 0x0008DDF8 File Offset: 0x0008BFF8
	public int GetStreamSize()
	{
		int num = 81 + this.TerrainHeight.Count + this.Height.Count + this.TopSoil.Count + 4 * this.BlockRaw.Count + this.Densities.Count + 8 * this.Textures.Count;
		for (int i = -1; i < 2; i++)
		{
			for (int j = -1; j < 2; j++)
			{
				if (i != 0 || j != 0)
				{
					DynamicMeshChunkData.ChunkNeighbourData neighbourData = this.GetNeighbourData(i, j);
					num += 4 * neighbourData.BlockRaw.Count + neighbourData.Densities.Count + 8 * neighbourData.Textures.Count;
				}
			}
		}
		return num;
	}

	// Token: 0x0600193B RID: 6459 RVA: 0x0008DEA8 File Offset: 0x0008C0A8
	public void Write(BinaryWriter writer)
	{
		writer.Write(this.X);
		writer.Write(this.OffsetY);
		writer.Write(this.Z);
		writer.Write(this.EndY);
		writer.Write(this.MinTerrainHeight);
		writer.Write(this.UpdateTime);
		writer.Write(this.MainBiome);
		writer.Write(this.TerrainHeight.Count);
		foreach (byte b in this.TerrainHeight)
		{
			writer.Write(b);
		}
		writer.Write(this.Height.Count);
		foreach (byte b2 in this.Height)
		{
			writer.Write(b2);
		}
		writer.Write(this.TopSoil.Count);
		foreach (byte b3 in this.TopSoil)
		{
			writer.Write(b3);
		}
		int totalBlocks = this.TotalBlocks;
		writer.Write(totalBlocks);
		for (int i = 0; i < totalBlocks; i++)
		{
			writer.Write(this.BlockRaw[i]);
		}
		writer.Write(this.Densities.Count);
		foreach (sbyte b4 in this.Densities)
		{
			writer.Write(b4);
		}
		writer.Write(this.Textures.Count);
		foreach (long num in this.Textures)
		{
			writer.Write(num);
		}
		for (int j = -1; j < 2; j++)
		{
			for (int k = -1; k < 2; k++)
			{
				if (j != 0 || k != 0)
				{
					this.GetNeighbourData(j, k).Write(writer);
				}
			}
		}
	}

	// Token: 0x0600193C RID: 6460 RVA: 0x0008E120 File Offset: 0x0008C320
	public void Read(PooledBinaryReader reader)
	{
		this.X = reader.ReadInt32();
		this.OffsetY = reader.ReadInt32();
		this.Z = reader.ReadInt32();
		this.EndY = reader.ReadInt32();
		this.MinTerrainHeight = reader.ReadInt32();
		this.UpdateTime = reader.ReadInt32();
		this.MainBiome = reader.ReadByte();
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			this.TerrainHeight.Add(reader.ReadByte());
		}
		num = reader.ReadInt32();
		for (int j = 0; j < num; j++)
		{
			this.Height.Add(reader.ReadByte());
		}
		num = reader.ReadInt32();
		for (int k = 0; k < num; k++)
		{
			this.TopSoil.Add(reader.ReadByte());
		}
		num = reader.ReadInt32();
		for (int l = 0; l < num; l++)
		{
			this.BlockRaw.Add(reader.ReadUInt32());
		}
		num = reader.ReadInt32();
		for (int m = 0; m < num; m++)
		{
			this.Densities.Add(reader.ReadSByte());
		}
		num = reader.ReadInt32();
		for (int n = 0; n < num; n++)
		{
			this.Textures.Add(reader.ReadInt64());
		}
		for (int num2 = -1; num2 < 2; num2++)
		{
			for (int num3 = -1; num3 < 2; num3++)
			{
				if (num2 != 0 || num3 != 0)
				{
					this.GetNeighbourData(num2, num3).Read(reader);
				}
			}
		}
	}

	// Token: 0x0600193D RID: 6461 RVA: 0x0008E2A0 File Offset: 0x0008C4A0
	public void ApplyToChunk(Chunk chunk, ChunkCacheNeighborChunks cacheNeighbourChunks)
	{
		int num = 0;
		chunk.X = this.X;
		chunk.Z = this.Z;
		chunk.SetTopSoil(this.TopSoil);
		for (int i = 0; i < 16; i++)
		{
			for (int j = 0; j < 16; j++)
			{
				chunk.SetHeight(i, j, this.Height[num]);
				chunk.SetTerrainHeight(i, j, this.TerrainHeight[num++]);
			}
		}
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		BlockValue blockValue = default(BlockValue);
		for (int k = 0; k < 256; k++)
		{
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 16; j++)
				{
					chunk.SetLight(i, k, j, 15, Chunk.LIGHT_TYPE.SUN);
					if (k < this.OffsetY - 1 || k >= this.EndY)
					{
						chunk.SetBlockRaw(i, k, j, BlockValue.Air);
						chunk.SetDensity(i, k, j, MarchingCubes.DensityAir);
						chunk.SetTextureFull(i, k, j, 0L, 0);
					}
					else
					{
						blockValue.rawData = this.BlockRaw[num2];
						bool flag;
						if (flag = DynamicMeshSettings.UseImposterValues && DynamicMeshBlockSwap.BlockSwaps.TryGetValue(blockValue.type, out num4))
						{
							if (num4 == 0)
							{
								blockValue.rawData = 0U;
								num3++;
							}
							else
							{
								blockValue.type = num4;
							}
						}
						if (blockValue.rawData == 0U)
						{
							chunk.SetBlockRaw(i, k, j, BlockValue.Air);
							chunk.SetDensity(i, k, j, MarchingCubes.DensityAir);
							chunk.SetTextureFull(i, k, j, 0L, 0);
						}
						else
						{
							long num5 = (Block.list[blockValue.type].shape.IsTerrain() ? 0L : this.Textures[num3]);
							if (flag)
							{
								long num6;
								DynamicMeshBlockSwap.TextureSwaps.TryGetValue(num4, out num6);
								if (num5 == 0L && num6 != 0L)
								{
									num5 = num6 | (num6 << 8) | (num6 << 16) | (num6 << 24) | (num6 << 32) | (num6 << 40);
								}
							}
							chunk.SetBlockRaw(i, k, j, blockValue);
							chunk.SetDensity(i, k, j, this.Densities[num3]);
							chunk.SetTextureFull(i, k, j, num5, 0);
							num3++;
						}
						num2++;
					}
				}
			}
		}
		this.SetXNeighbour(15, (Chunk)cacheNeighbourChunks[-1, 0], this.GetNeighbourData(-1, 0));
		this.SetXNeighbour(0, (Chunk)cacheNeighbourChunks[1, 0], this.GetNeighbourData(1, 0));
		this.SetZNeighbour(15, (Chunk)cacheNeighbourChunks[0, -1], this.GetNeighbourData(0, -1));
		this.SetZNeighbour(0, (Chunk)cacheNeighbourChunks[0, 1], this.GetNeighbourData(0, 1));
		this.SetNeighbourCorner(15, 15, (Chunk)cacheNeighbourChunks[-1, -1], this.GetNeighbourData(-1, -1));
		this.SetNeighbourCorner(0, 15, (Chunk)cacheNeighbourChunks[1, -1], this.GetNeighbourData(1, -1));
		this.SetNeighbourCorner(15, 0, (Chunk)cacheNeighbourChunks[-1, 1], this.GetNeighbourData(-1, 1));
		this.SetNeighbourCorner(0, 0, (Chunk)cacheNeighbourChunks[1, 1], this.GetNeighbourData(1, 1));
	}

	// Token: 0x0600193E RID: 6462 RVA: 0x0008E5CC File Offset: 0x0008C7CC
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetNeighbourCorner(int x, int z, Chunk chunk, DynamicMeshChunkData.ChunkNeighbourData data)
	{
		BlockValue blockValue = new BlockValue(0U);
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < 256; i++)
		{
			blockValue.rawData = data.BlockRaw[num];
			num++;
			chunk.SetBlockRaw(x, i, z, blockValue);
			if (blockValue.rawData != 0U)
			{
				chunk.SetDensity(x, i, z, data.Densities[num2]);
				chunk.SetTextureFull(x, i, z, (long)data.Densities[num2], 0);
				num2++;
			}
			else
			{
				chunk.SetDensity(x, i, z, MarchingCubes.DensityAir);
				chunk.SetTextureFull(x, i, z, 0L, 0);
			}
		}
	}

	// Token: 0x0600193F RID: 6463 RVA: 0x0008E674 File Offset: 0x0008C874
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetXNeighbour(int x, Chunk chunk, DynamicMeshChunkData.ChunkNeighbourData data)
	{
		BlockValue blockValue = new BlockValue(0U);
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < 256; i++)
		{
			for (int j = 0; j < 16; j++)
			{
				blockValue.rawData = data.BlockRaw[num];
				num++;
				chunk.SetBlockRaw(x, i, j, blockValue);
				if (blockValue.rawData != 0U)
				{
					chunk.SetDensity(x, i, j, data.Densities[num2]);
					chunk.SetTextureFull(x, i, j, (long)data.Densities[num2], 0);
					num2++;
				}
				else
				{
					chunk.SetDensity(x, i, j, MarchingCubes.DensityAir);
					chunk.SetTextureFull(x, i, j, 0L, 0);
				}
			}
		}
	}

	// Token: 0x06001940 RID: 6464 RVA: 0x0008E738 File Offset: 0x0008C938
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetZNeighbour(int z, Chunk chunk, DynamicMeshChunkData.ChunkNeighbourData data)
	{
		BlockValue blockValue = new BlockValue(0U);
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < 256; i++)
		{
			for (int j = 0; j < 16; j++)
			{
				blockValue.rawData = data.BlockRaw[num];
				num++;
				chunk.SetBlockRaw(j, i, z, blockValue);
				if (blockValue.rawData != 0U)
				{
					chunk.SetDensity(j, i, z, data.Densities[num2]);
					chunk.SetTextureFull(j, i, z, (long)data.Densities[num2], 0);
					num2++;
				}
				else
				{
					chunk.SetDensity(j, i, z, MarchingCubes.DensityAir);
					chunk.SetTextureFull(j, i, z, 0L, 0);
				}
			}
		}
	}

	// Token: 0x06001941 RID: 6465 RVA: 0x0008E7FC File Offset: 0x0008C9FC
	public static DynamicMeshChunkData GetFromCache(string debug)
	{
		DynamicMeshChunkData dynamicMeshChunkData;
		if (!DynamicMeshChunkData.Cache.TryDequeue(out dynamicMeshChunkData))
		{
			dynamicMeshChunkData = DynamicMeshChunkData.Creates();
		}
		DynamicMeshChunkData.ActiveDataItems++;
		return dynamicMeshChunkData;
	}

	// Token: 0x06001942 RID: 6466 RVA: 0x0008E82A File Offset: 0x0008CA2A
	public static void AddToCache(DynamicMeshChunkData data, string debug)
	{
		data.Reset();
		DynamicMeshChunkData.Cache.Enqueue(data);
		DynamicMeshChunkData.ActiveDataItems--;
	}

	// Token: 0x06001943 RID: 6467 RVA: 0x0008E84C File Offset: 0x0008CA4C
	public static DynamicMeshChunkData Creates()
	{
		DynamicMeshChunkData dynamicMeshChunkData = new DynamicMeshChunkData
		{
			BlockRaw = new List<uint>(),
			Densities = new List<sbyte>(),
			Textures = new List<long>(),
			TopSoil = new List<byte>(32),
			Height = new List<byte>(256),
			TerrainHeight = new List<byte>(256)
		};
		for (int i = -1; i < 2; i++)
		{
			for (int j = -1; j < 2; j++)
			{
				if (i != 0 || j != 0)
				{
					dynamicMeshChunkData.SetNeighbourData(i, j, DynamicMeshChunkData.ChunkNeighbourData.Create());
				}
			}
		}
		return dynamicMeshChunkData;
	}

	// Token: 0x0400100F RID: 4111
	public int MinTerrainHeight;

	// Token: 0x04001010 RID: 4112
	[PublicizedFrom(EAccessModifier.Private)]
	public DynamicMeshChunkData.ChunkNeighbourData[,] _neighbours = new DynamicMeshChunkData.ChunkNeighbourData[3, 3];

	// Token: 0x04001011 RID: 4113
	[PublicizedFrom(EAccessModifier.Private)]
	public int lastRaw;

	// Token: 0x04001012 RID: 4114
	[PublicizedFrom(EAccessModifier.Private)]
	public int lastDen;

	// Token: 0x04001013 RID: 4115
	[PublicizedFrom(EAccessModifier.Private)]
	public int lastTex;

	// Token: 0x04001014 RID: 4116
	public static int ActiveDataItems = 0;

	// Token: 0x04001015 RID: 4117
	public static ConcurrentQueue<DynamicMeshChunkData> Cache = new ConcurrentQueue<DynamicMeshChunkData>();

	// Token: 0x02000365 RID: 869
	public class ChunkNeighbourData
	{
		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06001946 RID: 6470 RVA: 0x0008E950 File Offset: 0x0008CB50
		// (set) Token: 0x06001947 RID: 6471 RVA: 0x0008E958 File Offset: 0x0008CB58
		public List<uint> BlockRaw { get; set; }

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06001948 RID: 6472 RVA: 0x0008E961 File Offset: 0x0008CB61
		// (set) Token: 0x06001949 RID: 6473 RVA: 0x0008E969 File Offset: 0x0008CB69
		public List<sbyte> Densities { get; set; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x0600194A RID: 6474 RVA: 0x0008E972 File Offset: 0x0008CB72
		// (set) Token: 0x0600194B RID: 6475 RVA: 0x0008E97A File Offset: 0x0008CB7A
		public List<long> Textures { get; set; }

		// Token: 0x0600194C RID: 6476 RVA: 0x0008E983 File Offset: 0x0008CB83
		public void Clear()
		{
			this.BlockRaw.Clear();
			this.Densities.Clear();
			this.Textures.Clear();
		}

		// Token: 0x0600194D RID: 6477 RVA: 0x0008E9A6 File Offset: 0x0008CBA6
		public void SetData(uint blockraw, sbyte density, long texture)
		{
			this.BlockRaw.Add(blockraw);
			if (blockraw == 0U)
			{
				return;
			}
			this.Densities.Add(density);
			this.Textures.Add(texture);
		}

		// Token: 0x0600194E RID: 6478 RVA: 0x0008E9D0 File Offset: 0x0008CBD0
		public void Copy(DynamicMeshChunkData.ChunkNeighbourData other)
		{
			this.BlockRaw.Clear();
			this.Densities.Clear();
			this.Textures.Clear();
			this.BlockRaw.AddRange(other.BlockRaw);
			this.Densities.AddRange(other.Densities);
			this.Textures.AddRange(other.Textures);
		}

		// Token: 0x0600194F RID: 6479 RVA: 0x0008EA34 File Offset: 0x0008CC34
		public void Write(BinaryWriter writer)
		{
			writer.Write(this.BlockRaw.Count);
			foreach (uint num in this.BlockRaw)
			{
				writer.Write(num);
			}
			writer.Write(this.Densities.Count);
			foreach (sbyte b in this.Densities)
			{
				writer.Write(b);
			}
			writer.Write(this.Textures.Count);
			foreach (long num2 in this.Textures)
			{
				writer.Write(num2);
			}
		}

		// Token: 0x06001950 RID: 6480 RVA: 0x0008EB44 File Offset: 0x0008CD44
		public void Read(PooledBinaryReader reader)
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				this.BlockRaw.Add(reader.ReadUInt32());
			}
			num = reader.ReadInt32();
			for (int j = 0; j < num; j++)
			{
				this.Densities.Add(reader.ReadSByte());
			}
			num = reader.ReadInt32();
			for (int k = 0; k < num; k++)
			{
				this.Textures.Add(reader.ReadInt64());
			}
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x0008EBBD File Offset: 0x0008CDBD
		public static DynamicMeshChunkData.ChunkNeighbourData Create()
		{
			return new DynamicMeshChunkData.ChunkNeighbourData
			{
				BlockRaw = new List<uint>(),
				Densities = new List<sbyte>(),
				Textures = new List<long>()
			};
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x0008EBE5 File Offset: 0x0008CDE5
		public static DynamicMeshChunkData.ChunkNeighbourData CreateMax()
		{
			return new DynamicMeshChunkData.ChunkNeighbourData
			{
				BlockRaw = new List<uint>(65280),
				Densities = new List<sbyte>(65280),
				Textures = new List<long>(65280)
			};
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x0008EC1C File Offset: 0x0008CE1C
		public static DynamicMeshChunkData.ChunkNeighbourData CreateCorner()
		{
			return new DynamicMeshChunkData.ChunkNeighbourData
			{
				BlockRaw = new List<uint>(255),
				Densities = new List<sbyte>(255),
				Textures = new List<long>(255)
			};
		}
	}
}
