using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace Challenges
{
	// Token: 0x02001985 RID: 6533
	[Preserve]
	public class BaseRequirementObjectiveGroup
	{
		// Token: 0x17001998 RID: 6552
		// (get) Token: 0x0600C93F RID: 51519 RVA: 0x00499E08 File Offset: 0x00498008
		public int Count
		{
			get
			{
				if (this.PhaseList == null)
				{
					return 0;
				}
				return this.PhaseList[this.currentIndex].RequirementObjectiveList.Count;
			}
		}

		// Token: 0x0600C940 RID: 51520 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void CreateRequirements()
		{
		}

		// Token: 0x17001999 RID: 6553
		// (get) Token: 0x0600C941 RID: 51521 RVA: 0x00499E2F File Offset: 0x0049802F
		public List<BaseChallengeObjective> CurrentObjectiveList
		{
			get
			{
				if (this.PhaseList == null)
				{
					return null;
				}
				return this.PhaseList[this.currentIndex].RequirementObjectiveList;
			}
		}

		// Token: 0x0600C942 RID: 51522 RVA: 0x00499E54 File Offset: 0x00498054
		public void HandleAddHooks()
		{
			if (this.PhaseList.Count == 0)
			{
				this.CreateRequirements();
			}
			for (int i = 0; i < this.PhaseList.Count; i++)
			{
				this.PhaseList[i].AddHooks();
			}
			this.CheckPrerequisites();
		}

		// Token: 0x0600C943 RID: 51523 RVA: 0x00499EA4 File Offset: 0x004980A4
		public void CheckPrerequisites()
		{
			if (this.PhaseList.Count == 0)
			{
				this.CreateRequirements();
			}
			this.NeedsPreRequisites = false;
			for (int i = 0; i < this.PhaseList.Count; i++)
			{
				if (this.PhaseList[i].HandleCheckStatus())
				{
					this.currentIndex = i;
					this.NeedsPreRequisites = true;
					return;
				}
			}
		}

		// Token: 0x0600C944 RID: 51524 RVA: 0x00499F04 File Offset: 0x00498104
		public void HandleRemoveHooks()
		{
			for (int i = 0; i < this.PhaseList.Count; i++)
			{
				this.PhaseList[i].HandleRemoveHooks();
			}
		}

		// Token: 0x0600C945 RID: 51525 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual bool HasPrerequisiteCondition()
		{
			return false;
		}

		// Token: 0x0600C946 RID: 51526 RVA: 0x00499F38 File Offset: 0x00498138
		public void ResetObjectives()
		{
			if (this.PhaseList != null)
			{
				for (int i = 0; i < this.PhaseList.Count; i++)
				{
					this.PhaseList[i].ResetComplete();
				}
			}
		}

		// Token: 0x0600C947 RID: 51527 RVA: 0x00499F74 File Offset: 0x00498174
		public void ClonePhases(BaseRequirementObjectiveGroup group)
		{
			if (group.PhaseList != null)
			{
				for (int i = 0; i < group.PhaseList.Count; i++)
				{
					RequirementGroupPhase requirementGroupPhase = group.PhaseList[i].Clone();
					this.PhaseList.Add(requirementGroupPhase);
				}
			}
		}

		// Token: 0x0600C948 RID: 51528 RVA: 0x00499FC0 File Offset: 0x004981C0
		public virtual bool HandleCheckStatus()
		{
			if (this.PhaseList.Count == 0)
			{
				this.CreateRequirements();
			}
			this.ResetObjectives();
			for (int i = 0; i < this.PhaseList.Count; i++)
			{
				if (this.CheckPhaseStatus(i) && this.PhaseList[i].HandleCheckStatus())
				{
					this.currentIndex = i;
					this.NeedsPreRequisites = true;
					return true;
				}
				this.PhaseList[i].IsComplete = true;
			}
			return false;
		}

		// Token: 0x0600C949 RID: 51529 RVA: 0x0001FF61 File Offset: 0x0001E161
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual bool CheckPhaseStatus(int index)
		{
			return true;
		}

		// Token: 0x0600C94A RID: 51530 RVA: 0x0049A03C File Offset: 0x0049823C
		public virtual void UpdateStatus()
		{
			for (int i = 0; i < this.PhaseList.Count; i++)
			{
				if (!this.PhaseList[i].IsComplete)
				{
					this.PhaseList[i].UpdateStatus();
				}
			}
		}

		// Token: 0x0600C94B RID: 51531 RVA: 0x0001FF22 File Offset: 0x0001E122
		public virtual BaseRequirementObjectiveGroup Clone()
		{
			return null;
		}

		// Token: 0x0600C94C RID: 51532 RVA: 0x0049A083 File Offset: 0x00498283
		public Recipe GetItemRecipe()
		{
			return this.PhaseList[this.currentIndex].GetItemRecipe();
		}

		// Token: 0x040097A8 RID: 38824
		public Challenge Owner;

		// Token: 0x040097A9 RID: 38825
		public List<RequirementGroupPhase> PhaseList = new List<RequirementGroupPhase>();

		// Token: 0x040097AA RID: 38826
		[PublicizedFrom(EAccessModifier.Protected)]
		public int currentIndex;

		// Token: 0x040097AB RID: 38827
		public bool NeedsPreRequisites;
	}
}
