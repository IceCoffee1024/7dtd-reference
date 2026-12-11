using System;
using UnityEngine.Scripting;

// Token: 0x020005FC RID: 1532
[Preserve]
public class ItemClassArmor : ItemClass
{
	// Token: 0x0600322C RID: 12844 RVA: 0x001456FD File Offset: 0x001438FD
	public override bool KeepOnDeath()
	{
		return this.keepOnDeath;
	}

	// Token: 0x0600322D RID: 12845 RVA: 0x00145708 File Offset: 0x00143908
	public override void Init()
	{
		base.Init();
		string text = "";
		this.Properties.ParseString("ArmorGroup", ref text);
		this.ArmorGroup = text.Split(',', StringSplitOptions.None);
		if (this.Properties.Values.ContainsKey("EquipSlot"))
		{
			this.EquipSlot = EnumUtils.Parse<EquipmentSlots>(this.Properties.Values["EquipSlot"], false);
		}
		this.Properties.ParseBool("IsCosmetic", ref this.IsCosmetic);
		this.Properties.ParseBool("KeepOnDeath", ref this.keepOnDeath);
		this.Properties.ParseBool("AllowUnEquip", ref this.AllowUnEquip);
		this.Properties.ParseBool("AutoEquip", ref this.AutoEquip);
		this.Properties.ParseString("ReplaceByTag", ref this.ReplaceByTag);
	}

	// Token: 0x0600322E RID: 12846 RVA: 0x001457E8 File Offset: 0x001439E8
	public override bool CanEquip()
	{
		return (World.TemperatureSurvival || World.StormFrequency != 0f || this.EquipSlot.SlotType() != EquipmentSlotType.Clothing) && (World.BiomeProgressionEnabled || this.EquipSlot.SlotType() != EquipmentSlotType.BiomeGear);
	}

	// Token: 0x04002753 RID: 10067
	public const string PropEquipSlot = "EquipSlot";

	// Token: 0x04002754 RID: 10068
	[PublicizedFrom(EAccessModifier.Private)]
	public const string PropArmorGroup = "ArmorGroup";

	// Token: 0x04002755 RID: 10069
	[PublicizedFrom(EAccessModifier.Private)]
	public const string PropIsCosmetic = "IsCosmetic";

	// Token: 0x04002756 RID: 10070
	[PublicizedFrom(EAccessModifier.Private)]
	public const string PropKeepOnDeath = "KeepOnDeath";

	// Token: 0x04002757 RID: 10071
	[PublicizedFrom(EAccessModifier.Private)]
	public const string PropAllowUnEquip = "AllowUnEquip";

	// Token: 0x04002758 RID: 10072
	[PublicizedFrom(EAccessModifier.Private)]
	public const string PropAutoEquip = "AutoEquip";

	// Token: 0x04002759 RID: 10073
	[PublicizedFrom(EAccessModifier.Private)]
	public const string PropReplaceByTag = "ReplaceByTag";

	// Token: 0x0400275A RID: 10074
	public EquipmentSlots EquipSlot = EquipmentSlots.Count;

	// Token: 0x0400275B RID: 10075
	public string[] ArmorGroup;

	// Token: 0x0400275C RID: 10076
	public bool IsCosmetic = true;

	// Token: 0x0400275D RID: 10077
	public int CosmeticID = -1;

	// Token: 0x0400275E RID: 10078
	[PublicizedFrom(EAccessModifier.Private)]
	public bool keepOnDeath;

	// Token: 0x0400275F RID: 10079
	public bool AllowUnEquip = true;

	// Token: 0x04002760 RID: 10080
	public bool AutoEquip;

	// Token: 0x04002761 RID: 10081
	public string ReplaceByTag;
}
