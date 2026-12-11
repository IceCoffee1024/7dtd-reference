using System;

// Token: 0x02000AED RID: 2797
public struct LevelRequirement
{
	// Token: 0x06005328 RID: 21288 RVA: 0x001FF6B8 File Offset: 0x001FD8B8
	public LevelRequirement(int _level)
	{
		this.Level = _level;
		this.Requirements = null;
	}

	// Token: 0x040040FE RID: 16638
	public readonly int Level;

	// Token: 0x040040FF RID: 16639
	public RequirementGroup Requirements;
}
