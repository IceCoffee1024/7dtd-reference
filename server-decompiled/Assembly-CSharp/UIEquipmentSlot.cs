using System;
using UnityEngine;

// Token: 0x0200003C RID: 60
[AddComponentMenu("NGUI/Examples/UI Equipment Slot")]
public class UIEquipmentSlot : UIItemSlot
{
	// Token: 0x17000016 RID: 22
	// (get) Token: 0x0600015E RID: 350 RVA: 0x0000EB6C File Offset: 0x0000CD6C
	public override InvGameItem observedItem
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			if (!(this.equipment != null))
			{
				return null;
			}
			return this.equipment.GetItem(this.slot);
		}
	}

	// Token: 0x0600015F RID: 351 RVA: 0x0000EB8F File Offset: 0x0000CD8F
	[PublicizedFrom(EAccessModifier.Protected)]
	public override InvGameItem Replace(InvGameItem item)
	{
		if (!(this.equipment != null))
		{
			return item;
		}
		return this.equipment.Replace(this.slot, item);
	}

	// Token: 0x040001F0 RID: 496
	public InvEquipment equipment;

	// Token: 0x040001F1 RID: 497
	public InvBaseItem.Slot slot;
}
