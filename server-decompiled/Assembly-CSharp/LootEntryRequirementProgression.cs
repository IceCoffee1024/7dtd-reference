using System;
using System.Globalization;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x0200062F RID: 1583
[Preserve]
public class LootEntryRequirementProgression : BaseOperationLootEntryRequirement
{
	// Token: 0x0600337F RID: 13183 RVA: 0x0014E04F File Offset: 0x0014C24F
	public override void Init(XElement e)
	{
		base.Init(e);
		e.ParseAttribute("name", ref this.progressionName);
		e.ParseAttribute("value", ref this.valueText);
	}

	// Token: 0x06003380 RID: 13184 RVA: 0x0014E088 File Offset: 0x0014C288
	[PublicizedFrom(EAccessModifier.Protected)]
	public override float LeftSide(EntityPlayer player)
	{
		if (player != null)
		{
			ProgressionValue progressionValue = player.Progression.GetProgressionValue(this.progressionName);
			if (progressionValue != null)
			{
				return progressionValue.GetCalculatedLevel(player);
			}
		}
		return 0f;
	}

	// Token: 0x06003381 RID: 13185 RVA: 0x0014E0C0 File Offset: 0x0014C2C0
	[PublicizedFrom(EAccessModifier.Protected)]
	public override float RightSide(EntityPlayer player)
	{
		return StringParsers.ParseFloat(this.valueText, 0, -1, NumberStyles.Any);
	}

	// Token: 0x040028F8 RID: 10488
	[PublicizedFrom(EAccessModifier.Protected)]
	public string progressionName;

	// Token: 0x040028F9 RID: 10489
	[PublicizedFrom(EAccessModifier.Protected)]
	public string valueText;
}
