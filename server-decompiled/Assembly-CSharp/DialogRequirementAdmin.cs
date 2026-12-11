using System;
using UnityEngine.Scripting;

// Token: 0x020002F7 RID: 759
[Preserve]
public class DialogRequirementAdmin : BaseDialogRequirement
{
	// Token: 0x17000265 RID: 613
	// (get) Token: 0x060015AB RID: 5547 RVA: 0x0006046D File Offset: 0x0005E66D
	public override BaseDialogRequirement.RequirementTypes RequirementType
	{
		get
		{
			return BaseDialogRequirement.RequirementTypes.Admin;
		}
	}

	// Token: 0x060015AC RID: 5548 RVA: 0x00081714 File Offset: 0x0007F914
	public override void SetupRequirement()
	{
		string text = Localization.Get("RequirementAdmin_keyword", false, null);
		base.Description = text;
	}

	// Token: 0x060015AD RID: 5549 RVA: 0x00081735 File Offset: 0x0007F935
	public override bool CheckRequirement(EntityPlayer player, EntityNPC talkingTo)
	{
		return GamePrefs.GetBool(EnumGamePrefs.DebugMenuEnabled);
	}

	// Token: 0x04000EA0 RID: 3744
	[PublicizedFrom(EAccessModifier.Private)]
	public string name = "";
}
