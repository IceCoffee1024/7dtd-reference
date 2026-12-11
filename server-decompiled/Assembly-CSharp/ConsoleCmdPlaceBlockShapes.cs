using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000263 RID: 611
[Preserve]
public class ConsoleCmdPlaceBlockShapes : ConsoleCmdAbstract
{
	// Token: 0x170001D0 RID: 464
	// (get) Token: 0x06001212 RID: 4626 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001213 RID: 4627 RVA: 0x00070E42 File Offset: 0x0006F042
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Places all shapes of the currently held variant helper block";
	}

	// Token: 0x06001214 RID: 4628 RVA: 0x00070E49 File Offset: 0x0006F049
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return "Places all variants of the helper block you currently hold in your hand. Starts\nat the current selection box and spreads out towards the right relative to the\ncurrent view direction of the player, starting a new row behind those every\n" + string.Format("{0} blocks. Spaces out each block by 1m meter.", 25);
	}

	// Token: 0x06001215 RID: 4629 RVA: 0x00070E66 File Offset: 0x0006F066
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "placeblockshapes", "pbs" };
	}

	// Token: 0x06001216 RID: 4630 RVA: 0x00070E80 File Offset: 0x0006F080
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (!_senderInfo.IsLocalGame)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Command can only be used on clients");
			return;
		}
		if (!BlockToolSelection.Instance.SelectionActive)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("No selection active. Running this command requires an active 1x1x1 selection box.");
			return;
		}
		Vector3i selectionSize = BlockToolSelection.Instance.SelectionSize;
		Vector3i selectionStart = BlockToolSelection.Instance.SelectionStart;
		if (selectionSize != Vector3i.one)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Selection box size is not 1x1x1.");
			return;
		}
		EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
		BlockValue blockValue = primaryPlayer.inventory.holdingItemItemValue.ToBlockValue(false);
		Block block = blockValue.Block;
		ItemInventoryData holdingItemData = primaryPlayer.inventory.holdingItemData;
		if (blockValue.isair || holdingItemData == null)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Player is not holding a block.");
			return;
		}
		if (block.AlternateBlockCount() == 0)
		{
			SingletonMonoBehaviour<SdtdConsole>.Instance.Output("Block does not have any shapes");
			return;
		}
		float y = primaryPlayer.rotation.y;
		Vector3i zero = Vector3i.zero;
		Vector3i zero2 = Vector3i.zero;
		switch (GameUtils.GetClosestDirection(y, true))
		{
		case GameUtils.DirEightWay.N:
			zero.x = 2;
			zero2.z = 2;
			goto IL_0169;
		case GameUtils.DirEightWay.E:
			zero.z = -2;
			zero2.x = 2;
			goto IL_0169;
		case GameUtils.DirEightWay.S:
			zero.x = -2;
			zero2.z = -2;
			goto IL_0169;
		case GameUtils.DirEightWay.W:
			zero.z = 2;
			zero2.x = -2;
			goto IL_0169;
		}
		throw new ArgumentOutOfRangeException();
		IL_0169:
		Block[] altBlocks = block.GetAltBlocks();
		for (int i = 0; i < altBlocks.Length; i++)
		{
			Block block2 = altBlocks[i];
			Vector3i vector3i = selectionStart + i % 25 * zero + i / 25 * zero2;
			ConsoleCmdPlaceBlockShapes.PlaceBlock(block2.ToBlockValue(), holdingItemData, vector3i, primaryPlayer);
		}
	}

	// Token: 0x06001217 RID: 4631 RVA: 0x0007104C File Offset: 0x0006F24C
	[PublicizedFrom(EAccessModifier.Private)]
	public static void PlaceBlock(BlockValue _blockValue, ItemInventoryData _holdingData, Vector3i _placementPos, EntityPlayerLocal _player)
	{
		BlockPlacement.Result result = new BlockPlacement.Result
		{
			blockValue = _blockValue,
			blockPos = _placementPos
		};
		Block block = _blockValue.Block;
		block.OnBlockPlaceBefore(GameManager.Instance.World, ref result, _player, GameManager.Instance.World.GetGameRandom());
		_blockValue = result.blockValue;
		if (_holdingData.itemValue.TextureFullArray.IsDefault || Block.list[_holdingData.itemValue.type].SelectAlternates)
		{
			block.PlaceBlock(GameManager.Instance.World, result, _player);
			return;
		}
		BlockChangeInfo blockChangeInfo = new BlockChangeInfo(_placementPos, _blockValue)
		{
			textureFull = _holdingData.itemValue.TextureFullArray,
			bChangeTexture = true
		};
		GameManager.Instance.World.SetBlocksRPC(new List<BlockChangeInfo> { blockChangeInfo });
	}

	// Token: 0x04000D08 RID: 3336
	[PublicizedFrom(EAccessModifier.Private)]
	public const int BlocksPerRow = 25;
}
