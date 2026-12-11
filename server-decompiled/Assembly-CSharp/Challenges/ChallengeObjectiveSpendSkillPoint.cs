using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

namespace Challenges
{
	// Token: 0x0200197C RID: 6524
	[Preserve]
	public class ChallengeObjectiveSpendSkillPoint : BaseChallengeObjective
	{
		// Token: 0x17001982 RID: 6530
		// (get) Token: 0x0600C8EC RID: 51436 RVA: 0x00498E27 File Offset: 0x00497027
		public override ChallengeObjectiveType ObjectiveType
		{
			get
			{
				return ChallengeObjectiveType.SpendSkillPoint;
			}
		}

		// Token: 0x17001983 RID: 6531
		// (get) Token: 0x0600C8ED RID: 51437 RVA: 0x00498E2B File Offset: 0x0049702B
		public override string DescriptionText
		{
			get
			{
				return string.Format(Localization.Get("ObjectiveSpendSkillPoints_keyword", false, null), Localization.Get("goAnyValue", false, null)) + ":";
			}
		}

		// Token: 0x0600C8EE RID: 51438 RVA: 0x00498E54 File Offset: 0x00497054
		public override void HandleOnCreated()
		{
			base.HandleOnCreated();
			this.CreateRequirements();
		}

		// Token: 0x0600C8EF RID: 51439 RVA: 0x00498E62 File Offset: 0x00497062
		[PublicizedFrom(EAccessModifier.Private)]
		public void CreateRequirements()
		{
			if (!this.ShowRequirements)
			{
				return;
			}
			this.Owner.SetRequirementGroup(new RequirementObjectiveGroupWindowOpen("Skills"));
		}

		// Token: 0x0600C8F0 RID: 51440 RVA: 0x00498E82 File Offset: 0x00497082
		public override void HandleAddHooks()
		{
			QuestEventManager.Current.SkillPointSpent += this.Current_SkillPointSpent;
		}

		// Token: 0x0600C8F1 RID: 51441 RVA: 0x00498E9A File Offset: 0x0049709A
		public override void HandleRemoveHooks()
		{
			QuestEventManager.Current.SkillPointSpent -= this.Current_SkillPointSpent;
		}

		// Token: 0x0600C8F2 RID: 51442 RVA: 0x00498EB4 File Offset: 0x004970B4
		[PublicizedFrom(EAccessModifier.Private)]
		public void Current_SkillPointSpent(string skillName)
		{
			if (this.progressionName == "" || this.progressionName.EqualsCaseInsensitive(skillName))
			{
				int num = base.Current;
				base.Current = num + 1;
			}
			if (base.Current >= this.MaxCount)
			{
				base.Current = this.MaxCount;
				this.CheckObjectiveComplete(true);
			}
		}

		// Token: 0x0600C8F3 RID: 51443 RVA: 0x00498F13 File Offset: 0x00497113
		public override void ParseElement(XElement e)
		{
			base.ParseElement(e);
			if (e.HasAttribute("skill_name"))
			{
				this.progressionName = e.GetAttribute("skill_name");
			}
		}

		// Token: 0x0600C8F4 RID: 51444 RVA: 0x00498F44 File Offset: 0x00497144
		public override BaseChallengeObjective Clone()
		{
			return new ChallengeObjectiveSpendSkillPoint
			{
				progressionName = this.progressionName
			};
		}

		// Token: 0x04009787 RID: 38791
		[PublicizedFrom(EAccessModifier.Private)]
		public string progressionName = "";
	}
}
