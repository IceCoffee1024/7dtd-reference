using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x0200062D RID: 1581
[Preserve]
public class LootEntryRequirementBiome : BaseLootEntryRequirement
{
	// Token: 0x06003378 RID: 13176 RVA: 0x0014DF70 File Offset: 0x0014C170
	public override void Init(XElement e)
	{
		base.Init(e);
		string text = "";
		if (e.ParseAttribute("biomes", ref text))
		{
			this.biomes = text.Split(',', StringSplitOptions.None);
			return;
		}
		this.biomes = new string[0];
	}

	// Token: 0x06003379 RID: 13177 RVA: 0x0014DFBA File Offset: 0x0014C1BA
	public override bool CheckRequirement(EntityPlayer player)
	{
		return this.biomes.ContainsCaseInsensitive(player.biomeStandingOn.m_sBiomeName);
	}

	// Token: 0x040028F5 RID: 10485
	[PublicizedFrom(EAccessModifier.Private)]
	public string[] biomes;
}
