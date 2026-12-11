using System;
using System.Globalization;
using UnityEngine.Scripting;

// Token: 0x020002FA RID: 762
[Preserve]
public class DialogRequirementCheckCVar : BaseDialogRequirement
{
	// Token: 0x17000268 RID: 616
	// (get) Token: 0x060015B6 RID: 5558 RVA: 0x000817BA File Offset: 0x0007F9BA
	public override BaseDialogRequirement.RequirementTypes RequirementType
	{
		get
		{
			return BaseDialogRequirement.RequirementTypes.CVar;
		}
	}

	// Token: 0x060015B7 RID: 5559 RVA: 0x000817BE File Offset: 0x0007F9BE
	public override bool CheckRequirement(EntityPlayer player, EntityNPC talkingTo)
	{
		int num = (int)player.GetCVar(base.ID);
		LocalPlayerUI.GetUIForPlayer(player as EntityPlayerLocal);
		return num == StringParsers.ParseSInt32(base.Value, 0, -1, NumberStyles.Integer);
	}
}
