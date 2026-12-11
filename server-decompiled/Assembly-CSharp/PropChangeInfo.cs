using System;
using UnityEngine;

// Token: 0x02000BA3 RID: 2979
public class PropChangeInfo
{
	// Token: 0x060059B1 RID: 22961 RVA: 0x002291AA File Offset: 0x002273AA
	public PropChangeInfo(Vector2i chunkPos, int? propId, Vector3? position, Quaternion? rotation, Vector3? scale, BlockValue? blockValue)
	{
		this.ChunkPos = chunkPos;
		this.PropId = propId;
		this.Position = position;
		this.Rotation = rotation;
		this.Scale = scale;
		this.BlockValue = blockValue;
	}

	// Token: 0x060059B2 RID: 22962 RVA: 0x002291E0 File Offset: 0x002273E0
	public static PropChangeInfo Read(PooledBinaryReader br)
	{
		PropChangeInfo.Builder builder = new PropChangeInfo.Builder(br.ReadInt32(), br.ReadInt32());
		byte b = br.ReadByte();
		if ((b & 1) == 1)
		{
			builder.SetPropId(br.ReadInt32());
		}
		if ((b & 2) == 2)
		{
			builder.SetPosition(StreamUtils.ReadVector3(br));
		}
		if ((b & 4) == 4)
		{
			builder.SetRotation(StreamUtils.ReadQuaterion(br));
		}
		if ((b & 8) == 8)
		{
			builder.SetScale(StreamUtils.ReadVector3(br));
		}
		if ((b & 16) == 16)
		{
			builder.SetBlockValue(new BlockValue
			{
				rawData = br.ReadUInt32(),
				damage = (int)br.ReadUInt16()
			});
		}
		return builder.Build();
	}

	// Token: 0x060059B3 RID: 22963 RVA: 0x00229288 File Offset: 0x00227488
	public void Write(PooledBinaryWriter bw)
	{
		bw.Write(this.ChunkPos.x);
		bw.Write(this.ChunkPos.y);
		PropChangeInfo.Flags flags = ((this.PropId != null) ? PropChangeInfo.Flags.HasPropId : ((PropChangeInfo.Flags)0)) | ((this.Position != null) ? PropChangeInfo.Flags.HasPosition : ((PropChangeInfo.Flags)0)) | ((this.Rotation != null) ? PropChangeInfo.Flags.HasRotation : ((PropChangeInfo.Flags)0)) | ((this.Scale != null) ? PropChangeInfo.Flags.HasScale : ((PropChangeInfo.Flags)0)) | ((this.BlockValue != null) ? PropChangeInfo.Flags.HasBlockValue : ((PropChangeInfo.Flags)0));
		bw.Write((byte)flags);
		if (this.PropId != null)
		{
			bw.Write(this.PropId.Value);
		}
		if (this.Position != null)
		{
			StreamUtils.Write(bw, this.Position.Value);
		}
		if (this.Rotation != null)
		{
			StreamUtils.Write(bw, this.Rotation.Value);
		}
		if (this.Scale != null)
		{
			StreamUtils.Write(bw, this.Scale.Value);
		}
		if (this.BlockValue != null)
		{
			bw.Write(this.BlockValue.Value.rawData);
			bw.Write((ushort)this.BlockValue.Value.damage);
		}
	}

	// Token: 0x060059B4 RID: 22964 RVA: 0x002293CC File Offset: 0x002275CC
	public override string ToString()
	{
		return string.Format("ChunkId={0}, PropId={1}, Position={2}, Rotation={3}, Scale={4}, BlockValue={5}", new object[] { this.ChunkPos, this.PropId, this.Position, this.Rotation, this.Scale, this.BlockValue });
	}

	// Token: 0x040045CC RID: 17868
	public static readonly PropChangeInfo Empty = new PropChangeInfo.Builder(Vector2i.zero).Build();

	// Token: 0x040045CD RID: 17869
	public readonly Vector2i ChunkPos;

	// Token: 0x040045CE RID: 17870
	public readonly int? PropId;

	// Token: 0x040045CF RID: 17871
	public readonly Vector3? Position;

	// Token: 0x040045D0 RID: 17872
	public readonly Quaternion? Rotation;

	// Token: 0x040045D1 RID: 17873
	public readonly Vector3? Scale;

	// Token: 0x040045D2 RID: 17874
	public readonly BlockValue? BlockValue;

	// Token: 0x02000BA4 RID: 2980
	[Flags]
	[PublicizedFrom(EAccessModifier.Private)]
	public enum Flags : byte
	{
		// Token: 0x040045D4 RID: 17876
		HasPropId = 1,
		// Token: 0x040045D5 RID: 17877
		HasPosition = 2,
		// Token: 0x040045D6 RID: 17878
		HasRotation = 4,
		// Token: 0x040045D7 RID: 17879
		HasScale = 8,
		// Token: 0x040045D8 RID: 17880
		HasBlockValue = 16
	}

	// Token: 0x02000BA5 RID: 2981
	public class Builder
	{
		// Token: 0x060059B6 RID: 22966 RVA: 0x00229453 File Offset: 0x00227653
		public Builder(int chunkX, int chunkZ)
			: this(new Vector2i(chunkX, chunkZ))
		{
		}

		// Token: 0x060059B7 RID: 22967 RVA: 0x00229462 File Offset: 0x00227662
		public Builder(Vector2i chunkPos)
		{
			this.ChunkPos = chunkPos;
		}

		// Token: 0x060059B8 RID: 22968 RVA: 0x00229471 File Offset: 0x00227671
		public Builder(PropRef propRef)
		{
			this.ChunkPos = propRef.ChunkPos;
			this.PropId = new int?(propRef.PropId);
		}

		// Token: 0x060059B9 RID: 22969 RVA: 0x00229496 File Offset: 0x00227696
		public PropChangeInfo Build()
		{
			return new PropChangeInfo(this.ChunkPos, this.PropId, this.Position, this.Rotation, this.Scale, this.BlockValue);
		}

		// Token: 0x060059BA RID: 22970 RVA: 0x002294C1 File Offset: 0x002276C1
		public PropChangeInfo.Builder SetPropId(int propId)
		{
			this.PropId = new int?(propId);
			return this;
		}

		// Token: 0x060059BB RID: 22971 RVA: 0x002294D0 File Offset: 0x002276D0
		public PropChangeInfo.Builder SetPosition(Vector3 position)
		{
			this.Position = new Vector3?(position);
			return this;
		}

		// Token: 0x060059BC RID: 22972 RVA: 0x002294DF File Offset: 0x002276DF
		public PropChangeInfo.Builder SetRotation(Quaternion rotation)
		{
			this.Rotation = new Quaternion?(rotation);
			return this;
		}

		// Token: 0x060059BD RID: 22973 RVA: 0x002294EE File Offset: 0x002276EE
		public PropChangeInfo.Builder SetScale(Vector3 scale)
		{
			this.Scale = new Vector3?(scale);
			return this;
		}

		// Token: 0x060059BE RID: 22974 RVA: 0x002294FD File Offset: 0x002276FD
		public PropChangeInfo.Builder SetBlockValue(BlockValue blockValue)
		{
			this.BlockValue = new BlockValue?(blockValue);
			return this;
		}

		// Token: 0x040045D9 RID: 17881
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly Vector2i ChunkPos;

		// Token: 0x040045DA RID: 17882
		[PublicizedFrom(EAccessModifier.Private)]
		public int? PropId;

		// Token: 0x040045DB RID: 17883
		[PublicizedFrom(EAccessModifier.Private)]
		public Vector3? Position;

		// Token: 0x040045DC RID: 17884
		[PublicizedFrom(EAccessModifier.Private)]
		public Quaternion? Rotation;

		// Token: 0x040045DD RID: 17885
		[PublicizedFrom(EAccessModifier.Private)]
		public Vector3? Scale;

		// Token: 0x040045DE RID: 17886
		[PublicizedFrom(EAccessModifier.Private)]
		public BlockValue? BlockValue;
	}
}
