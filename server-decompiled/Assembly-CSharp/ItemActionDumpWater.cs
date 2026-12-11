using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020005B2 RID: 1458
[Preserve]
public class ItemActionDumpWater : ItemAction
{
	// Token: 0x06002FDC RID: 12252 RVA: 0x00130FC6 File Offset: 0x0012F1C6
	public override void ReadFrom(DynamicProperties _props)
	{
		base.ReadFrom(_props);
		if (_props.Values.ContainsKey("Change_item_to"))
		{
			this.changeItemToItem = _props.Values["Change_item_to"];
		}
	}

	// Token: 0x06002FDD RID: 12253 RVA: 0x00130FF7 File Offset: 0x0012F1F7
	public override ItemActionData CreateModifierData(ItemInventoryData _invData, int _indexInEntityOfAction)
	{
		return new ItemActionDumpWater.DumpWaterActionData(_invData, _indexInEntityOfAction);
	}

	// Token: 0x06002FDE RID: 12254 RVA: 0x00131000 File Offset: 0x0012F200
	public override void ExecuteAction(ItemActionData _actionData, bool _bReleased)
	{
		if (!_bReleased)
		{
			return;
		}
		if (!(_actionData.invData.item is ItemClassWaterContainer))
		{
			Debug.LogError("Cannot dump water as item is not a WaterContainer");
			return;
		}
		if (_actionData.invData.itemValue.Meta < 195)
		{
			return;
		}
		if (_actionData.lastUseTime > 0f)
		{
			return;
		}
		ItemInventoryData invData = _actionData.invData;
		if (!Voxel.Raycast(invData.world, ((EntityPlayerLocal)invData.holdingEntity).HitInfo.ray, Constants.cDigAndBuildDistance, -555266061, 4095, 0f))
		{
			return;
		}
		WorldRayHitInfo voxelRayHitInfo = Voxel.voxelRayHitInfo;
		if (voxelRayHitInfo.bHitValid)
		{
			ItemActionDumpWater.DumpWaterActionData dumpWaterActionData = (ItemActionDumpWater.DumpWaterActionData)_actionData;
			if (!this.TryFindDumpPosition(voxelRayHitInfo, out dumpWaterActionData.targetPosition))
			{
				return;
			}
			if (GameManager.Instance.World.IsWithinTraderArea(dumpWaterActionData.targetPosition) && World.SandboxUseTraderArea == TraderAreaStates.Default)
			{
				GameManager.ShowTooltip(_actionData.invData.holdingEntity as EntityPlayerLocal, "ttCannotUseAtThisTime", false, false, 0f);
				return;
			}
			if (GameManager.Instance.World.GetLandClaimOwner(dumpWaterActionData.targetPosition, GameManager.Instance.persistentPlayers.GetPlayerDataFromEntityID(_actionData.invData.holdingEntity.entityId)) == EnumLandClaimOwner.Other)
			{
				GameManager.ShowTooltip(_actionData.invData.holdingEntity as EntityPlayerLocal, "ttCannotUseAtThisTime", false, false, 0f);
				return;
			}
			_actionData.lastUseTime = Time.time;
			invData.holdingEntity.RightArmAnimationUse = true;
			if (this.soundStart != null)
			{
				invData.holdingEntity.PlayOneShot(this.soundStart, false, false, false, null, 1f);
			}
		}
	}

	// Token: 0x06002FDF RID: 12255 RVA: 0x0013118C File Offset: 0x0012F38C
	[PublicizedFrom(EAccessModifier.Private)]
	public bool TryFindDumpPosition(WorldRayHitInfo hitInfo, out Vector3i blockPos)
	{
		blockPos = World.worldToBlockPos(hitInfo.hit.pos);
		if (WaterUtils.CanWaterFlowThrough(GameManager.Instance.World.GetBlock(blockPos)))
		{
			return true;
		}
		if (!hitInfo.hit.blockValue.isair)
		{
			BlockFace blockFace = hitInfo.hit.blockFace;
			switch (blockFace)
			{
			case BlockFace.Top:
				blockPos += Vector3i.up;
				goto IL_011C;
			case BlockFace.Bottom:
				blockPos += Vector3i.down;
				goto IL_011C;
			case BlockFace.North:
				blockPos += Vector3i.forward;
				goto IL_011C;
			case BlockFace.West:
				blockPos += Vector3i.right;
				goto IL_011C;
			case BlockFace.South:
				blockPos += Vector3i.back;
				goto IL_011C;
			case BlockFace.East:
				blockPos += Vector3i.left;
				goto IL_011C;
			case BlockFace.Middle:
				break;
			default:
				if (blockFace != BlockFace.None)
				{
					goto IL_011C;
				}
				break;
			}
			return false;
			IL_011C:
			if (WaterUtils.CanWaterFlowThrough(GameManager.Instance.World.GetBlock(blockPos)))
			{
				return true;
			}
		}
		blockPos = hitInfo.lastBlockPos;
		return WaterUtils.CanWaterFlowThrough(GameManager.Instance.World.GetBlock(blockPos));
	}

	// Token: 0x06002FE0 RID: 12256 RVA: 0x0012C230 File Offset: 0x0012A430
	public override bool IsActionRunning(ItemActionData _actionData)
	{
		return _actionData.lastUseTime != 0f && Time.time - _actionData.lastUseTime < this.Delay;
	}

	// Token: 0x06002FE1 RID: 12257 RVA: 0x00131300 File Offset: 0x0012F500
	public override void OnHoldingUpdate(ItemActionData _actionData)
	{
		if (_actionData.lastUseTime == 0f || this.IsActionRunning(_actionData))
		{
			return;
		}
		_actionData.lastUseTime = 0f;
		ItemActionDumpWater.DumpWaterActionData dumpWaterActionData = (ItemActionDumpWater.DumpWaterActionData)_actionData;
		int meta = _actionData.invData.itemValue.Meta;
		WaterValue water = GameManager.Instance.World.GetWater(dumpWaterActionData.targetPosition);
		int num = water.GetMass() + meta;
		if (num > 65535)
		{
			Debug.LogError(string.Format("Trying to dump {0} into {1} which more than the maximum mass. Mass will be clamped to {2}", meta, water.GetMass(), 65535));
			num = 65535;
		}
		NetPackageWaterSet package = NetPackageManager.GetPackage<NetPackageWaterSet>();
		package.AddChange(dumpWaterActionData.targetPosition, new WaterValue(num));
		GameManager.Instance.SetWaterRPC(package);
		if (!string.IsNullOrEmpty(this.changeItemToItem))
		{
			ItemValue item = ItemClass.GetItem(this.changeItemToItem, false);
			_actionData.invData.itemStack.Set(item, _actionData.invData.itemStack.count);
		}
	}

	// Token: 0x040024EE RID: 9454
	[PublicizedFrom(EAccessModifier.Private)]
	public const string PropChangeItemTo = "Change_item_to";

	// Token: 0x040024EF RID: 9455
	[PublicizedFrom(EAccessModifier.Private)]
	public string changeItemToItem;

	// Token: 0x020005B3 RID: 1459
	[PublicizedFrom(EAccessModifier.Private)]
	public class DumpWaterActionData : ItemActionAttackData
	{
		// Token: 0x06002FE3 RID: 12259 RVA: 0x0012C2B0 File Offset: 0x0012A4B0
		public DumpWaterActionData(ItemInventoryData _invData, int _indexInEntityOfAction)
			: base(_invData, _indexInEntityOfAction)
		{
		}

		// Token: 0x040024F0 RID: 9456
		public Vector3i targetPosition;
	}
}
