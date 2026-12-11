using System;
using System.Security.Cryptography;
using UnityEngine.Scripting;

// Token: 0x020001AC RID: 428
[Preserve]
public class BlockShapeInvisible : BlockShape
{
	// Token: 0x06000CDA RID: 3290 RVA: 0x00050D48 File Offset: 0x0004EF48
	public BlockShapeInvisible()
	{
		this.IsSolidCube = false;
		this.IsSolidSpace = false;
		this.LightOpacity = 0;
	}

	// Token: 0x06000CDB RID: 3291 RVA: 0x00050D65 File Offset: 0x0004EF65
	public override void Init(Block _block)
	{
		base.Init(_block);
	}

	// Token: 0x06000CDC RID: 3292 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool isRenderFace(BlockValue _blockValue, BlockFace _face, BlockValue _adjBlockValue)
	{
		return false;
	}

	// Token: 0x06000CDD RID: 3293 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override int getFacesDrawnFullBitfield(BlockValue _blockValue)
	{
		return 0;
	}

	// Token: 0x06000CDE RID: 3294 RVA: 0x000027FC File Offset: 0x000009FC
	public override void CalculateCollisionHash(IncrementalHash calcHash)
	{
	}
}
