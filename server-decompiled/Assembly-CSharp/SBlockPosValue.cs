using System;

// Token: 0x02000197 RID: 407
public struct SBlockPosValue
{
	// Token: 0x06000C5E RID: 3166 RVA: 0x0004CB4B File Offset: 0x0004AD4B
	public SBlockPosValue(Vector3i _blockPosition, BlockValue _blockValue)
	{
		this.blockPos = _blockPosition;
		this.blockValue = _blockValue;
	}

	// Token: 0x04000B17 RID: 2839
	public Vector3i blockPos;

	// Token: 0x04000B18 RID: 2840
	public BlockValue blockValue;
}
