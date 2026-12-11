using System;

// Token: 0x02000193 RID: 403
public struct PropRef : IEquatable<PropRef>
{
	// Token: 0x06000C36 RID: 3126 RVA: 0x0004C6A0 File Offset: 0x0004A8A0
	public static PropRef Read(PooledBinaryReader br)
	{
		return new PropRef
		{
			ChunkPos = StreamUtils.ReadVector2i(br),
			PropId = br.ReadInt32()
		};
	}

	// Token: 0x06000C37 RID: 3127 RVA: 0x0004C6D0 File Offset: 0x0004A8D0
	public readonly void Write(PooledBinaryWriter bw)
	{
		StreamUtils.Write(bw, this.ChunkPos);
		bw.Write(this.PropId);
	}

	// Token: 0x06000C38 RID: 3128 RVA: 0x0004C6EA File Offset: 0x0004A8EA
	public override string ToString()
	{
		return string.Format("ChunkPos=({0}), PropId={1}", this.ChunkPos, this.PropId);
	}

	// Token: 0x06000C39 RID: 3129 RVA: 0x0004C70C File Offset: 0x0004A90C
	public bool Equals(PropRef other)
	{
		return this.ChunkPos.Equals(other.ChunkPos) && this.PropId == other.PropId;
	}

	// Token: 0x06000C3A RID: 3130 RVA: 0x0004C734 File Offset: 0x0004A934
	public override bool Equals(object obj)
	{
		if (obj is PropRef)
		{
			PropRef propRef = (PropRef)obj;
			return this.Equals(propRef);
		}
		return false;
	}

	// Token: 0x06000C3B RID: 3131 RVA: 0x0004C759 File Offset: 0x0004A959
	public override int GetHashCode()
	{
		return HashCode.Combine<Vector2i, int>(this.ChunkPos, this.PropId);
	}

	// Token: 0x06000C3C RID: 3132 RVA: 0x0004C76C File Offset: 0x0004A96C
	public static bool operator ==(PropRef left, PropRef right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000C3D RID: 3133 RVA: 0x0004C776 File Offset: 0x0004A976
	public static bool operator !=(PropRef left, PropRef right)
	{
		return !left.Equals(right);
	}

	// Token: 0x04000B0A RID: 2826
	public static readonly PropRef Default = new PropRef
	{
		ChunkPos = Vector2i.zero,
		PropId = 0
	};

	// Token: 0x04000B0B RID: 2827
	public Vector2i ChunkPos;

	// Token: 0x04000B0C RID: 2828
	public int PropId;
}
