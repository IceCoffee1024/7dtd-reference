using System;
using System.Collections.Generic;

// Token: 0x020002F4 RID: 756
public abstract class BaseDialogRequirement
{
	// Token: 0x1700025D RID: 605
	// (get) Token: 0x06001596 RID: 5526 RVA: 0x0008169C File Offset: 0x0007F89C
	// (set) Token: 0x06001597 RID: 5527 RVA: 0x000816A4 File Offset: 0x0007F8A4
	public string ID { get; set; }

	// Token: 0x1700025E RID: 606
	// (get) Token: 0x06001598 RID: 5528 RVA: 0x000816AD File Offset: 0x0007F8AD
	// (set) Token: 0x06001599 RID: 5529 RVA: 0x000816B5 File Offset: 0x0007F8B5
	public string Value { get; set; }

	// Token: 0x1700025F RID: 607
	// (get) Token: 0x0600159A RID: 5530 RVA: 0x000816BE File Offset: 0x0007F8BE
	// (set) Token: 0x0600159B RID: 5531 RVA: 0x000816C6 File Offset: 0x0007F8C6
	public string Tag { get; set; }

	// Token: 0x17000260 RID: 608
	// (get) Token: 0x0600159C RID: 5532 RVA: 0x000816CF File Offset: 0x0007F8CF
	// (set) Token: 0x0600159D RID: 5533 RVA: 0x000816D7 File Offset: 0x0007F8D7
	public Dialog Owner { get; set; }

	// Token: 0x17000261 RID: 609
	// (get) Token: 0x0600159E RID: 5534 RVA: 0x000816E0 File Offset: 0x0007F8E0
	// (set) Token: 0x0600159F RID: 5535 RVA: 0x000816E8 File Offset: 0x0007F8E8
	public BaseDialogRequirement.RequirementVisibilityTypes RequirementVisibilityType { get; set; }

	// Token: 0x17000262 RID: 610
	// (get) Token: 0x060015A0 RID: 5536 RVA: 0x000816F1 File Offset: 0x0007F8F1
	// (set) Token: 0x060015A1 RID: 5537 RVA: 0x000816F9 File Offset: 0x0007F8F9
	public string Description
	{
		get; [PublicizedFrom(EAccessModifier.Protected)]
		set;
	}

	// Token: 0x17000263 RID: 611
	// (get) Token: 0x060015A2 RID: 5538 RVA: 0x00081702 File Offset: 0x0007F902
	// (set) Token: 0x060015A3 RID: 5539 RVA: 0x0008170A File Offset: 0x0007F90A
	public string StatusText
	{
		get; [PublicizedFrom(EAccessModifier.Protected)]
		set;
	}

	// Token: 0x060015A4 RID: 5540 RVA: 0x0001FF22 File Offset: 0x0001E122
	public virtual List<string> GetRequirementIDTypes()
	{
		return null;
	}

	// Token: 0x17000264 RID: 612
	// (get) Token: 0x060015A5 RID: 5541 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual BaseDialogRequirement.RequirementTypes RequirementType
	{
		get
		{
			return BaseDialogRequirement.RequirementTypes.Buff;
		}
	}

	// Token: 0x060015A6 RID: 5542 RVA: 0x00032197 File Offset: 0x00030397
	public virtual string GetRequiredDescription(EntityPlayer player)
	{
		return "";
	}

	// Token: 0x060015A7 RID: 5543 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void SetupRequirement()
	{
	}

	// Token: 0x060015A8 RID: 5544 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool CheckRequirement(EntityPlayer player, EntityNPC talkingTo)
	{
		return false;
	}

	// Token: 0x060015A9 RID: 5545 RVA: 0x0001FF22 File Offset: 0x0001E122
	public virtual BaseDialogRequirement Clone()
	{
		return null;
	}

	// Token: 0x060015AA RID: 5546 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Protected)]
	public BaseDialogRequirement()
	{
	}

	// Token: 0x020002F5 RID: 757
	public enum RequirementTypes
	{
		// Token: 0x04000E91 RID: 3729
		Buff,
		// Token: 0x04000E92 RID: 3730
		QuestStatus,
		// Token: 0x04000E93 RID: 3731
		QuestsAvailable,
		// Token: 0x04000E94 RID: 3732
		QuestTier,
		// Token: 0x04000E95 RID: 3733
		QuestTierHighest,
		// Token: 0x04000E96 RID: 3734
		QuestEditorTag,
		// Token: 0x04000E97 RID: 3735
		Skill,
		// Token: 0x04000E98 RID: 3736
		Admin,
		// Token: 0x04000E99 RID: 3737
		DroneState,
		// Token: 0x04000E9A RID: 3738
		DroneStateExclude,
		// Token: 0x04000E9B RID: 3739
		CVar,
		// Token: 0x04000E9C RID: 3740
		CanTrade
	}

	// Token: 0x020002F6 RID: 758
	public enum RequirementVisibilityTypes
	{
		// Token: 0x04000E9E RID: 3742
		AlternateText,
		// Token: 0x04000E9F RID: 3743
		Hide
	}
}
