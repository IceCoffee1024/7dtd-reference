using System;
using SandboxOptions;
using UnityEngine.Scripting;

// Token: 0x020002F9 RID: 761
[Preserve]
public class DialogRequirementCanTrade : BaseDialogRequirement
{
	// Token: 0x17000267 RID: 615
	// (get) Token: 0x060015B3 RID: 5555 RVA: 0x000817A2 File Offset: 0x0007F9A2
	public override BaseDialogRequirement.RequirementTypes RequirementType
	{
		get
		{
			return BaseDialogRequirement.RequirementTypes.CanTrade;
		}
	}

	// Token: 0x060015B4 RID: 5556 RVA: 0x000817A6 File Offset: 0x0007F9A6
	public override bool CheckRequirement(EntityPlayer player, EntityNPC talkingTo)
	{
		return SandboxOptionManager.GetBool(global::SandboxOptions.SandboxOptions.TradersEnabled);
	}
}
