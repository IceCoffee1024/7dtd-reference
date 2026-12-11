using System;

// Token: 0x020010FE RID: 4350
public class DisplayInfoEntry
{
	// Token: 0x17001034 RID: 4148
	// (get) Token: 0x06008A42 RID: 35394 RVA: 0x0034DE98 File Offset: 0x0034C098
	// (set) Token: 0x06008A43 RID: 35395 RVA: 0x0034DEA0 File Offset: 0x0034C0A0
	public FastTags<TagGroup.Global> Tags
	{
		get
		{
			return this.tags;
		}
		set
		{
			this.tags = value;
			this.TagsSet = true;
		}
	}

	// Token: 0x040066C4 RID: 26308
	[PublicizedFrom(EAccessModifier.Private)]
	public FastTags<TagGroup.Global> tags = FastTags<TagGroup.Global>.none;

	// Token: 0x040066C5 RID: 26309
	public bool TagsSet;

	// Token: 0x040066C6 RID: 26310
	public PassiveEffects StatType;

	// Token: 0x040066C7 RID: 26311
	public string CustomName = "";

	// Token: 0x040066C8 RID: 26312
	public string TitleOverride;

	// Token: 0x040066C9 RID: 26313
	public DisplayInfoEntry.DisplayTypes DisplayType;

	// Token: 0x040066CA RID: 26314
	public bool ShowInverted;

	// Token: 0x040066CB RID: 26315
	public bool NegativePreferred;

	// Token: 0x040066CC RID: 26316
	public bool DisplayLeadingPlus;

	// Token: 0x020010FF RID: 4351
	public enum DisplayTypes
	{
		// Token: 0x040066CE RID: 26318
		Integer,
		// Token: 0x040066CF RID: 26319
		Decimal1,
		// Token: 0x040066D0 RID: 26320
		Decimal2,
		// Token: 0x040066D1 RID: 26321
		Bool,
		// Token: 0x040066D2 RID: 26322
		Percent,
		// Token: 0x040066D3 RID: 26323
		Time
	}
}
