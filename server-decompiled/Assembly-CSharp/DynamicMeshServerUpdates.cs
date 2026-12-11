using System;
using System.Collections.Generic;

// Token: 0x0200037A RID: 890
public class DynamicMeshServerUpdates
{
	// Token: 0x06001A3B RID: 6715 RVA: 0x0009B390 File Offset: 0x00099590
	public static void AddToPool(DynamicMeshServerUpdates data)
	{
		if (DynamicMeshServerUpdates.Pool.Count > 40)
		{
			data.Bytes = null;
			return;
		}
		DynamicMeshServerUpdates.Pool.Enqueue(data);
	}

	// Token: 0x06001A3C RID: 6716 RVA: 0x0009B3B3 File Offset: 0x000995B3
	public static DynamicMeshServerUpdates GetFromPool()
	{
		if (DynamicMeshServerUpdates.Pool.Count > 0)
		{
			return DynamicMeshServerUpdates.Pool.Dequeue();
		}
		return new DynamicMeshServerUpdates();
	}

	// Token: 0x06001A3D RID: 6717 RVA: 0x0009B3D2 File Offset: 0x000995D2
	public long GetKey()
	{
		return WorldChunkCache.MakeChunkKey(World.toChunkXZ(DynamicMeshUnity.RoundChunk(this.ChunkX)), World.toChunkXZ(DynamicMeshUnity.RoundChunk(this.ChunkZ)));
	}

	// Token: 0x1700030D RID: 781
	// (get) Token: 0x06001A3E RID: 6718 RVA: 0x0009B3F9 File Offset: 0x000995F9
	// (set) Token: 0x06001A3F RID: 6719 RVA: 0x0009B401 File Offset: 0x00099601
	public int ChunkX { get; set; }

	// Token: 0x1700030E RID: 782
	// (get) Token: 0x06001A40 RID: 6720 RVA: 0x0009B40A File Offset: 0x0009960A
	// (set) Token: 0x06001A41 RID: 6721 RVA: 0x0009B412 File Offset: 0x00099612
	public int ChunkZ { get; set; }

	// Token: 0x1700030F RID: 783
	// (get) Token: 0x06001A42 RID: 6722 RVA: 0x0009B41B File Offset: 0x0009961B
	// (set) Token: 0x06001A43 RID: 6723 RVA: 0x0009B423 File Offset: 0x00099623
	public int StartY { get; set; }

	// Token: 0x17000310 RID: 784
	// (get) Token: 0x06001A44 RID: 6724 RVA: 0x0009B42C File Offset: 0x0009962C
	// (set) Token: 0x06001A45 RID: 6725 RVA: 0x0009B434 File Offset: 0x00099634
	public int EndY { get; set; }

	// Token: 0x17000311 RID: 785
	// (get) Token: 0x06001A46 RID: 6726 RVA: 0x0009B43D File Offset: 0x0009963D
	// (set) Token: 0x06001A47 RID: 6727 RVA: 0x0009B445 File Offset: 0x00099645
	public int UpdateTime { get; set; }

	// Token: 0x17000312 RID: 786
	// (get) Token: 0x06001A48 RID: 6728 RVA: 0x0009B44E File Offset: 0x0009964E
	// (set) Token: 0x06001A49 RID: 6729 RVA: 0x0009B456 File Offset: 0x00099656
	public List<byte> Bytes { get; set; }

	// Token: 0x06001A4A RID: 6730 RVA: 0x0009B45F File Offset: 0x0009965F
	public DynamicMeshServerUpdates()
	{
		this.Bytes = new List<byte>();
	}

	// Token: 0x06001A4B RID: 6731 RVA: 0x0009B472 File Offset: 0x00099672
	public void WriteAir(List<byte> tempArray)
	{
		tempArray.Add(0);
	}

	// Token: 0x06001A4C RID: 6732 RVA: 0x0009B47B File Offset: 0x0009967B
	public void WriteLayer(List<byte> tempArray)
	{
		this.DataLayerCount++;
		this.Bytes.Add(byte.MaxValue);
		this.Bytes.AddRange(tempArray);
	}

	// Token: 0x06001A4D RID: 6733 RVA: 0x0009B4A7 File Offset: 0x000996A7
	public void WriteEmptyLayer()
	{
		this.EmptyLayerCount++;
		this.Bytes.Add(128);
	}

	// Token: 0x06001A4E RID: 6734 RVA: 0x0009B4C8 File Offset: 0x000996C8
	public void WriteBinaryBlock(List<byte> tempArray, BlockValue b, sbyte dens, long tex)
	{
		if (b.isair)
		{
			tempArray.Add(0);
			return;
		}
		byte[] array;
		if (!DynamicMeshServerUpdates.BlockBytes.TryGetValue(b.rawData, out array))
		{
			array = BitConverter.GetBytes(b.type);
			DynamicMeshServerUpdates.BlockBytes.Add(b.rawData, array);
		}
		tempArray.AddRange(array);
		if (!DynamicMeshServerUpdates.TexBytes.TryGetValue(tex, out array))
		{
			array = BitConverter.GetBytes(tex);
			DynamicMeshServerUpdates.TexBytes.Add(tex, array);
		}
		tempArray.AddRange(array);
		tempArray.Add((byte)dens);
	}

	// Token: 0x040010C1 RID: 4289
	public const int DataLayer = 255;

	// Token: 0x040010C2 RID: 4290
	public const byte EmptyLayer = 128;

	// Token: 0x040010C3 RID: 4291
	public const int EmptyBlock = 0;

	// Token: 0x040010C4 RID: 4292
	[PublicizedFrom(EAccessModifier.Private)]
	public static Queue<DynamicMeshServerUpdates> Pool = new Queue<DynamicMeshServerUpdates>(20);

	// Token: 0x040010C5 RID: 4293
	[PublicizedFrom(EAccessModifier.Private)]
	public static Dictionary<uint, byte[]> BlockBytes = new Dictionary<uint, byte[]>();

	// Token: 0x040010C6 RID: 4294
	[PublicizedFrom(EAccessModifier.Private)]
	public static Dictionary<long, byte[]> TexBytes = new Dictionary<long, byte[]>();

	// Token: 0x040010CD RID: 4301
	public int EmptyLayerCount;

	// Token: 0x040010CE RID: 4302
	public int DataLayerCount;
}
