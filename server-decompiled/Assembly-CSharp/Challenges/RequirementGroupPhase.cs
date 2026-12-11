using System;
using System.Collections.Generic;

namespace Challenges
{
	// Token: 0x02001986 RID: 6534
	public class RequirementGroupPhase
	{
		// Token: 0x0600C94E RID: 51534 RVA: 0x0049A0AE File Offset: 0x004982AE
		public void AddChallengeObjective(BaseChallengeObjective obj)
		{
			this.RequirementObjectiveList.Add(obj);
		}

		// Token: 0x0600C94F RID: 51535 RVA: 0x0049A0BC File Offset: 0x004982BC
		public void AddHooks()
		{
			for (int i = 0; i < this.RequirementObjectiveList.Count; i++)
			{
				for (int j = 0; j < this.RequirementObjectiveList.Count; j++)
				{
					this.RequirementObjectiveList[j].HandleAddHooks();
				}
			}
		}

		// Token: 0x0600C950 RID: 51536 RVA: 0x0049A108 File Offset: 0x00498308
		public bool HandleCheckStatus()
		{
			bool flag = false;
			for (int i = 0; i < this.RequirementObjectiveList.Count; i++)
			{
				if (!this.RequirementObjectiveList[i].HandleCheckStatus())
				{
					flag = true;
				}
				this.RequirementObjectiveList[i].UpdateStatus();
			}
			return flag;
		}

		// Token: 0x0600C951 RID: 51537 RVA: 0x0049A154 File Offset: 0x00498354
		public void HandleRemoveHooks()
		{
			for (int i = 0; i < this.RequirementObjectiveList.Count; i++)
			{
				this.RequirementObjectiveList[i].HandleRemoveHooks();
			}
		}

		// Token: 0x0600C952 RID: 51538 RVA: 0x0049A188 File Offset: 0x00498388
		public void ResetComplete()
		{
			this.IsComplete = false;
			for (int i = 0; i < this.RequirementObjectiveList.Count; i++)
			{
				this.RequirementObjectiveList[i].ResetComplete();
			}
		}

		// Token: 0x0600C953 RID: 51539 RVA: 0x0049A1C4 File Offset: 0x004983C4
		public virtual void UpdateStatus()
		{
			for (int i = 0; i < this.RequirementObjectiveList.Count; i++)
			{
				this.RequirementObjectiveList[i].UpdateStatus();
			}
		}

		// Token: 0x0600C954 RID: 51540 RVA: 0x0049A1F8 File Offset: 0x004983F8
		public void Clone(RequirementGroupPhase phase)
		{
			for (int i = 0; i < phase.RequirementObjectiveList.Count; i++)
			{
				BaseChallengeObjective baseChallengeObjective = phase.RequirementObjectiveList[i].Clone();
				if (this.RequirementObjectiveList == null)
				{
					this.RequirementObjectiveList = new List<BaseChallengeObjective>();
				}
				this.RequirementObjectiveList.Add(baseChallengeObjective);
			}
		}

		// Token: 0x0600C955 RID: 51541 RVA: 0x0049A24C File Offset: 0x0049844C
		public RequirementGroupPhase Clone()
		{
			RequirementGroupPhase requirementGroupPhase = new RequirementGroupPhase();
			for (int i = 0; i < this.RequirementObjectiveList.Count; i++)
			{
				BaseChallengeObjective baseChallengeObjective = this.RequirementObjectiveList[i].Clone();
				if (this.RequirementObjectiveList == null)
				{
					this.RequirementObjectiveList = new List<BaseChallengeObjective>();
				}
				requirementGroupPhase.RequirementObjectiveList.Add(baseChallengeObjective);
			}
			return requirementGroupPhase;
		}

		// Token: 0x0600C956 RID: 51542 RVA: 0x0049A2A8 File Offset: 0x004984A8
		public Recipe GetItemRecipe()
		{
			for (int i = 0; i < this.RequirementObjectiveList.Count; i++)
			{
				Recipe recipeItem = this.RequirementObjectiveList[i].GetRecipeItem();
				if (recipeItem != null)
				{
					return recipeItem;
				}
			}
			return null;
		}

		// Token: 0x040097AC RID: 38828
		public List<BaseChallengeObjective> RequirementObjectiveList = new List<BaseChallengeObjective>();

		// Token: 0x040097AD RID: 38829
		public bool IsComplete;
	}
}
