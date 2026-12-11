using System;

// Token: 0x02000C1F RID: 3103
public class PoiMapBlock
{
	// Token: 0x06005E10 RID: 24080 RVA: 0x0024B749 File Offset: 0x00249949
	public PoiMapBlock(BlockValue _blockValue, float _prob, int _offset)
	{
		this.blockValue = _blockValue;
		this.m_Prob = _prob;
		this.offset = _offset;
	}

	// Token: 0x04004901 RID: 18689
	public BlockValue blockValue;

	// Token: 0x04004902 RID: 18690
	public float m_Prob;

	// Token: 0x04004903 RID: 18691
	public int offset;
}
