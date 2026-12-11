using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x0200011F RID: 287
[Preserve]
public class BlockElectricWire : BlockPowered
{
	// Token: 0x0600078E RID: 1934 RVA: 0x00035767 File Offset: 0x00033967
	public BlockElectricWire()
	{
		this.HasTileEntity = true;
	}

	// Token: 0x0600078F RID: 1935 RVA: 0x00035778 File Offset: 0x00033978
	public override void Init()
	{
		base.Init();
		if (base.Properties.Values.ContainsKey("BrokenPercentage"))
		{
			this.brokenPercentage = Mathf.Clamp01(StringParsers.ParseFloat(base.Properties.Values["BrokenPercentage"], 0, -1, NumberStyles.Any));
			return;
		}
		this.brokenPercentage = 0.25f;
	}

	// Token: 0x06000790 RID: 1936 RVA: 0x000357DA File Offset: 0x000339DA
	public override TileEntityPowered CreateTileEntity(Chunk chunk)
	{
		return new TileEntityPoweredMeleeTrap(chunk)
		{
			PowerItemType = PowerItem.PowerItemTypes.ElectricWireRelay
		};
	}

	// Token: 0x06000791 RID: 1937 RVA: 0x000357EC File Offset: 0x000339EC
	public override void OnBlockAdded(WorldBase _world, Chunk _chunk, Vector3i _blockPos, BlockValue _blockValue, PlatformUserIdentifierAbs _addedByPlayer)
	{
		base.OnBlockAdded(_world, _chunk, _blockPos, _blockValue, _addedByPlayer);
		if (!(_world.GetTileEntity(_blockPos) is TileEntityPoweredMeleeTrap))
		{
			TileEntityPoweredMeleeTrap tileEntityPoweredMeleeTrap = this.CreateTileEntity(_chunk) as TileEntityPoweredMeleeTrap;
			tileEntityPoweredMeleeTrap.SetDisableModifiedCheck(true);
			tileEntityPoweredMeleeTrap.localChunkPos = World.toBlock(_blockPos);
			if (_addedByPlayer != null)
			{
				tileEntityPoweredMeleeTrap.SetOwner(_addedByPlayer);
			}
			tileEntityPoweredMeleeTrap.InitializePowerData();
			_chunk.AddTileEntity(tileEntityPoweredMeleeTrap);
			tileEntityPoweredMeleeTrap.SetDisableModifiedCheck(false);
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
			{
				tileEntityPoweredMeleeTrap.SetModified();
			}
		}
	}

	// Token: 0x06000792 RID: 1938 RVA: 0x00035868 File Offset: 0x00033A68
	public override int OnBlockDamaged(WorldBase _world, BlockValueRef _bvRef, BlockValue _blockValue, int _damagePoints, int _entityIdThatDamaged, ItemActionAttack.AttackHitInfo _attackHitInfo, bool _bUseHarvestTool, bool _bBypassMaxDamage, int _recDepth = 0)
	{
		if ((_blockValue.meta & 2) > 0 && 1f - (float)_blockValue.damage / (float)_blockValue.Block.MaxDamage > this.brokenPercentage)
		{
			if (this.buffActions == null && base.Properties.Values.ContainsKey("Buff"))
			{
				string[] array = base.Properties.Values["Buff"].Split(',', StringSplitOptions.None);
				for (int i = 0; i < array.Length; i++)
				{
					this.buffActions.Add(array[i]);
				}
			}
			if (this.buffActions != null)
			{
				TileEntityPoweredMeleeTrap tileEntityPoweredMeleeTrap = _world.GetTileEntity(_bvRef) as TileEntityPoweredMeleeTrap;
				if (tileEntityPoweredMeleeTrap != null && tileEntityPoweredMeleeTrap.IsPowered)
				{
					EntityAlive entityAlive = _world.GetEntity(_entityIdThatDamaged) as EntityAlive;
					if (entityAlive != null)
					{
						ItemAction itemAction = entityAlive.inventory.holdingItemData.item.Actions[0];
						if (entityAlive != null)
						{
							if (itemAction is ItemActionRanged)
							{
								ItemActionRanged itemActionRanged = itemAction as ItemActionRanged;
								if (itemActionRanged == null || (itemActionRanged.Hitmask & 128) == 0)
								{
									goto IL_014F;
								}
							}
							for (int j = 0; j < this.buffActions.Count; j++)
							{
								entityAlive.Buffs.AddBuff(this.buffActions[j], tileEntityPoweredMeleeTrap.OwnerEntityID, true, false, -1f, null);
							}
						}
					}
				}
			}
		}
		IL_014F:
		return base.OnBlockDamaged(_world, _bvRef, _blockValue, _damagePoints, _entityIdThatDamaged, _attackHitInfo, _bUseHarvestTool, _bBypassMaxDamage, _recDepth);
	}

	// Token: 0x040008ED RID: 2285
	[PublicizedFrom(EAccessModifier.Private)]
	public List<string> buffActions;

	// Token: 0x040008EE RID: 2286
	[PublicizedFrom(EAccessModifier.Private)]
	public float brokenPercentage;
}
