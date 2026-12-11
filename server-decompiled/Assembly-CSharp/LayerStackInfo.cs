using System;

// Token: 0x02000AAB RID: 2731
public struct LayerStackInfo
{
	// Token: 0x060051EE RID: 20974 RVA: 0x001F5FBE File Offset: 0x001F41BE
	public LayerStackInfo(int startCompStackIndex, int startUVStackIndex)
	{
		this.GroupDepth = 0;
		this.MaxCompStackIndex = startCompStackIndex;
		this.MaxUVStackIndex = startUVStackIndex;
	}

	// Token: 0x04003F45 RID: 16197
	public int GroupDepth;

	// Token: 0x04003F46 RID: 16198
	public int MaxCompStackIndex;

	// Token: 0x04003F47 RID: 16199
	public int MaxUVStackIndex;
}
