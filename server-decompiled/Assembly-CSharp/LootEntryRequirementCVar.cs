using System;
using System.Globalization;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x0200062E RID: 1582
[Preserve]
public class LootEntryRequirementCVar : BaseOperationLootEntryRequirement
{
	// Token: 0x0600337B RID: 13179 RVA: 0x0014DFDA File Offset: 0x0014C1DA
	public override void Init(XElement e)
	{
		base.Init(e);
		e.ParseAttribute("cvar", ref this.cvar);
		e.ParseAttribute("value", ref this.valueText);
	}

	// Token: 0x0600337C RID: 13180 RVA: 0x0014E011 File Offset: 0x0014C211
	[PublicizedFrom(EAccessModifier.Protected)]
	public override float LeftSide(EntityPlayer player)
	{
		if (player != null)
		{
			return player.Buffs.GetCustomVar(this.cvar);
		}
		return 0f;
	}

	// Token: 0x0600337D RID: 13181 RVA: 0x0014E033 File Offset: 0x0014C233
	[PublicizedFrom(EAccessModifier.Protected)]
	public override float RightSide(EntityPlayer player)
	{
		return StringParsers.ParseFloat(this.valueText, 0, -1, NumberStyles.Any);
	}

	// Token: 0x040028F6 RID: 10486
	[PublicizedFrom(EAccessModifier.Protected)]
	public string cvar;

	// Token: 0x040028F7 RID: 10487
	[PublicizedFrom(EAccessModifier.Protected)]
	public string valueText;
}
