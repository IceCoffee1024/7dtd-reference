using System;
using UnityEngine.Scripting;

// Token: 0x02000301 RID: 769
[Preserve]
public class DialogRequirementSkill : BaseDialogRequirement
{
	// Token: 0x1700026E RID: 622
	// (get) Token: 0x060015CD RID: 5581 RVA: 0x00081DC8 File Offset: 0x0007FFC8
	public override BaseDialogRequirement.RequirementTypes RequirementType
	{
		get
		{
			return BaseDialogRequirement.RequirementTypes.Skill;
		}
	}

	// Token: 0x060015CE RID: 5582 RVA: 0x00081DCC File Offset: 0x0007FFCC
	public override string GetRequiredDescription(EntityPlayer player)
	{
		ProgressionValue progressionValue = player.Progression.GetProgressionValue(base.ID);
		return string.Format("({0} {1})", Localization.Get(progressionValue.ProgressionClass.NameKey, false, null), Convert.ToInt32(base.Value));
	}

	// Token: 0x060015CF RID: 5583 RVA: 0x00081E17 File Offset: 0x00080017
	public override bool CheckRequirement(EntityPlayer player, EntityNPC talkingTo)
	{
		return player.Progression.GetProgressionValue(base.ID).Level > Convert.ToInt32(base.Value);
	}
}
