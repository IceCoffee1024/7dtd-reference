using System;

// Token: 0x02000B60 RID: 2912
public interface IBlockAccess
{
	// Token: 0x060057B2 RID: 22450
	BlockValue GetBlock(int x, int y, int z);

	// Token: 0x060057B3 RID: 22451 RVA: 0x001B4190 File Offset: 0x001B2390
	BlockValue GetBlock(Vector3i pos)
	{
		return IBlockAccess.DefaultGetBlock(this, pos);
	}

	// Token: 0x060057B4 RID: 22452 RVA: 0x001B4199 File Offset: 0x001B2399
	BlockValue GetBlock(BlockValueRef bvRef)
	{
		return IBlockAccess.DefaultGetBlock(this, bvRef);
	}

	// Token: 0x060057B5 RID: 22453
	PropValue GetProp(int chunkX, int chunkZ, int propId);

	// Token: 0x060057B6 RID: 22454
	PropValue GetProp(long chunkKey, int propId);

	// Token: 0x060057B7 RID: 22455 RVA: 0x001B4325 File Offset: 0x001B2525
	PropValue GetProp(Vector2i chunkPos, int propId)
	{
		return IBlockAccess.DefaultGetProp(this, chunkPos, propId);
	}

	// Token: 0x060057B8 RID: 22456 RVA: 0x001B432F File Offset: 0x001B252F
	PropValue GetProp(PropRef propRef)
	{
		return IBlockAccess.DefaultGetProp(this, propRef);
	}

	// Token: 0x060057B9 RID: 22457 RVA: 0x0021DCEB File Offset: 0x0021BEEB
	[PublicizedFrom(EAccessModifier.Protected)]
	public static BlockValue DefaultGetBlock(IBlockAccess iba, Vector3i pos)
	{
		return iba.GetBlock(pos.x, pos.y, pos.z);
	}

	// Token: 0x060057BA RID: 22458 RVA: 0x0021DD08 File Offset: 0x0021BF08
	[PublicizedFrom(EAccessModifier.Protected)]
	public static BlockValue DefaultGetBlock(IBlockAccess iba, BlockValueRef bvRef)
	{
		BlockValue blockValue;
		switch (bvRef.Type)
		{
		case BlockValueRefType.None:
			blockValue = BlockValue.Air;
			break;
		case BlockValueRefType.Block:
			blockValue = iba.GetBlock(bvRef.BlockPosition);
			break;
		case BlockValueRefType.Prop:
			blockValue = iba.GetProp(bvRef.PropReference).blockValue;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		return blockValue;
	}

	// Token: 0x060057BB RID: 22459 RVA: 0x0021DD62 File Offset: 0x0021BF62
	[PublicizedFrom(EAccessModifier.Protected)]
	public static PropValue DefaultGetProp(IBlockAccess iba, Vector2i chunkPos, int propId)
	{
		return iba.GetProp(chunkPos.x, chunkPos.y, propId);
	}

	// Token: 0x060057BC RID: 22460 RVA: 0x0021DD77 File Offset: 0x0021BF77
	[PublicizedFrom(EAccessModifier.Protected)]
	public static PropValue DefaultGetProp(IBlockAccess iba, PropRef propRef)
	{
		return iba.GetProp(propRef.ChunkPos, propRef.PropId);
	}
}
