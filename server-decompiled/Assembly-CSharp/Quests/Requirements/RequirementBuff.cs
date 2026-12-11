using System;
using UnityEngine.Scripting;

namespace Quests.Requirements
{
	// Token: 0x02001914 RID: 6420
	[Preserve]
	public class RequirementBuff : BaseRequirement
	{
		// Token: 0x0600C5A4 RID: 50596 RVA: 0x0048BA60 File Offset: 0x00489C60
		public override void SetupRequirement()
		{
			string text = Localization.Get("RequirementBuff_keyword", false, null);
			base.Description = string.Format("{0} {1}", text, BuffManager.GetBuff(base.ID).Name);
		}

		// Token: 0x0600C5A5 RID: 50597 RVA: 0x0048BA9B File Offset: 0x00489C9B
		public override bool CheckRequirement()
		{
			return !base.OwnerQuest.Active || base.OwnerQuest.OwnerJournal.OwnerPlayer.Buffs.HasBuff(base.ID);
		}

		// Token: 0x0600C5A6 RID: 50598 RVA: 0x0048BAD1 File Offset: 0x00489CD1
		public override BaseRequirement Clone()
		{
			return new RequirementBuff
			{
				ID = base.ID,
				Value = base.Value,
				Phase = base.Phase
			};
		}

		// Token: 0x040095DF RID: 38367
		[PublicizedFrom(EAccessModifier.Private)]
		public string name = "";
	}
}
