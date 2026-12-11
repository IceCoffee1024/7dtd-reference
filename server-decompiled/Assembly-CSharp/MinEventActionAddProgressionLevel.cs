using System;
using System.Globalization;
using System.Xml.Linq;
using BhvrAnalyticsServices.Interfaces;
using SandboxOptions;
using Services;
using Services.Analytics;
using Services.Analytics.Events;
using UnityEngine.Scripting;

// Token: 0x020006F5 RID: 1781
[Preserve]
public class MinEventActionAddProgressionLevel : MinEventActionTargetedBase
{
	// Token: 0x1700058E RID: 1422
	// (get) Token: 0x060036F1 RID: 14065 RVA: 0x0016A177 File Offset: 0x00168377
	// (set) Token: 0x060036F2 RID: 14066 RVA: 0x0016A17F File Offset: 0x0016837F
	public string progressionName
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700058F RID: 1423
	// (get) Token: 0x060036F3 RID: 14067 RVA: 0x0016A188 File Offset: 0x00168388
	// (set) Token: 0x060036F4 RID: 14068 RVA: 0x0016A190 File Offset: 0x00168390
	public int level
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x060036F5 RID: 14069 RVA: 0x0016A19C File Offset: 0x0016839C
	public override void Execute(MinEventParams _params)
	{
		if (this.targets == null)
		{
			return;
		}
		for (int i = 0; i < this.targets.Count; i++)
		{
			if (this.targets[i].Progression != null)
			{
				ProgressionValue progressionValue = this.targets[i].Progression.GetProgressionValue(this.progressionName);
				if (progressionValue != null)
				{
					int level = progressionValue.Level;
					int num = this.level;
					if (progressionValue.ProgressionClass.Type == ProgressionType.Crafting && this.level == 1)
					{
						num = SandboxOptionManager.GetInt(global::SandboxOptions.SandboxOptions.PointsPerMagazine);
					}
					progressionValue.Level += num;
					if (progressionValue.Level > progressionValue.ProgressionClass.MaxLevel)
					{
						progressionValue.Level = progressionValue.ProgressionClass.MaxLevel;
					}
					if (progressionValue.Level < 0)
					{
						progressionValue.Level = 0;
					}
					if (level != progressionValue.Level && progressionValue.ProgressionClass.IsCrafting && this.targets[i] is EntityPlayerLocal)
					{
						EntityPlayerLocal entityPlayerLocal = this.targets[i] as EntityPlayerLocal;
						if (XUiM_Recipes.CraftingProgression)
						{
							entityPlayerLocal.PlayerUI.xui.CollectedItemList.AddCraftingSkillNotification(progressionValue, false);
							if (this.showMessage)
							{
								progressionValue.ProgressionClass.HandleCheckCrafting(entityPlayerLocal, level, progressionValue.Level);
							}
						}
						if (!Helper.IsEditingOrPlaytesting())
						{
							PlayerCraftingSkillEventData playerCraftingSkillEventData = new PlayerCraftingSkillEventData
							{
								ServerId = Helper.GetServerId(),
								SaveId = Helper.GetSaveId(),
								TransactionTimestamp = DateTime.UtcNow.ToString("O"),
								ElapsedTime = (int)(entityPlayerLocal.totalTimePlayed * 60f),
								PlayerLevel = entityPlayerLocal.Progression.Level,
								InGameDays = GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime),
								CraftingSkill = progressionValue.Name,
								SourceType = "Magazine",
								SkillLevelBefore = level,
								SkillLevelAfter = progressionValue.Level
							};
							ServiceProvider.Instance.Get<IAnalyticsService>().LogEvent(playerCraftingSkillEventData);
						}
					}
					this.targets[i].Progression.bProgressionStatsChanged = !this.targets[i].isEntityRemote;
					this.targets[i].bPlayerStatsChanged |= !this.targets[i].isEntityRemote;
				}
			}
		}
	}

	// Token: 0x060036F6 RID: 14070 RVA: 0x0016A407 File Offset: 0x00168607
	public override bool CanExecute(MinEventTypes _eventType, MinEventParams _params)
	{
		return base.CanExecute(_eventType, _params) && this.progressionName != null && this.level >= -1;
	}

	// Token: 0x060036F7 RID: 14071 RVA: 0x0016A42C File Offset: 0x0016862C
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag)
		{
			string localName = _attribute.Name.LocalName;
			if (!(localName == "progression_name"))
			{
				if (!(localName == "level"))
				{
					if (localName == "show_message")
					{
						this.showMessage = StringParsers.ParseBool(_attribute.Value, 0, -1, true);
					}
				}
				else
				{
					this.level = StringParsers.ParseSInt32(_attribute.Value, 0, -1, NumberStyles.Integer);
				}
			}
			else
			{
				this.progressionName = _attribute.Value;
			}
		}
		return flag;
	}

	// Token: 0x04002C2A RID: 11306
	[PublicizedFrom(EAccessModifier.Private)]
	public bool showMessage = true;
}
