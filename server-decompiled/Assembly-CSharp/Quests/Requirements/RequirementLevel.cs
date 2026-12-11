using System;
using UnityEngine.Scripting;

namespace Quests.Requirements
{
	// Token: 0x02001918 RID: 6424
	[Preserve]
	public class RequirementLevel : BaseRequirement
	{
		// Token: 0x0600C5B2 RID: 50610 RVA: 0x0048BE4C File Offset: 0x0048A04C
		public override void SetupRequirement()
		{
			string text = Localization.Get("RequirementLevel_keyword", false, null);
			this.expectedLevel = Convert.ToInt32(base.Value);
			base.Description = string.Format("{0} {1}", text, this.expectedLevel);
		}

		// Token: 0x0600C5B3 RID: 50611 RVA: 0x0048BE93 File Offset: 0x0048A093
		public override bool CheckRequirement()
		{
			return !base.OwnerQuest.Active || XUiM_Player.GetLevel(base.OwnerQuest.OwnerJournal.OwnerPlayer) >= this.expectedLevel;
		}

		// Token: 0x0600C5B4 RID: 50612 RVA: 0x0048BEC4 File Offset: 0x0048A0C4
		public override BaseRequirement Clone()
		{
			return new RequirementLevel
			{
				ID = base.ID,
				Value = base.Value,
				Phase = base.Phase
			};
		}

		// Token: 0x040095E7 RID: 38375
		[PublicizedFrom(EAccessModifier.Private)]
		public int expectedLevel;
	}
}
