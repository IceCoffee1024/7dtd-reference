using System;
using UnityEngine.Scripting;

// Token: 0x02000156 RID: 342
[Preserve]
public class BlockStairs : Block
{
	// Token: 0x06000976 RID: 2422 RVA: 0x00041782 File Offset: 0x0003F982
	public override bool IsMovementBlocked(IBlockAccess _world, Vector3i _blockPos, BlockValue _blockValue, BlockFace _face)
	{
		return !_blockValue.ischild;
	}

	// Token: 0x06000977 RID: 2423 RVA: 0x00041782 File Offset: 0x0003F982
	public override bool IsMovementBlocked(IBlockAccess _world, Vector3i _blockPos, BlockValue _blockValue, BlockFaceFlag _sides)
	{
		return !_blockValue.ischild;
	}
}
