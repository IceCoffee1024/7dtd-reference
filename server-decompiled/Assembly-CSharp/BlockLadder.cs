using System;
using UnityEngine.Scripting;

// Token: 0x02000127 RID: 295
[Preserve]
public class BlockLadder : Block
{
	// Token: 0x060007C7 RID: 1991 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsElevator()
	{
		return true;
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x00036D40 File Offset: 0x00034F40
	public override bool IsElevator(int rotation)
	{
		return BlockLadder.climbableRotations[rotation] > 0;
	}

	// Token: 0x0400091A RID: 2330
	[PublicizedFrom(EAccessModifier.Private)]
	public static byte[] climbableRotations = new byte[]
	{
		1, 1, 1, 1, 1, 1, 1, 1, 0, 1,
		0, 1, 1, 0, 1, 0, 0, 1, 0, 1,
		1, 0, 1, 0, 0, 0, 0, 0, 0, 0,
		0, 0
	};
}
