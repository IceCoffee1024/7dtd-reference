using System;
using Challenges;
using UnityEngine;

// Token: 0x02000714 RID: 1812
public class MinEventParams
{
	// Token: 0x0600375C RID: 14172 RVA: 0x0016C354 File Offset: 0x0016A554
	public static void CopyTo(MinEventParams _source, MinEventParams _destination)
	{
		_destination.TileEntity = _source.TileEntity;
		_destination.Self = _source.Self;
		_destination.Instigator = _source.Instigator;
		_destination.Other = _source.Other;
		_destination.Others = _source.Others;
		_destination.ItemValue = _source.ItemValue;
		_destination.ItemActionData = _source.ItemActionData;
		_destination.ItemInventoryData = _source.ItemInventoryData;
		_destination.StartPosition = _source.StartPosition;
		_destination.Position = _source.Position;
		_destination.Transform = _source.Transform;
		_destination.Buff = _source.Buff;
		_destination.BlockValue = _source.BlockValue;
		_destination.PropRef = _source.PropRef;
		_destination.PropValue = _source.PropValue;
		_destination.POI = _source.POI;
		_destination.Area = _source.Area;
		_destination.Biome = _source.Biome;
		_destination.Tags = _source.Tags;
		_destination.DamageResponse = _source.DamageResponse;
		_destination.ProgressionValue = _source.ProgressionValue;
		_destination.Seed = _source.Seed;
	}

	// Token: 0x04002C6F RID: 11375
	public static MinEventParams CachedEventParam = new MinEventParams();

	// Token: 0x04002C70 RID: 11376
	public MinEffectController.SourceParentType ParentType;

	// Token: 0x04002C71 RID: 11377
	public ITileEntity TileEntity;

	// Token: 0x04002C72 RID: 11378
	public EntityAlive Self;

	// Token: 0x04002C73 RID: 11379
	public EntityAlive Instigator;

	// Token: 0x04002C74 RID: 11380
	public EntityAlive Other;

	// Token: 0x04002C75 RID: 11381
	public EntityAlive[] Others;

	// Token: 0x04002C76 RID: 11382
	public ItemValue ItemValue;

	// Token: 0x04002C77 RID: 11383
	public ItemActionData ItemActionData;

	// Token: 0x04002C78 RID: 11384
	public ItemInventoryData ItemInventoryData;

	// Token: 0x04002C79 RID: 11385
	public Vector3 StartPosition;

	// Token: 0x04002C7A RID: 11386
	public Vector3 Position;

	// Token: 0x04002C7B RID: 11387
	public Transform Transform;

	// Token: 0x04002C7C RID: 11388
	public BuffValue Buff;

	// Token: 0x04002C7D RID: 11389
	public BlockValue BlockValue;

	// Token: 0x04002C7E RID: 11390
	public PropRef PropRef;

	// Token: 0x04002C7F RID: 11391
	public PropValue PropValue;

	// Token: 0x04002C80 RID: 11392
	public PrefabInstance POI;

	// Token: 0x04002C81 RID: 11393
	public Bounds Area;

	// Token: 0x04002C82 RID: 11394
	public BiomeDefinition Biome;

	// Token: 0x04002C83 RID: 11395
	public FastTags<TagGroup.Global> Tags;

	// Token: 0x04002C84 RID: 11396
	public DamageResponse DamageResponse;

	// Token: 0x04002C85 RID: 11397
	public ProgressionValue ProgressionValue;

	// Token: 0x04002C86 RID: 11398
	public Challenge Challenge;

	// Token: 0x04002C87 RID: 11399
	public int Seed;

	// Token: 0x04002C88 RID: 11400
	public bool IsLocal;
}
