using System;
using UnityEngine.Scripting;

// Token: 0x02000164 RID: 356
[Preserve]
public class BlockTrunkTip : BlockDamage
{
	// Token: 0x060009C9 RID: 2505 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool RotateVerticesOnCollisionCheck(BlockValue _blockValue)
	{
		return false;
	}
}
