using System;
using UnityEngine.Scripting;

// Token: 0x02000159 RID: 345
[Preserve]
public class BlockTallgrass : BlockPlant
{
	// Token: 0x06000986 RID: 2438 RVA: 0x00041CC4 File Offset: 0x0003FEC4
	public BlockTallgrass()
	{
		this.IsRandomlyTick = false;
	}

	// Token: 0x06000987 RID: 2439 RVA: 0x00041CD3 File Offset: 0x0003FED3
	public override bool CheckPlantAlive(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue)
	{
		if (!this.CanPlantStay(_world, _blockPos, _blockValue))
		{
			_world.SetBlockRPC(_blockPos, BlockValue.Air);
			return false;
		}
		return true;
	}

	// Token: 0x06000988 RID: 2440 RVA: 0x00041CF4 File Offset: 0x0003FEF4
	public override void OnBlockPlaceBefore(WorldBase _world, ref BlockPlacement.Result _bpResult, EntityAlive _ea, GameRandom _rnd)
	{
		_bpResult.blockValue.meta2and1 = this.CalcMeta(_rnd);
		_bpResult.blockValue.rotation = (byte)_rnd.RandomRange(32);
	}

	// Token: 0x06000989 RID: 2441 RVA: 0x00041D1E File Offset: 0x0003FF1E
	public override BlockValue OnBlockPlaced(WorldBase _world, Vector3i _blockPos, BlockValue _blockValue, GameRandom _rnd)
	{
		_blockValue.meta2and1 = this.CalcMeta(_rnd);
		_blockValue.rotation = (byte)_rnd.RandomRange(32);
		return _blockValue;
	}

	// Token: 0x0600098A RID: 2442 RVA: 0x00041D41 File Offset: 0x0003FF41
	[PublicizedFrom(EAccessModifier.Private)]
	public byte CalcMeta(GameRandom _rnd)
	{
		return (byte)(_rnd.RandomRange(6) | (_rnd.RandomRange(256) & -8));
	}
}
