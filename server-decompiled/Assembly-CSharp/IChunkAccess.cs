using System;

// Token: 0x02000B61 RID: 2913
public interface IChunkAccess
{
	// Token: 0x060057BD RID: 22461
	IChunk GetChunkSync(int chunkX, int chunkZ);

	// Token: 0x060057BE RID: 22462
	IChunk GetChunkSync(long chunkKey);

	// Token: 0x060057BF RID: 22463 RVA: 0x001B2E4C File Offset: 0x001B104C
	IChunk GetChunkSync(int chunkX, int chunkY, int chunkZ)
	{
		return IChunkAccess.DefaultGetChunkSync(this, chunkX, chunkY, chunkZ);
	}

	// Token: 0x060057C0 RID: 22464 RVA: 0x001B2E57 File Offset: 0x001B1057
	IChunk GetChunkSync(Vector2i chunkPos)
	{
		return IChunkAccess.DefaultGetChunkSync(this, chunkPos);
	}

	// Token: 0x060057C1 RID: 22465 RVA: 0x001B2E60 File Offset: 0x001B1060
	IChunk GetChunkSync(PropRef propRef)
	{
		return IChunkAccess.DefaultGetChunkSync(this, propRef);
	}

	// Token: 0x060057C2 RID: 22466 RVA: 0x001B2E69 File Offset: 0x001B1069
	IChunk GetChunkSync(BlockValueRef bvRef)
	{
		return IChunkAccess.DefaultGetChunkSync(this, bvRef);
	}

	// Token: 0x060057C3 RID: 22467 RVA: 0x001B2E72 File Offset: 0x001B1072
	IChunk GetChunkFromWorldPos(int x, int z)
	{
		return IChunkAccess.DefaultGetChunkFromWorldPos(this, x, z);
	}

	// Token: 0x060057C4 RID: 22468 RVA: 0x001B2E7C File Offset: 0x001B107C
	IChunk GetChunkFromWorldPos(int x, int y, int z)
	{
		return IChunkAccess.DefaultGetChunkFromWorldPos(this, x, y, z);
	}

	// Token: 0x060057C5 RID: 22469 RVA: 0x001B2E87 File Offset: 0x001B1087
	IChunk GetChunkFromWorldPos(Vector3i blockPos)
	{
		return IChunkAccess.DefaultGetChunkFromWorldPos(this, blockPos);
	}

	// Token: 0x060057C6 RID: 22470 RVA: 0x001B2E90 File Offset: 0x001B1090
	bool GetChunkFromWorldPos(int x, int z, ref IChunk chunk)
	{
		return IChunkAccess.DefaultGetChunkFromWorldPos(this, x, z, ref chunk);
	}

	// Token: 0x060057C7 RID: 22471 RVA: 0x001B2E9B File Offset: 0x001B109B
	bool GetChunkFromWorldPos(Vector3i blockPos, ref IChunk chunk)
	{
		return IChunkAccess.DefaultGetChunkFromWorldPos(this, blockPos, ref chunk);
	}

	// Token: 0x060057C8 RID: 22472 RVA: 0x0021DD8B File Offset: 0x0021BF8B
	[PublicizedFrom(EAccessModifier.Protected)]
	public static IChunk DefaultGetChunkSync(IChunkAccess ica, int chunkX, int chunkY, int chunkZ)
	{
		return ica.GetChunkSync(chunkX, chunkZ);
	}

	// Token: 0x060057C9 RID: 22473 RVA: 0x0021DD95 File Offset: 0x0021BF95
	[PublicizedFrom(EAccessModifier.Protected)]
	public static IChunk DefaultGetChunkSync(IChunkAccess ica, Vector2i chunkPos)
	{
		return ica.GetChunkSync(chunkPos.x, chunkPos.y);
	}

	// Token: 0x060057CA RID: 22474 RVA: 0x0021DDA9 File Offset: 0x0021BFA9
	[PublicizedFrom(EAccessModifier.Protected)]
	public static IChunk DefaultGetChunkSync(IChunkAccess ica, PropRef propRef)
	{
		return ica.GetChunkSync(propRef.ChunkPos);
	}

	// Token: 0x060057CB RID: 22475 RVA: 0x0021DDB8 File Offset: 0x0021BFB8
	[PublicizedFrom(EAccessModifier.Protected)]
	public static IChunk DefaultGetChunkSync(IChunkAccess ica, BlockValueRef bvRef)
	{
		switch (bvRef.Type)
		{
		case BlockValueRefType.None:
			return null;
		case BlockValueRefType.Block:
			return ica.GetChunkFromWorldPos(bvRef.BlockPosition);
		case BlockValueRefType.Prop:
			return ica.GetChunkSync(bvRef.PropReference);
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x060057CC RID: 22476 RVA: 0x0021DE01 File Offset: 0x0021C001
	[PublicizedFrom(EAccessModifier.Protected)]
	public static IChunk DefaultGetChunkFromWorldPos(IChunkAccess ica, int x, int z)
	{
		return ica.GetChunkSync(World.toChunkXZ(x), World.toChunkXZ(z));
	}

	// Token: 0x060057CD RID: 22477 RVA: 0x0021DE15 File Offset: 0x0021C015
	[PublicizedFrom(EAccessModifier.Protected)]
	public static IChunk DefaultGetChunkFromWorldPos(IChunkAccess ica, int x, int y, int z)
	{
		return ica.GetChunkFromWorldPos(x, z);
	}

	// Token: 0x060057CE RID: 22478 RVA: 0x0021DE1F File Offset: 0x0021C01F
	[PublicizedFrom(EAccessModifier.Protected)]
	public static IChunk DefaultGetChunkFromWorldPos(IChunkAccess ica, Vector3i blockPos)
	{
		return ica.GetChunkFromWorldPos(blockPos.x, blockPos.y, blockPos.z);
	}

	// Token: 0x060057CF RID: 22479 RVA: 0x0021DE3C File Offset: 0x0021C03C
	[PublicizedFrom(EAccessModifier.Protected)]
	public static bool DefaultGetChunkFromWorldPos(IChunkAccess ica, int x, int z, ref IChunk chunk)
	{
		int num = World.toChunkXZ(x);
		int num2 = World.toChunkXZ(z);
		if (chunk == null || chunk.X != num || chunk.Z != num2)
		{
			chunk = ica.GetChunkSync(num, num2);
		}
		return chunk != null;
	}

	// Token: 0x060057D0 RID: 22480 RVA: 0x0021DE7E File Offset: 0x0021C07E
	[PublicizedFrom(EAccessModifier.Protected)]
	public static bool DefaultGetChunkFromWorldPos(IChunkAccess ica, Vector3i blockPos, ref IChunk chunk)
	{
		return ica.GetChunkFromWorldPos(blockPos.x, blockPos.z, ref chunk);
	}
}
