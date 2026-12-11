using System;
using UnityEngine.Scripting;

// Token: 0x020002F8 RID: 760
[Preserve]
public class DialogRequirementBuff : BaseDialogRequirement
{
	// Token: 0x17000266 RID: 614
	// (get) Token: 0x060015AF RID: 5551 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override BaseDialogRequirement.RequirementTypes RequirementType
	{
		get
		{
			return BaseDialogRequirement.RequirementTypes.Buff;
		}
	}

	// Token: 0x060015B0 RID: 5552 RVA: 0x00081754 File Offset: 0x0007F954
	public override void SetupRequirement()
	{
		string text = Localization.Get("RequirementBuff_keyword", false, null);
		base.Description = string.Format("{0} {1}", text, BuffManager.GetBuff(base.ID).Name);
	}

	// Token: 0x060015B1 RID: 5553 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool CheckRequirement(EntityPlayer player, EntityNPC talkingTo)
	{
		return false;
	}

	// Token: 0x04000EA1 RID: 3745
	[PublicizedFrom(EAccessModifier.Private)]
	public string name = "";
}
