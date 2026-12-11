using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace Quests.Requirements
{
	// Token: 0x02001915 RID: 6421
	[Preserve]
	public class RequirementGroup : BaseRequirement
	{
		// Token: 0x170018F0 RID: 6384
		// (get) Token: 0x0600C5A8 RID: 50600 RVA: 0x0048BB0F File Offset: 0x00489D0F
		// (set) Token: 0x0600C5A9 RID: 50601 RVA: 0x0048BB17 File Offset: 0x00489D17
		public RequirementGroup.GroupOperator Operator { get; set; }

		// Token: 0x0600C5AA RID: 50602 RVA: 0x0048BB20 File Offset: 0x00489D20
		public override void SetupRequirement()
		{
			this.Operator = EnumUtils.Parse<RequirementGroup.GroupOperator>(base.Value, false);
			for (int i = 0; i < this.ChildRequirements.Count; i++)
			{
				this.ChildRequirements[i].OwnerQuest = base.OwnerQuest;
				this.ChildRequirements[i].SetupRequirement();
			}
			if (string.IsNullOrEmpty(base.ID))
			{
				if (this.ChildRequirements.Count > 0)
				{
					base.Description = this.ChildRequirements[0].Description;
					return;
				}
			}
			else
			{
				base.Description = Localization.Get(base.ID, false, null);
			}
		}

		// Token: 0x0600C5AB RID: 50603 RVA: 0x0048BBC4 File Offset: 0x00489DC4
		public override bool CheckRequirement()
		{
			if (!base.OwnerQuest.Active)
			{
				return true;
			}
			bool flag = this.Operator == RequirementGroup.GroupOperator.AND;
			for (int i = 0; i < this.ChildRequirements.Count; i++)
			{
				bool flag2 = this.ChildRequirements[i].CheckRequirement();
				if (this.Operator == RequirementGroup.GroupOperator.AND)
				{
					if (!flag2)
					{
						return false;
					}
				}
				else if (this.Operator == RequirementGroup.GroupOperator.OR && flag2)
				{
					return true;
				}
			}
			return flag;
		}

		// Token: 0x0600C5AC RID: 50604 RVA: 0x0048BC30 File Offset: 0x00489E30
		public override BaseRequirement Clone()
		{
			RequirementGroup requirementGroup = new RequirementGroup();
			requirementGroup.ID = base.ID;
			requirementGroup.Value = base.Value;
			requirementGroup.Phase = base.Phase;
			for (int i = 0; i < this.ChildRequirements.Count; i++)
			{
				requirementGroup.ChildRequirements.Add(this.ChildRequirements[i].Clone());
			}
			return requirementGroup;
		}

		// Token: 0x040095E0 RID: 38368
		public List<BaseRequirement> ChildRequirements = new List<BaseRequirement>();

		// Token: 0x02001916 RID: 6422
		public enum GroupOperator
		{
			// Token: 0x040095E3 RID: 38371
			AND,
			// Token: 0x040095E4 RID: 38372
			OR
		}
	}
}
