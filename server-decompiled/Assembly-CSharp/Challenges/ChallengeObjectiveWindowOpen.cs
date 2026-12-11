using System;
using UnityEngine.Scripting;

namespace Challenges
{
	// Token: 0x02001984 RID: 6532
	[Preserve]
	public class ChallengeObjectiveWindowOpen : BaseChallengeObjective
	{
		// Token: 0x17001996 RID: 6550
		// (get) Token: 0x0600C935 RID: 51509 RVA: 0x000EDDC4 File Offset: 0x000EBFC4
		public override ChallengeObjectiveType ObjectiveType
		{
			get
			{
				return ChallengeObjectiveType.WindowOpen;
			}
		}

		// Token: 0x17001997 RID: 6551
		// (get) Token: 0x0600C936 RID: 51510 RVA: 0x00499CF7 File Offset: 0x00497EF7
		public override string DescriptionText
		{
			get
			{
				return string.Format(Localization.Get("ObjectiveOpenWindow_keyword", false, null), string.Format("[DECEA3]{0}[-]", Localization.Get("xui" + this.WindowName, false, null)));
			}
		}

		// Token: 0x0600C937 RID: 51511 RVA: 0x000027FC File Offset: 0x000009FC
		public override void Init()
		{
		}

		// Token: 0x0600C938 RID: 51512 RVA: 0x00499D2B File Offset: 0x00497F2B
		public override void HandleAddHooks()
		{
			QuestEventManager.Current.WindowChanged -= this.Current_WindowChanged;
			QuestEventManager.Current.WindowChanged += this.Current_WindowChanged;
		}

		// Token: 0x0600C939 RID: 51513 RVA: 0x00499D59 File Offset: 0x00497F59
		[PublicizedFrom(EAccessModifier.Private)]
		public void Current_WindowChanged(string _windowName)
		{
			if (_windowName == "windowpaging")
			{
				return;
			}
			if (this.CheckBaseRequirements())
			{
				return;
			}
			this.currentOpenWindow = _windowName;
			this.HandleUpdatingCurrent();
			this.CheckObjectiveComplete(true);
			this.Parent.CheckPrerequisites();
		}

		// Token: 0x0600C93A RID: 51514 RVA: 0x00499D92 File Offset: 0x00497F92
		public override void HandleRemoveHooks()
		{
			QuestEventManager.Current.WindowChanged -= this.Current_WindowChanged;
		}

		// Token: 0x0600C93B RID: 51515 RVA: 0x00499DAA File Offset: 0x00497FAA
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void HandleUpdatingCurrent()
		{
			base.HandleUpdatingCurrent();
			if (this.Owner != null)
			{
				base.Current = ((this.currentOpenWindow == this.WindowName) ? 1 : 0);
			}
		}

		// Token: 0x0600C93C RID: 51516 RVA: 0x00499DD7 File Offset: 0x00497FD7
		public override BaseChallengeObjective Clone()
		{
			return new ChallengeObjectiveWindowOpen
			{
				WindowName = this.WindowName
			};
		}

		// Token: 0x0600C93D RID: 51517 RVA: 0x00495543 File Offset: 0x00493743
		public override void CompleteObjective(bool handleComplete = true)
		{
			base.Current = this.MaxCount;
			base.Complete = true;
			if (handleComplete)
			{
				this.Owner.HandleComplete(true, false);
			}
		}

		// Token: 0x040097A5 RID: 38821
		public string WindowName = "";

		// Token: 0x040097A6 RID: 38822
		[PublicizedFrom(EAccessModifier.Private)]
		public string currentOpenWindow = "";

		// Token: 0x040097A7 RID: 38823
		public RequirementObjectiveGroupWindowOpen Parent;
	}
}
