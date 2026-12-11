using System;

// Token: 0x020008C6 RID: 2246
public class TraderStageTemplate
{
	// Token: 0x06004082 RID: 16514 RVA: 0x00195209 File Offset: 0x00193409
	public bool IsWithin(int traderStage, int quality)
	{
		return (this.Min == -1 || this.Min <= traderStage) && (this.Max == -1 || this.Max >= traderStage) && (this.Quality == -1 || quality == this.Quality);
	}

	// Token: 0x04003486 RID: 13446
	public int Min = -1;

	// Token: 0x04003487 RID: 13447
	public int Max = -1;

	// Token: 0x04003488 RID: 13448
	public int Quality = -1;
}
