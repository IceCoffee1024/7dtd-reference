using System;
using System.Globalization;
using System.Xml.Linq;
using BhvrAnalyticsServices.Interfaces;
using Services;
using Services.Analytics;
using Services.Analytics.Events;
using UnityEngine.Scripting;

// Token: 0x020006F4 RID: 1780
[Preserve]
public class MinEventActionSetProgressionLevel : MinEventActionTargetedBase
{
	// Token: 0x1700058C RID: 1420
	// (get) Token: 0x060036E9 RID: 14057 RVA: 0x00169E69 File Offset: 0x00168069
	// (set) Token: 0x060036EA RID: 14058 RVA: 0x00169E71 File Offset: 0x00168071
	public string progressionName
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700058D RID: 1421
	// (get) Token: 0x060036EB RID: 14059 RVA: 0x00169E7A File Offset: 0x0016807A
	// (set) Token: 0x060036EC RID: 14060 RVA: 0x00169E82 File Offset: 0x00168082
	public int level
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x060036ED RID: 14061 RVA: 0x00169E8C File Offset: 0x0016808C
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
					if (this.level != -1)
					{
						progressionValue.Level = this.level;
						this.targets[i].Progression.bProgressionStatsChanged = !this.targets[i].isEntityRemote;
						this.targets[i].bPlayerStatsChanged |= !this.targets[i].isEntityRemote;
					}
					else
					{
						progressionValue.Level = progressionValue.ProgressionClass.MaxLevel;
						this.targets[i].Progression.bProgressionStatsChanged = !this.targets[i].isEntityRemote;
						this.targets[i].bPlayerStatsChanged |= !this.targets[i].isEntityRemote;
					}
					if (!Helper.IsEditingOrPlaytesting())
					{
						EntityPlayerLocal entityPlayerLocal = this.targets[i] as EntityPlayerLocal;
						int num = progressionValue.ProgressionClass.Parent.Children.IndexOf(progressionValue.ProgressionClass);
						string text = string.Format("Volume {0}", num + 1);
						PlayerPerkProgressionEventData playerPerkProgressionEventData = new PlayerPerkProgressionEventData
						{
							ServerId = Helper.GetServerId(),
							SaveId = Helper.GetSaveId(),
							ProgressionEventTS = DateTime.UtcNow.ToString("O"),
							ElapsedTime = (int)(entityPlayerLocal.totalTimePlayed * 60f),
							InGameDays = GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime),
							PlayerLevel = entityPlayerLocal.Progression.Level,
							PerkSection = progressionValue.ProgressionClass.Parent.ParentName,
							PerkSubSection = text,
							PerkParent = progressionValue.ProgressionClass.ParentName,
							PerkName = progressionValue.ProgressionClass.Name,
							ChangeType = "Learn",
							ChangeSource = "Book"
						};
						ServiceProvider.Instance.Get<IAnalyticsService>().LogEvent(playerPerkProgressionEventData);
					}
				}
			}
		}
	}

	// Token: 0x060036EE RID: 14062 RVA: 0x0016A0F2 File Offset: 0x001682F2
	public override bool CanExecute(MinEventTypes _eventType, MinEventParams _params)
	{
		return base.CanExecute(_eventType, _params) && this.progressionName != null && this.level >= -1;
	}

	// Token: 0x060036EF RID: 14063 RVA: 0x0016A114 File Offset: 0x00168314
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag)
		{
			string localName = _attribute.Name.LocalName;
			if (!(localName == "progression_name"))
			{
				if (localName == "level")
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
}
