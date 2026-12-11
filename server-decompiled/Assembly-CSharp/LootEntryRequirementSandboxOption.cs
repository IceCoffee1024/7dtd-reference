using System;
using System.Xml.Linq;
using SandboxOptions;
using UnityEngine.Scripting;

// Token: 0x02000632 RID: 1586
[Preserve]
public class LootEntryRequirementSandboxOption : BaseOperationLootEntryRequirement
{
	// Token: 0x0600338A RID: 13194 RVA: 0x0014E1C0 File Offset: 0x0014C3C0
	public override void Init(XElement e)
	{
		base.Init(e);
		string text = "";
		e.ParseAttribute("option", ref text);
		this.option = Enum.Parse<global::SandboxOptions.SandboxOptions>(text);
		e.ParseAttribute("value", ref this.value);
	}

	// Token: 0x0600338B RID: 13195 RVA: 0x0014E210 File Offset: 0x0014C410
	[PublicizedFrom(EAccessModifier.Protected)]
	public override float LeftSide(EntityPlayer player)
	{
		if (player != null)
		{
			return SandboxOptionManager.GetFloat(this.option);
		}
		return 0f;
	}

	// Token: 0x0600338C RID: 13196 RVA: 0x0014E22C File Offset: 0x0014C42C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override float RightSide(EntityPlayer player)
	{
		return this.value;
	}

	// Token: 0x040028FE RID: 10494
	[PublicizedFrom(EAccessModifier.Protected)]
	public global::SandboxOptions.SandboxOptions option;

	// Token: 0x040028FF RID: 10495
	[PublicizedFrom(EAccessModifier.Protected)]
	public float value;
}
