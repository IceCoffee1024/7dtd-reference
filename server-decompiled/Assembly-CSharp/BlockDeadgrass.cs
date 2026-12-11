using System;
using UnityEngine.Scripting;

// Token: 0x0200011E RID: 286
[Preserve]
public class BlockDeadgrass : Block
{
	// Token: 0x0600078A RID: 1930 RVA: 0x000356CB File Offset: 0x000338CB
	public override void Init()
	{
		base.Init();
		this.IsDecoration = true;
	}

	// Token: 0x0600078B RID: 1931 RVA: 0x000356DC File Offset: 0x000338DC
	public override void OnNeighborBlockChange(WorldBase world, Vector3i _myBlockPos, BlockValue _myBlockValue, Vector3i _blockPosThatChanged, BlockValue _newNeighborBlockValue, BlockValue _oldNeighborBlockValue)
	{
		if (_blockPosThatChanged.x == _myBlockPos.x && _blockPosThatChanged.z == _myBlockPos.z && _blockPosThatChanged.y == _myBlockPos.y - 1 && !_newNeighborBlockValue.Block.shape.IsSolidCube)
		{
			world.SetBlockRPC(_myBlockPos, BlockValue.Air);
		}
	}

	// Token: 0x0600078C RID: 1932 RVA: 0x0003573C File Offset: 0x0003393C
	public override BlockValue OnBlockPlaced(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, GameRandom _rnd)
	{
		_blockValue.meta = (byte)_rnd.RandomRange(16);
		return _blockValue;
	}

	// Token: 0x0600078D RID: 1933 RVA: 0x00035750 File Offset: 0x00033950
	public override void OnBlockPlaceBefore(WorldBase _world, ref BlockPlacement.Result _bpResult, EntityAlive _ea, GameRandom _rnd)
	{
		_bpResult.blockValue.meta = (byte)_rnd.RandomRange(16);
	}
}
