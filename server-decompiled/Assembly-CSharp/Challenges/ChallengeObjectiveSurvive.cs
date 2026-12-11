using System;
using UnityEngine.Scripting;

namespace Challenges
{
	// Token: 0x0200197D RID: 6525
	[Preserve]
	public class ChallengeObjectiveSurvive : BaseChallengeObjective
	{
		// Token: 0x17001984 RID: 6532
		// (get) Token: 0x0600C8F6 RID: 51446 RVA: 0x00498F6A File Offset: 0x0049716A
		public override ChallengeObjectiveType ObjectiveType
		{
			get
			{
				return ChallengeObjectiveType.Survive;
			}
		}

		// Token: 0x17001985 RID: 6533
		// (get) Token: 0x0600C8F7 RID: 51447 RVA: 0x00498F6E File Offset: 0x0049716E
		public override string DescriptionText
		{
			get
			{
				return Localization.Get("challengeObjectiveSurvive", false, null) + ":";
			}
		}

		// Token: 0x17001986 RID: 6534
		// (get) Token: 0x0600C8F8 RID: 51448 RVA: 0x00498F86 File Offset: 0x00497186
		public override string StatusText
		{
			get
			{
				return string.Format("{0}/{1}", XUiM_PlayerBuffs.GetTimeString((float)this.current * 60f), XUiM_PlayerBuffs.GetTimeString((float)this.MaxCount * 60f));
			}
		}

		// Token: 0x0600C8F9 RID: 51449 RVA: 0x000027FC File Offset: 0x000009FC
		public override void Init()
		{
		}

		// Token: 0x0600C8FA RID: 51450 RVA: 0x00498FB8 File Offset: 0x004971B8
		public override void HandleAddHooks()
		{
			QuestEventManager.Current.TimeSurvive += this.Current_TimeSurvive;
			base.Current = (int)base.Player.longestLife;
			if (base.Current >= this.MaxCount)
			{
				base.Current = this.MaxCount;
				this.CheckObjectiveComplete(true);
			}
		}

		// Token: 0x0600C8FB RID: 51451 RVA: 0x0049900F File Offset: 0x0049720F
		public override void HandleRemoveHooks()
		{
			QuestEventManager.Current.TimeSurvive -= this.Current_TimeSurvive;
		}

		// Token: 0x0600C8FC RID: 51452 RVA: 0x00499027 File Offset: 0x00497227
		[PublicizedFrom(EAccessModifier.Private)]
		public void Current_TimeSurvive(float val)
		{
			if (this.CheckBaseRequirements())
			{
				return;
			}
			base.Current = (int)val;
			if (base.Current >= this.MaxCount)
			{
				base.Current = this.MaxCount;
				this.CheckObjectiveComplete(true);
			}
		}

		// Token: 0x0600C8FD RID: 51453 RVA: 0x0049905C File Offset: 0x0049725C
		public override BaseChallengeObjective Clone()
		{
			return new ChallengeObjectiveSurvive();
		}
	}
}
