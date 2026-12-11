using System;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x020006F6 RID: 1782
[Preserve]
public class MinEventActionResetProgression : MinEventActionTargetedBase
{
	// Token: 0x060036F9 RID: 14073 RVA: 0x0016A4C4 File Offset: 0x001686C4
	public override void Execute(MinEventParams _params)
	{
		EntityPlayerLocal entityPlayerLocal = this.targets[0] as EntityPlayerLocal;
		if (entityPlayerLocal != null)
		{
			ItemValue itemValue = _params.ItemValue;
			string text;
			if (itemValue == null)
			{
				text = null;
			}
			else
			{
				ItemClass itemClass = itemValue.ItemClass;
				text = ((itemClass != null) ? itemClass.Name : null);
			}
			string text2;
			if ((text2 = text) == null)
			{
				BuffValue buff = _params.Buff;
				text2 = ((buff != null) ? buff.BuffName : null);
			}
			string text3 = text2;
			entityPlayerLocal.Progression.ResetProgression(this.resetLevels || this.resetSkills, this.removeBooks, this.removeCrafting, text3);
			if (this.resetLevels)
			{
				entityPlayerLocal.Progression.Level = 1;
				entityPlayerLocal.Progression.ExpToNextLevel = entityPlayerLocal.Progression.GetExpForNextLevel();
				entityPlayerLocal.Progression.SkillPoints = entityPlayerLocal.QuestJournal.GetRewardedSkillPoints();
				entityPlayerLocal.Progression.ExpDeficit = 0;
			}
			if (this.removeCrafting)
			{
				List<Recipe> recipes = CraftingManager.GetRecipes();
				for (int i = 0; i < recipes.Count; i++)
				{
					if (recipes[i].IsLearnable)
					{
						entityPlayerLocal.Buffs.RemoveCustomVar(recipes[i].GetName());
					}
				}
			}
			entityPlayerLocal.Progression.bProgressionStatsChanged = true;
			entityPlayerLocal.bPlayerStatsChanged = true;
		}
	}

	// Token: 0x060036FA RID: 14074 RVA: 0x0016A5F0 File Offset: 0x001687F0
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag)
		{
			string localName = _attribute.Name.LocalName;
			if (!(localName == "reset_books"))
			{
				if (!(localName == "reset_levels"))
				{
					if (!(localName == "reset_skills"))
					{
						if (localName == "reset_crafting")
						{
							this.removeCrafting = StringParsers.ParseBool(_attribute.Value, 0, -1, true);
						}
					}
					else
					{
						this.resetSkills = StringParsers.ParseBool(_attribute.Value, 0, -1, true);
					}
				}
				else
				{
					this.resetLevels = StringParsers.ParseBool(_attribute.Value, 0, -1, true);
				}
			}
			else
			{
				this.removeBooks = StringParsers.ParseBool(_attribute.Value, 0, -1, true);
			}
		}
		return flag;
	}

	// Token: 0x04002C2B RID: 11307
	[PublicizedFrom(EAccessModifier.Private)]
	public bool resetLevels;

	// Token: 0x04002C2C RID: 11308
	[PublicizedFrom(EAccessModifier.Private)]
	public bool resetSkills;

	// Token: 0x04002C2D RID: 11309
	[PublicizedFrom(EAccessModifier.Private)]
	public bool removeBooks;

	// Token: 0x04002C2E RID: 11310
	[PublicizedFrom(EAccessModifier.Private)]
	public bool removeCrafting;
}
