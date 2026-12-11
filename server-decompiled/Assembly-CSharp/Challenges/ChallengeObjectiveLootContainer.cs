using System;
using UnityEngine.Scripting;

namespace Challenges
{
	// Token: 0x02001978 RID: 6520
	[Preserve]
	public class ChallengeObjectiveLootContainer : BaseChallengeObjective
	{
		// Token: 0x1700197A RID: 6522
		// (get) Token: 0x0600C8C9 RID: 51401 RVA: 0x004988CA File Offset: 0x00496ACA
		public override ChallengeObjectiveType ObjectiveType
		{
			get
			{
				return ChallengeObjectiveType.LootContainer;
			}
		}

		// Token: 0x1700197B RID: 6523
		// (get) Token: 0x0600C8CA RID: 51402 RVA: 0x004988CE File Offset: 0x00496ACE
		public override string DescriptionText
		{
			get
			{
				return Localization.Get("ObjectiveLootContainer_keyword", false, null);
			}
		}

		// Token: 0x0600C8CB RID: 51403 RVA: 0x000027FC File Offset: 0x000009FC
		public override void Init()
		{
		}

		// Token: 0x0600C8CC RID: 51404 RVA: 0x004988DC File Offset: 0x00496ADC
		public override void HandleAddHooks()
		{
			QuestEventManager.Current.ContainerOpened -= this.Current_ContainerOpened;
			QuestEventManager.Current.ContainerOpened += this.Current_ContainerOpened;
		}

		// Token: 0x0600C8CD RID: 51405 RVA: 0x0049890C File Offset: 0x00496B0C
		[PublicizedFrom(EAccessModifier.Private)]
		public void Current_ContainerOpened(Vector3i containerLocation, TEFeatureStorage tileEntity, bool firstTimeTouched)
		{
			if (containerLocation == this.lastLocation)
			{
				return;
			}
			this.lastLocation = containerLocation;
			if (!firstTimeTouched)
			{
				return;
			}
			if (this.CheckBaseRequirements())
			{
				return;
			}
			int num = base.Current;
			base.Current = num + 1;
			this.CheckObjectiveComplete(true);
		}

		// Token: 0x0600C8CE RID: 51406 RVA: 0x00498954 File Offset: 0x00496B54
		public override void HandleRemoveHooks()
		{
			QuestEventManager.Current.ContainerOpened -= this.Current_ContainerOpened;
		}

		// Token: 0x0600C8CF RID: 51407 RVA: 0x0049896C File Offset: 0x00496B6C
		public override BaseChallengeObjective Clone()
		{
			return new ChallengeObjectiveLootContainer();
		}

		// Token: 0x0400977E RID: 38782
		[PublicizedFrom(EAccessModifier.Private)]
		public Vector3i lastLocation = Vector3i.zero;
	}
}
