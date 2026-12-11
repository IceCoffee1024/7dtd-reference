using System;

// Token: 0x020001C5 RID: 453
public class BlockRule<O, M>
{
	// Token: 0x06000DE3 RID: 3555 RVA: 0x0000640C File Offset: 0x0000460C
	public BlockRule()
	{
	}

	// Token: 0x06000DE4 RID: 3556 RVA: 0x0005BB3B File Offset: 0x00059D3B
	public BlockRule(O _output, M[] _mask)
	{
		this.Output = _output;
		this.Mask = _mask;
	}

	// Token: 0x04000BF2 RID: 3058
	public O Output;

	// Token: 0x04000BF3 RID: 3059
	public M[] Mask;
}
