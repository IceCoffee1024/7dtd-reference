using System;
using UnityEngine.Scripting;

// Token: 0x02000126 RID: 294
[Preserve]
public class BlockJumpPad : Block
{
	// Token: 0x060007C4 RID: 1988 RVA: 0x00036D2D File Offset: 0x00034F2D
	public override void OnEntityWalking(WorldBase _world, int _x, int _y, int _z, BlockValue _blockValue, Entity entity)
	{
		entity.motion.y = 3f;
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override BlockFace getInventoryFace()
	{
		return BlockFace.Top;
	}
}
