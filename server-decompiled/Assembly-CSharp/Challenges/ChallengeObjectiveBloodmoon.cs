using System;
using UnityEngine.Scripting;

namespace Challenges
{
	// Token: 0x0200196A RID: 6506
	[Preserve]
	public class ChallengeObjectiveBloodmoon : BaseChallengeObjective
	{
		// Token: 0x1700195B RID: 6491
		// (get) Token: 0x0600C822 RID: 51234 RVA: 0x0004700E File Offset: 0x0004520E
		public override ChallengeObjectiveType ObjectiveType
		{
			get
			{
				return ChallengeObjectiveType.Bloodmoon;
			}
		}

		// Token: 0x1700195C RID: 6492
		// (get) Token: 0x0600C823 RID: 51235 RVA: 0x00495A0F File Offset: 0x00493C0F
		public override string DescriptionText
		{
			get
			{
				return Localization.Get("challengeObjectiveBloodMoonCompleted", false, null) + ":";
			}
		}

		// Token: 0x1700195D RID: 6493
		// (get) Token: 0x0600C824 RID: 51236 RVA: 0x00495A27 File Offset: 0x00493C27
		public override string StatusText
		{
			get
			{
				if (!EntityFactory.EnemySpawnMode)
				{
					return "--";
				}
				return base.StatusText;
			}
		}

		// Token: 0x0600C825 RID: 51237 RVA: 0x000027FC File Offset: 0x000009FC
		public override void Init()
		{
		}

		// Token: 0x0600C826 RID: 51238 RVA: 0x00495A3C File Offset: 0x00493C3C
		public override void HandleAddHooks()
		{
			if (!EntityFactory.EnemySpawnMode)
			{
				base.Current = this.MaxCount;
				base.Complete = true;
				this.Owner.HandleComplete(false, true);
				if (this.Owner.ChallengeState == Challenge.ChallengeStates.Completed)
				{
					this.Owner.AutoCompleted = true;
					this.Owner.ChallengeState = Challenge.ChallengeStates.Redeemed;
					return;
				}
			}
			else
			{
				QuestEventManager.Current.BloodMoonSurvive += this.Current_BloodMoonSurvive;
			}
		}

		// Token: 0x0600C827 RID: 51239 RVA: 0x00495AAD File Offset: 0x00493CAD
		public override void HandleRemoveHooks()
		{
			QuestEventManager.Current.BloodMoonSurvive -= this.Current_BloodMoonSurvive;
		}

		// Token: 0x0600C828 RID: 51240 RVA: 0x00495AC8 File Offset: 0x00493CC8
		[PublicizedFrom(EAccessModifier.Private)]
		public void Current_BloodMoonSurvive()
		{
			if (this.CheckBaseRequirements())
			{
				return;
			}
			int num = base.Current;
			base.Current = num + 1;
			this.CheckObjectiveComplete(true);
		}

		// Token: 0x0600C829 RID: 51241 RVA: 0x00495AF6 File Offset: 0x00493CF6
		public override BaseChallengeObjective Clone()
		{
			return new ChallengeObjectiveBloodmoon();
		}
	}
}
