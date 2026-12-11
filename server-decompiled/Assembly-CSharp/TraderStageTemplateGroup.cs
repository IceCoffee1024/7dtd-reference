using System;
using System.Collections.Generic;

// Token: 0x020008C5 RID: 2245
public class TraderStageTemplateGroup
{
	// Token: 0x06004080 RID: 16512 RVA: 0x001951B0 File Offset: 0x001933B0
	public bool IsWithin(int traderStage, int quality)
	{
		for (int i = 0; i < this.Templates.Count; i++)
		{
			if (this.Templates[i].IsWithin(traderStage, quality))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04003484 RID: 13444
	public string Name = "";

	// Token: 0x04003485 RID: 13445
	public List<TraderStageTemplate> Templates = new List<TraderStageTemplate>();
}
