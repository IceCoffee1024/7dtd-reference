using System;

// Token: 0x02000CCB RID: 3275
public struct ChunkKey : IEquatable<ChunkKey>
{
	// Token: 0x06006411 RID: 25617 RVA: 0x00278498 File Offset: 0x00276698
	public ChunkKey(IChunk _chunk)
	{
		this.x = _chunk.X;
		this.z = _chunk.Z;
	}

	// Token: 0x06006412 RID: 25618 RVA: 0x002784B2 File Offset: 0x002766B2
	public ChunkKey(int _x, int _z)
	{
		this.x = _x;
		this.z = _z;
	}

	// Token: 0x06006413 RID: 25619 RVA: 0x002784C2 File Offset: 0x002766C2
	public override int GetHashCode()
	{
		return WaterUtils.GetVoxelKey2D(this.x, this.z);
	}

	// Token: 0x06006414 RID: 25620 RVA: 0x002784D5 File Offset: 0x002766D5
	public override bool Equals(object obj)
	{
		return base.Equals((ChunkKey)obj);
	}

	// Token: 0x06006415 RID: 25621 RVA: 0x002784F2 File Offset: 0x002766F2
	public bool Equals(ChunkKey other)
	{
		return this.x == other.x && this.z == other.z;
	}

	// Token: 0x04004E10 RID: 19984
	public int x;

	// Token: 0x04004E11 RID: 19985
	public int z;
}
