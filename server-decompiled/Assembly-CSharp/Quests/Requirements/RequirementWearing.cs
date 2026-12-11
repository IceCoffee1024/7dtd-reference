using System;
using UnityEngine.Scripting;

namespace Quests.Requirements
{
	// Token: 0x02001919 RID: 6425
	[Preserve]
	public class RequirementWearing : BaseRequirement
	{
		// Token: 0x0600C5B6 RID: 50614 RVA: 0x0048BEF8 File Offset: 0x0048A0F8
		public override void SetupRequirement()
		{
			string text = Localization.Get("RequirementWearing_keyword", false, null);
			this.expectedItem = ItemClass.GetItem(base.ID, false);
			this.expectedItemClass = ItemClass.GetItemClass(base.ID, false);
			base.Description = string.Format("{0} {1}", text, this.expectedItemClass.GetLocalizedItemName());
		}

		// Token: 0x0600C5B7 RID: 50615 RVA: 0x0048BF52 File Offset: 0x0048A152
		public override bool CheckRequirement()
		{
			return !base.OwnerQuest.Active || LocalPlayerUI.GetUIForPlayer(base.OwnerQuest.OwnerJournal.OwnerPlayer).xui.PlayerEquipment.IsWearing(this.expectedItem);
		}

		// Token: 0x0600C5B8 RID: 50616 RVA: 0x0048BF8D File Offset: 0x0048A18D
		public override BaseRequirement Clone()
		{
			return new RequirementWearing
			{
				ID = base.ID,
				Value = base.Value,
				Phase = base.Phase
			};
		}

		// Token: 0x040095E8 RID: 38376
		[PublicizedFrom(EAccessModifier.Private)]
		public ItemValue expectedItem = ItemValue.None;

		// Token: 0x040095E9 RID: 38377
		[PublicizedFrom(EAccessModifier.Private)]
		public ItemClass expectedItemClass;
	}
}
