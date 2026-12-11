using System;
using Audio;
using UnityEngine.Scripting;

// Token: 0x02000141 RID: 321
[Preserve]
public class BlockBladeTrap : BlockPoweredTrap
{
	// Token: 0x060008CE RID: 2254 RVA: 0x0003DB8C File Offset: 0x0003BD8C
	public override void Init()
	{
		base.Init();
		if (base.Properties.Values.ContainsKey("RunningSound"))
		{
			this.runningSound = base.Properties.Values["RunningSound"];
		}
		if (base.Properties.Values.ContainsKey("RunningSoundBreaking"))
		{
			this.runningSoundPartlyBroken = base.Properties.Values["RunningSoundBreaking"];
		}
		if (base.Properties.Values.ContainsKey("RunningSoundBroken"))
		{
			this.runningSoundBroken = base.Properties.Values["RunningSoundBroken"];
		}
	}

	// Token: 0x060008CF RID: 2255 RVA: 0x0003DC38 File Offset: 0x0003BE38
	public override bool ActivateTrap(BlockEntityData blockEntity, bool isOn)
	{
		SpinningBladeTrapController component = blockEntity.transform.gameObject.GetComponent<SpinningBladeTrapController>();
		if (component == null)
		{
			return false;
		}
		component.Init(base.Properties, this);
		component.BlockPosition = blockEntity.pos;
		component.HealthRatio = 1f - (float)blockEntity.blockValue.damage / (float)blockEntity.blockValue.Block.MaxDamage;
		component.IsOn = isOn;
		return true;
	}

	// Token: 0x060008D0 RID: 2256 RVA: 0x0003DCAC File Offset: 0x0003BEAC
	public override int OnBlockDamaged(WorldBase _world, BlockValueRef _bvRef, BlockValue _blockValue, int _damagePoints, int _entityIdThatDamaged, ItemActionAttack.AttackHitInfo _attackHitInfo, bool _bUseHarvestTool, bool _bBypassMaxDamage, int _recDepth = 0)
	{
		ChunkCluster chunkCache = _world.ChunkCache;
		if (chunkCache != null)
		{
			IChunk chunkSync = chunkCache.GetChunkSync(_bvRef);
			if (chunkSync != null)
			{
				BlockEntityData blockEntity = chunkSync.GetBlockEntity(_bvRef);
				if (blockEntity != null && blockEntity.bHasTransform)
				{
					SpinningBladeTrapController component = blockEntity.transform.gameObject.GetComponent<SpinningBladeTrapController>();
					if (component != null)
					{
						component.HealthRatio = 1f - (float)blockEntity.blockValue.damage / (float)blockEntity.blockValue.Block.MaxDamage;
					}
				}
			}
		}
		return base.OnBlockDamaged(_world, _bvRef, _blockValue, _damagePoints, _entityIdThatDamaged, _attackHitInfo, _bUseHarvestTool, _bBypassMaxDamage, _recDepth);
	}

	// Token: 0x060008D1 RID: 2257 RVA: 0x0003DD40 File Offset: 0x0003BF40
	public override void OnBlockRemoved(WorldBase _world, Chunk _chunk, Vector3i _blockPos, BlockValue _blockValue)
	{
		Manager.BroadcastStop(_blockPos.ToVector3(), this.runningSound);
		Manager.BroadcastStop(_blockPos.ToVector3(), this.runningSoundPartlyBroken);
		Manager.BroadcastStop(_blockPos.ToVector3(), this.runningSoundBroken);
		base.OnBlockRemoved(_world, _chunk, _blockPos, _blockValue);
	}

	// Token: 0x060008D2 RID: 2258 RVA: 0x0003DD90 File Offset: 0x0003BF90
	public override void OnBlockUnloaded(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue)
	{
		Manager.Stop(_blockPos.ToVector3(), this.runningSound);
		Manager.Stop(_blockPos.ToVector3(), this.runningSoundPartlyBroken);
		Manager.Stop(_blockPos.ToVector3(), this.runningSoundBroken);
		base.OnBlockUnloaded(_world, _blockPos, _blockValue);
	}

	// Token: 0x0400098D RID: 2445
	[PublicizedFrom(EAccessModifier.Private)]
	public string runningSound = "Electricity/BladeTrap/bladetrap_fire_lp";

	// Token: 0x0400098E RID: 2446
	[PublicizedFrom(EAccessModifier.Private)]
	public string runningSoundPartlyBroken = "Electricity/BladeTrap/bladetrap_dm1_lp";

	// Token: 0x0400098F RID: 2447
	[PublicizedFrom(EAccessModifier.Private)]
	public string runningSoundBroken = "Electricity/BladeTrap/bladetrap_dm2_lp";
}
