using System;
using System.Collections.Generic;
using Platform;
using Quests.Requirements;
using SandboxOptions;

// Token: 0x020009D5 RID: 2517
public class QuestClass
{
	// Token: 0x1700080D RID: 2061
	// (get) Token: 0x06004A08 RID: 18952 RVA: 0x001D20D3 File Offset: 0x001D02D3
	// (set) Token: 0x06004A09 RID: 18953 RVA: 0x001D20DB File Offset: 0x001D02DB
	public string ID
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700080E RID: 2062
	// (get) Token: 0x06004A0A RID: 18954 RVA: 0x001D20E4 File Offset: 0x001D02E4
	// (set) Token: 0x06004A0B RID: 18955 RVA: 0x001D20EC File Offset: 0x001D02EC
	public string Name { get; set; }

	// Token: 0x1700080F RID: 2063
	// (get) Token: 0x06004A0C RID: 18956 RVA: 0x001D20F5 File Offset: 0x001D02F5
	// (set) Token: 0x06004A0D RID: 18957 RVA: 0x001D20FD File Offset: 0x001D02FD
	public string GroupName { get; set; }

	// Token: 0x17000810 RID: 2064
	// (get) Token: 0x06004A0E RID: 18958 RVA: 0x001D2106 File Offset: 0x001D0306
	// (set) Token: 0x06004A0F RID: 18959 RVA: 0x001D210E File Offset: 0x001D030E
	public string SubTitle { get; set; }

	// Token: 0x17000811 RID: 2065
	// (get) Token: 0x06004A10 RID: 18960 RVA: 0x001D2117 File Offset: 0x001D0317
	// (set) Token: 0x06004A11 RID: 18961 RVA: 0x001D211F File Offset: 0x001D031F
	public string Description { get; set; }

	// Token: 0x17000812 RID: 2066
	// (get) Token: 0x06004A12 RID: 18962 RVA: 0x001D2128 File Offset: 0x001D0328
	// (set) Token: 0x06004A13 RID: 18963 RVA: 0x001D2130 File Offset: 0x001D0330
	public string Offer { get; set; }

	// Token: 0x17000813 RID: 2067
	// (get) Token: 0x06004A14 RID: 18964 RVA: 0x001D2139 File Offset: 0x001D0339
	// (set) Token: 0x06004A15 RID: 18965 RVA: 0x001D2141 File Offset: 0x001D0341
	public string Difficulty { get; set; }

	// Token: 0x17000814 RID: 2068
	// (get) Token: 0x06004A16 RID: 18966 RVA: 0x001D214A File Offset: 0x001D034A
	// (set) Token: 0x06004A17 RID: 18967 RVA: 0x001D2152 File Offset: 0x001D0352
	public string Icon { get; set; }

	// Token: 0x17000815 RID: 2069
	// (get) Token: 0x06004A18 RID: 18968 RVA: 0x001D215B File Offset: 0x001D035B
	// (set) Token: 0x06004A19 RID: 18969 RVA: 0x001D2163 File Offset: 0x001D0363
	public bool Repeatable { get; set; }

	// Token: 0x17000816 RID: 2070
	// (get) Token: 0x06004A1A RID: 18970 RVA: 0x001D216C File Offset: 0x001D036C
	// (set) Token: 0x06004A1B RID: 18971 RVA: 0x001D2174 File Offset: 0x001D0374
	public bool Shareable { get; set; }

	// Token: 0x17000817 RID: 2071
	// (get) Token: 0x06004A1C RID: 18972 RVA: 0x001D217D File Offset: 0x001D037D
	// (set) Token: 0x06004A1D RID: 18973 RVA: 0x001D2185 File Offset: 0x001D0385
	public string Category { get; set; }

	// Token: 0x17000818 RID: 2072
	// (get) Token: 0x06004A1E RID: 18974 RVA: 0x001D218E File Offset: 0x001D038E
	// (set) Token: 0x06004A1F RID: 18975 RVA: 0x001D2196 File Offset: 0x001D0396
	public string StatementText { get; set; }

	// Token: 0x17000819 RID: 2073
	// (get) Token: 0x06004A20 RID: 18976 RVA: 0x001D219F File Offset: 0x001D039F
	// (set) Token: 0x06004A21 RID: 18977 RVA: 0x001D21A7 File Offset: 0x001D03A7
	public string ResponseText { get; set; }

	// Token: 0x1700081A RID: 2074
	// (get) Token: 0x06004A22 RID: 18978 RVA: 0x001D21B0 File Offset: 0x001D03B0
	// (set) Token: 0x06004A23 RID: 18979 RVA: 0x001D21B8 File Offset: 0x001D03B8
	public string CompleteText { get; set; }

	// Token: 0x1700081B RID: 2075
	// (get) Token: 0x06004A24 RID: 18980 RVA: 0x001D21C1 File Offset: 0x001D03C1
	// (set) Token: 0x06004A25 RID: 18981 RVA: 0x001D21C9 File Offset: 0x001D03C9
	public byte CurrentVersion { get; set; }

	// Token: 0x1700081C RID: 2076
	// (get) Token: 0x06004A26 RID: 18982 RVA: 0x001D21D2 File Offset: 0x001D03D2
	// (set) Token: 0x06004A27 RID: 18983 RVA: 0x001D21DA File Offset: 0x001D03DA
	public byte HighestPhase { get; set; }

	// Token: 0x1700081D RID: 2077
	// (get) Token: 0x06004A28 RID: 18984 RVA: 0x001D21E3 File Offset: 0x001D03E3
	// (set) Token: 0x06004A29 RID: 18985 RVA: 0x001D21EB File Offset: 0x001D03EB
	public byte QuestFaction { get; set; }

	// Token: 0x1700081E RID: 2078
	// (get) Token: 0x06004A2A RID: 18986 RVA: 0x001D21F4 File Offset: 0x001D03F4
	// (set) Token: 0x06004A2B RID: 18987 RVA: 0x001D21FC File Offset: 0x001D03FC
	public byte DifficultyTier { get; set; }

	// Token: 0x1700081F RID: 2079
	// (get) Token: 0x06004A2C RID: 18988 RVA: 0x001D2205 File Offset: 0x001D0405
	// (set) Token: 0x06004A2D RID: 18989 RVA: 0x001D220D File Offset: 0x001D040D
	public bool LoginRallyReset { get; set; }

	// Token: 0x17000820 RID: 2080
	// (get) Token: 0x06004A2E RID: 18990 RVA: 0x001D2216 File Offset: 0x001D0416
	// (set) Token: 0x06004A2F RID: 18991 RVA: 0x001D221E File Offset: 0x001D041E
	public bool ReturnToQuestGiver { get; set; }

	// Token: 0x17000821 RID: 2081
	// (get) Token: 0x06004A30 RID: 18992 RVA: 0x001D2227 File Offset: 0x001D0427
	// (set) Token: 0x06004A31 RID: 18993 RVA: 0x001D222F File Offset: 0x001D042F
	public string UniqueKey { get; set; }

	// Token: 0x17000822 RID: 2082
	// (get) Token: 0x06004A32 RID: 18994 RVA: 0x001D2238 File Offset: 0x001D0438
	// (set) Token: 0x06004A33 RID: 18995 RVA: 0x001D2240 File Offset: 0x001D0440
	public string QuestType { get; set; }

	// Token: 0x17000823 RID: 2083
	// (get) Token: 0x06004A34 RID: 18996 RVA: 0x001D2249 File Offset: 0x001D0449
	// (set) Token: 0x06004A35 RID: 18997 RVA: 0x001D2251 File Offset: 0x001D0451
	public bool AddsToTierComplete { get; set; }

	// Token: 0x06004A36 RID: 18998 RVA: 0x001D225C File Offset: 0x001D045C
	public static QuestClass NewClass(string id)
	{
		if (QuestClass.s_Quests.ContainsKey(id))
		{
			return null;
		}
		QuestClass questClass = new QuestClass(id.ToLower());
		QuestClass.s_Quests[id] = questClass;
		return questClass;
	}

	// Token: 0x06004A37 RID: 18999 RVA: 0x001D2294 File Offset: 0x001D0494
	[PublicizedFrom(EAccessModifier.Private)]
	public QuestClass(string id)
	{
		this.ID = id;
		this.Difficulty = "veryeasy";
		this.HighestPhase = 1;
		this.AddsToTierComplete = true;
	}

	// Token: 0x06004A38 RID: 19000 RVA: 0x001D2359 File Offset: 0x001D0559
	[PublicizedFrom(EAccessModifier.Internal)]
	public static QuestClass GetQuest(string questID)
	{
		if (!QuestClass.s_Quests.ContainsKey(questID))
		{
			return null;
		}
		return QuestClass.s_Quests[questID];
	}

	// Token: 0x06004A39 RID: 19001 RVA: 0x001D2378 File Offset: 0x001D0578
	[PublicizedFrom(EAccessModifier.Internal)]
	public DynamicProperties AssignValuesFrom(QuestClass oldQuest)
	{
		DynamicProperties dynamicProperties = new DynamicProperties();
		HashSet<string> hashSet = new HashSet<string>();
		if (oldQuest.Properties != null)
		{
			dynamicProperties.CopyFrom(oldQuest.Properties, hashSet);
		}
		for (int i = 0; i < oldQuest.Requirements.Count; i++)
		{
			BaseRequirement baseRequirement = oldQuest.Requirements[i].Clone();
			baseRequirement.Properties = new DynamicProperties();
			if (oldQuest.Requirements[i].Properties != null)
			{
				baseRequirement.Properties.CopyFrom(oldQuest.Requirements[i].Properties, null);
			}
			baseRequirement.Owner = this;
			this.Requirements.Add(baseRequirement);
		}
		for (int j = 0; j < oldQuest.Actions.Count; j++)
		{
			BaseQuestAction baseQuestAction = oldQuest.Actions[j].Clone();
			baseQuestAction.Properties = new DynamicProperties();
			if (oldQuest.Actions[j].Properties != null)
			{
				baseQuestAction.Properties.CopyFrom(oldQuest.Actions[j].Properties, null);
			}
			baseQuestAction.Owner = this;
			this.Actions.Add(baseQuestAction);
		}
		for (int k = 0; k < oldQuest.Objectives.Count; k++)
		{
			BaseObjective baseObjective = oldQuest.Objectives[k].Clone();
			baseObjective.Properties = new DynamicProperties();
			if (oldQuest.Objectives[k].Properties != null)
			{
				baseObjective.Properties.CopyFrom(oldQuest.Objectives[k].Properties, null);
			}
			if (oldQuest.Objectives[k].Phase > this.HighestPhase)
			{
				this.HighestPhase = oldQuest.Objectives[k].Phase;
			}
			baseObjective.OwnerQuestClass = this;
			this.Objectives.Add(baseObjective);
		}
		for (int l = 0; l < oldQuest.Events.Count; l++)
		{
			QuestEvent questEvent = oldQuest.Events[l].Clone();
			questEvent.Properties = new DynamicProperties();
			if (oldQuest.Events[l].Properties != null)
			{
				questEvent.Properties.CopyFrom(oldQuest.Events[l].Properties, null);
			}
			questEvent.Owner = this;
			this.Events.Add(questEvent);
		}
		return dynamicProperties;
	}

	// Token: 0x06004A3A RID: 19002 RVA: 0x001D25DC File Offset: 0x001D07DC
	public static Quest CreateQuest(string ID)
	{
		QuestClass quest = QuestClass.GetQuest(ID);
		if (quest != null)
		{
			return quest.CreateQuest();
		}
		return null;
	}

	// Token: 0x06004A3B RID: 19003 RVA: 0x001D25FC File Offset: 0x001D07FC
	public Quest CreateQuest()
	{
		Quest quest = new Quest(this.ID);
		quest.CurrentQuestVersion = this.CurrentVersion;
		quest.Tracked = false;
		quest.FinishTime = 0UL;
		quest.QuestFaction = this.QuestFaction;
		if (!this.ExtraTags.IsEmpty)
		{
			quest.QuestTags |= this.ExtraTags;
		}
		for (int i = 0; i < this.Actions.Count; i++)
		{
			BaseQuestAction baseQuestAction = this.Actions[i].Clone();
			baseQuestAction.OwnerQuest = quest;
			quest.Actions.Add(baseQuestAction);
		}
		for (int j = 0; j < this.Requirements.Count; j++)
		{
			BaseRequirement baseRequirement = this.Requirements[j].Clone();
			baseRequirement.OwnerQuest = quest;
			quest.Requirements.Add(baseRequirement);
		}
		for (int k = 0; k < this.Objectives.Count; k++)
		{
			BaseObjective baseObjective = this.Objectives[k].Clone();
			baseObjective.OwnerQuest = quest;
			quest.Objectives.Add(baseObjective);
		}
		int num = 0;
		for (int l = 0; l < this.Rewards.Count; l++)
		{
			BaseReward baseReward = this.Rewards[l].Clone();
			baseReward.OwnerQuest = quest;
			quest.Rewards.Add(baseReward);
			if (!baseReward.isChainReward && baseReward.isChosenReward && !baseReward.isFixedLocation)
			{
				num++;
			}
		}
		return quest;
	}

	// Token: 0x06004A3C RID: 19004 RVA: 0x001D2788 File Offset: 0x001D0988
	public void ResetObjectives()
	{
		for (int i = 0; i < this.Objectives.Count; i++)
		{
			this.Objectives[i].ResetObjective();
		}
	}

	// Token: 0x06004A3D RID: 19005 RVA: 0x001D27BC File Offset: 0x001D09BC
	[PublicizedFrom(EAccessModifier.Internal)]
	public BaseQuestAction AddAction(BaseQuestAction action)
	{
		if (action != null)
		{
			this.Actions.Add(action);
		}
		return action;
	}

	// Token: 0x06004A3E RID: 19006 RVA: 0x001D27CE File Offset: 0x001D09CE
	public QuestEvent AddEvent(QuestEvent questEvent)
	{
		if (questEvent != null)
		{
			this.Events.Add(questEvent);
		}
		return questEvent;
	}

	// Token: 0x06004A3F RID: 19007 RVA: 0x001D27E0 File Offset: 0x001D09E0
	[PublicizedFrom(EAccessModifier.Internal)]
	public BaseRequirement AddRequirement(BaseRequirement requirement)
	{
		if (requirement != null)
		{
			this.Requirements.Add(requirement);
		}
		return requirement;
	}

	// Token: 0x06004A40 RID: 19008 RVA: 0x001D27F2 File Offset: 0x001D09F2
	[PublicizedFrom(EAccessModifier.Internal)]
	public BaseObjective AddObjective(BaseObjective objective)
	{
		if (objective != null)
		{
			objective.OwnerQuestClass = this;
			this.Objectives.Add(objective);
		}
		return objective;
	}

	// Token: 0x06004A41 RID: 19009 RVA: 0x001D280B File Offset: 0x001D0A0B
	[PublicizedFrom(EAccessModifier.Internal)]
	public BaseReward AddReward(BaseReward reward)
	{
		if (reward != null)
		{
			this.Rewards.Add(reward);
		}
		return reward;
	}

	// Token: 0x06004A42 RID: 19010 RVA: 0x001D281D File Offset: 0x001D0A1D
	[PublicizedFrom(EAccessModifier.Internal)]
	public BaseQuestCriteria AddCriteria(BaseQuestCriteria criteria)
	{
		if (criteria != null)
		{
			this.Criteria.Add(criteria);
		}
		return criteria;
	}

	// Token: 0x06004A43 RID: 19011 RVA: 0x001D2830 File Offset: 0x001D0A30
	public bool CheckCriteriaQuestGiver(EntityNPC entityNPC)
	{
		for (int i = 0; i < this.Criteria.Count; i++)
		{
			if (this.Criteria[i].CriteriaType == BaseQuestCriteria.CriteriaTypes.QuestGiver && !this.Criteria[i].CheckForQuestGiver(entityNPC))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06004A44 RID: 19012 RVA: 0x001D2880 File Offset: 0x001D0A80
	public bool CheckCriteriaOffer(EntityPlayer player)
	{
		for (int i = 0; i < this.Criteria.Count; i++)
		{
			if (this.Criteria[i].CriteriaType == BaseQuestCriteria.CriteriaTypes.QuestGiver && !this.Criteria[i].CheckForPlayer(player))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06004A45 RID: 19013 RVA: 0x001D28D0 File Offset: 0x001D0AD0
	public bool CanActivate()
	{
		if (EntityFactory.EnemySpawnMode)
		{
			return true;
		}
		for (int i = 0; i < this.Objectives.Count; i++)
		{
			if (this.Objectives[i].RequiresZombies)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06004A46 RID: 19014 RVA: 0x001D2914 File Offset: 0x001D0B14
	public string GetCurrentHint(int phase)
	{
		if (this.QuestHintRequirement != global::SandboxOptions.SandboxOptions.Max && !SandboxOptionManager.GetBool(this.QuestHintRequirement))
		{
			return "";
		}
		phase--;
		if (this.QuestHints == null || phase >= this.QuestHints.Count)
		{
			return "";
		}
		string text = this.QuestHints[phase];
		if (PlatformManager.NativePlatform.Input.CurrentInputStyle != PlayerInputManager.InputStyle.Keyboard)
		{
			string text2 = text + "_alt";
			if (Localization.Exists(text2, false))
			{
				return Localization.Get(text2, false, null);
			}
		}
		return Localization.Get(text, false, null);
	}

	// Token: 0x06004A47 RID: 19015 RVA: 0x001D29A8 File Offset: 0x001D0BA8
	[PublicizedFrom(EAccessModifier.Internal)]
	public void Init()
	{
		if (this.Properties.Values.ContainsKey(QuestClass.PropCategory))
		{
			this.Category = this.Properties.Values[QuestClass.PropCategory];
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropCategoryKey))
		{
			this.Category = Localization.Get(this.Properties.Values[QuestClass.PropCategoryKey], false, null);
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropGroupName))
		{
			this.GroupName = this.Properties.Values[QuestClass.PropGroupName];
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropGroupNameKey))
		{
			this.GroupName = Localization.Get(this.Properties.Values[QuestClass.PropGroupNameKey], false, null);
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropName))
		{
			this.Name = this.Properties.Values[QuestClass.PropName];
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropNameKey))
		{
			this.Name = Localization.Get(this.Properties.Values[QuestClass.PropNameKey], false, null);
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropSubtitle))
		{
			this.SubTitle = this.Properties.Values[QuestClass.PropSubtitle];
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropSubtitleKey))
		{
			this.SubTitle = Localization.Get(this.Properties.Values[QuestClass.PropSubtitleKey], false, null);
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropDescription))
		{
			this.Description = this.Properties.Values[QuestClass.PropDescription];
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropDescriptionKey))
		{
			this.Description = Localization.Get(this.Properties.Values[QuestClass.PropDescriptionKey], false, null);
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropOffer))
		{
			this.Offer = this.Properties.Values[QuestClass.PropOffer];
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropOfferKey))
		{
			this.Offer = Localization.Get(this.Properties.Values[QuestClass.PropOfferKey], false, null);
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropIcon))
		{
			this.Icon = this.Properties.Values[QuestClass.PropIcon];
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropRepeatable))
		{
			bool flag;
			StringParsers.TryParseBool(this.Properties.Values[QuestClass.PropRepeatable], out flag);
			this.Repeatable = flag;
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropShareable))
		{
			bool flag2;
			StringParsers.TryParseBool(this.Properties.Values[QuestClass.PropShareable], out flag2);
			this.Shareable = flag2;
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropDifficulty))
		{
			this.Difficulty = Localization.Get(string.Format("difficulty_{0}", this.Properties.Values[QuestClass.PropDifficulty]), false, null);
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropCompletionType))
		{
			this.CompletionType = EnumUtils.Parse<QuestClass.CompletionTypes>(this.Properties.Values[QuestClass.PropCompletionType], false);
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropCurrentVersion))
		{
			this.CurrentVersion = Convert.ToByte(this.Properties.Values[QuestClass.PropCurrentVersion]);
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropStatementText))
		{
			this.StatementText = this.Properties.Values[QuestClass.PropStatementText];
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropResponseText))
		{
			this.ResponseText = this.Properties.Values[QuestClass.PropResponseText];
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropCompleteText))
		{
			this.CompleteText = this.Properties.Values[QuestClass.PropCompleteText];
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropStatementKey))
		{
			this.StatementText = Localization.Get(this.Properties.Values[QuestClass.PropStatementKey], false, null);
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropResponseKey))
		{
			this.ResponseText = Localization.Get(this.Properties.Values[QuestClass.PropResponseKey], false, null);
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropCompleteKey))
		{
			this.CompleteText = Localization.Get(this.Properties.Values[QuestClass.PropCompleteKey], false, null);
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropQuestFaction))
		{
			this.QuestFaction = Convert.ToByte(this.Properties.Values[QuestClass.PropQuestFaction]);
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropDifficultyTier))
		{
			this.DifficultyTier = Convert.ToByte(this.Properties.Values[QuestClass.PropDifficultyTier]);
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropLoginRallyReset))
		{
			this.LoginRallyReset = Convert.ToBoolean(this.Properties.Values[QuestClass.PropLoginRallyReset]);
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropUniqueKey))
		{
			this.UniqueKey = this.Properties.Values[QuestClass.PropUniqueKey];
		}
		else
		{
			this.UniqueKey = "";
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropReturnToQuestGiver))
		{
			this.ReturnToQuestGiver = StringParsers.ParseBool(this.Properties.Values[QuestClass.PropReturnToQuestGiver], 0, -1, true);
		}
		else
		{
			this.ReturnToQuestGiver = true;
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropQuestType))
		{
			this.QuestType = this.Properties.Values[QuestClass.PropQuestType];
		}
		else
		{
			this.QuestType = "";
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropAddsToTierComplete))
		{
			this.AddsToTierComplete = StringParsers.ParseBool(this.Properties.Values[QuestClass.PropAddsToTierComplete], 0, -1, true);
		}
		this.Properties.ParseInt(QuestClass.PropRewardChoicesCount, ref this.RewardChoicesCount);
		if (this.Properties.Values.ContainsKey(QuestClass.PropExtraTags))
		{
			string text = this.Properties.Values[QuestClass.PropExtraTags];
			if (text != "")
			{
				this.ExtraTags = FastTags<TagGroup.Global>.Parse(text);
			}
		}
		if (this.Properties.Values.ContainsKey(QuestClass.PropFilterTags))
		{
			string text2 = this.Properties.Values[QuestClass.PropFilterTags];
			if (text2 != "")
			{
				this.FilterTags = FastTags<TagGroup.Global>.Parse(text2);
			}
		}
		string text3 = "";
		this.Properties.ParseString(QuestClass.PropQuestHints, ref text3);
		if (text3 != "")
		{
			if (this.QuestHints == null)
			{
				this.QuestHints = new List<string>();
			}
			this.QuestHints.AddRange(text3.Split(',', StringSplitOptions.None));
		}
		string text4 = null;
		this.Properties.ParseString(QuestClass.PropQuestHintRequirement, ref text4);
		if (text4 != null)
		{
			Enum.TryParse<global::SandboxOptions.SandboxOptions>(text4, out this.QuestHintRequirement);
		}
		this.Properties.ParseFloat(QuestClass.PropQuestGameStageMod, ref this.GameStageMod);
		this.Properties.ParseFloat(QuestClass.PropQuestGameStageBonus, ref this.GameStageBonus);
		this.Properties.ParseFloat(QuestClass.PropSpawnMultiplier, ref this.SpawnMultiplier);
		this.Properties.ParseBool(QuestClass.PropResetTraderQuests, ref this.ResetTraderQuests);
		this.Properties.ParseBool(QuestClass.PropSingleQuest, ref this.SingleQuest);
		this.Properties.ParseBool(QuestClass.PropAlwaysAllow, ref this.AlwaysAllow);
		this.Properties.ParseBool(QuestClass.PropAllowRemove, ref this.AllowRemove);
		if (this.Properties.Values.ContainsKey(QuestClass.PropMaxQuestCount))
		{
			this.Properties.ParseInt(QuestClass.PropMaxQuestCount, ref this.MaxQuestCount);
		}
	}

	// Token: 0x06004A48 RID: 19016 RVA: 0x001D3254 File Offset: 0x001D1454
	public void HandleVariablesForProperties(DynamicProperties properties)
	{
		foreach (KeyValuePair<string, string> keyValuePair in properties.Params1)
		{
			if (this.Variables.ContainsKey(keyValuePair.Value))
			{
				properties.Values[keyValuePair.Key] = this.Variables[keyValuePair.Value];
			}
		}
	}

	// Token: 0x06004A49 RID: 19017 RVA: 0x001D32D8 File Offset: 0x001D14D8
	public void HandleTemplateInit()
	{
		for (int i = 0; i < this.Actions.Count; i++)
		{
			this.HandleVariablesForProperties(this.Actions[i].Properties);
			this.Actions[i].ParseProperties(this.Actions[i].Properties);
		}
		for (int j = 0; j < this.Events.Count; j++)
		{
			this.HandleVariablesForProperties(this.Events[j].Properties);
			this.Events[j].ParseProperties(this.Events[j].Properties);
			for (int k = 0; k < this.Events[j].Actions.Count; k++)
			{
				BaseQuestAction baseQuestAction = this.Events[j].Actions[k];
				this.HandleVariablesForProperties(baseQuestAction.Properties);
				baseQuestAction.ParseProperties(baseQuestAction.Properties);
			}
		}
		for (int l = 0; l < this.Objectives.Count; l++)
		{
			BaseObjective baseObjective = this.Objectives[l];
			this.HandleVariablesForProperties(baseObjective.Properties);
			baseObjective.ParseProperties(baseObjective.Properties);
			if (baseObjective.Modifiers != null)
			{
				for (int m = 0; m < baseObjective.Modifiers.Count; m++)
				{
					BaseObjectiveModifier baseObjectiveModifier = baseObjective.Modifiers[m];
					this.HandleVariablesForProperties(baseObjectiveModifier.Properties);
					baseObjectiveModifier.ParseProperties(baseObjectiveModifier.Properties);
				}
			}
		}
	}

	// Token: 0x04003AFA RID: 15098
	public static Dictionary<string, QuestClass> s_Quests = new CaseInsensitiveStringDictionary<QuestClass>();

	// Token: 0x04003AFB RID: 15099
	public static string PropCategory = "category";

	// Token: 0x04003AFC RID: 15100
	public static string PropCategoryKey = "category_key";

	// Token: 0x04003AFD RID: 15101
	public static string PropGroupName = "group_name";

	// Token: 0x04003AFE RID: 15102
	public static string PropGroupNameKey = "group_name_key";

	// Token: 0x04003AFF RID: 15103
	public static string PropName = "name";

	// Token: 0x04003B00 RID: 15104
	public static string PropNameKey = "name_key";

	// Token: 0x04003B01 RID: 15105
	public static string PropSubtitle = "subtitle";

	// Token: 0x04003B02 RID: 15106
	public static string PropSubtitleKey = "subtitle_key";

	// Token: 0x04003B03 RID: 15107
	public static string PropDescription = "description";

	// Token: 0x04003B04 RID: 15108
	public static string PropDescriptionKey = "description_key";

	// Token: 0x04003B05 RID: 15109
	public static string PropOffer = "offer";

	// Token: 0x04003B06 RID: 15110
	public static string PropOfferKey = "offer_key";

	// Token: 0x04003B07 RID: 15111
	public static string PropIcon = "icon";

	// Token: 0x04003B08 RID: 15112
	public static string PropRepeatable = "repeatable";

	// Token: 0x04003B09 RID: 15113
	public static string PropShareable = "shareable";

	// Token: 0x04003B0A RID: 15114
	public static string PropDifficulty = "difficulty";

	// Token: 0x04003B0B RID: 15115
	public static string PropCompletionType = "completiontype";

	// Token: 0x04003B0C RID: 15116
	public static string PropCurrentVersion = "currentversion";

	// Token: 0x04003B0D RID: 15117
	public static string PropStatementText = "statement_text";

	// Token: 0x04003B0E RID: 15118
	public static string PropResponseText = "response_text";

	// Token: 0x04003B0F RID: 15119
	public static string PropCompleteText = "completion_text";

	// Token: 0x04003B10 RID: 15120
	public static string PropStatementKey = "statement_key";

	// Token: 0x04003B11 RID: 15121
	public static string PropResponseKey = "response_key";

	// Token: 0x04003B12 RID: 15122
	public static string PropCompleteKey = "completion_key";

	// Token: 0x04003B13 RID: 15123
	public static string PropVariations = "variations";

	// Token: 0x04003B14 RID: 15124
	public static string PropQuestFaction = "quest_faction";

	// Token: 0x04003B15 RID: 15125
	public static string PropDifficultyTier = "difficulty_tier";

	// Token: 0x04003B16 RID: 15126
	public static string PropLoginRallyReset = "login_rally_reset";

	// Token: 0x04003B17 RID: 15127
	public static string PropUniqueKey = "unique_key";

	// Token: 0x04003B18 RID: 15128
	public static string PropReturnToQuestGiver = "return_to_quest_giver";

	// Token: 0x04003B19 RID: 15129
	public static string PropQuestType = "quest_type";

	// Token: 0x04003B1A RID: 15130
	public static string PropAddsToTierComplete = "add_to_tier_complete";

	// Token: 0x04003B1B RID: 15131
	public static string PropRewardChoicesCount = "reward_choices_count";

	// Token: 0x04003B1C RID: 15132
	public static string PropExtraTags = "extra_tags";

	// Token: 0x04003B1D RID: 15133
	public static string PropFilterTags = "filter_tags";

	// Token: 0x04003B1E RID: 15134
	public static string PropQuestStage = "quest_stage";

	// Token: 0x04003B1F RID: 15135
	public static string PropQuestHints = "quest_hints";

	// Token: 0x04003B20 RID: 15136
	public static string PropQuestHintRequirement = "quest_hint_requirement";

	// Token: 0x04003B21 RID: 15137
	public static string PropQuestGameStageMod = "gamestage_mod";

	// Token: 0x04003B22 RID: 15138
	public static string PropQuestGameStageBonus = "gamestage_bonus";

	// Token: 0x04003B23 RID: 15139
	public static string PropSpawnMultiplier = "spawn_multiplier";

	// Token: 0x04003B24 RID: 15140
	public static string PropResetTraderQuests = "reset_trader_quests";

	// Token: 0x04003B25 RID: 15141
	public static string PropSingleQuest = "single_quest";

	// Token: 0x04003B26 RID: 15142
	public static string PropAlwaysAllow = "always_allow";

	// Token: 0x04003B27 RID: 15143
	public static string PropAllowRemove = "allow_remove";

	// Token: 0x04003B28 RID: 15144
	public static string PropMaxQuestCount = "max_quest_count";

	// Token: 0x04003B40 RID: 15168
	public List<string> QuestHints;

	// Token: 0x04003B41 RID: 15169
	public global::SandboxOptions.SandboxOptions QuestHintRequirement = global::SandboxOptions.SandboxOptions.Max;

	// Token: 0x04003B42 RID: 15170
	public int RewardChoicesCount = 2;

	// Token: 0x04003B43 RID: 15171
	public FastTags<TagGroup.Global> ExtraTags = FastTags<TagGroup.Global>.none;

	// Token: 0x04003B44 RID: 15172
	public FastTags<TagGroup.Global> FilterTags = FastTags<TagGroup.Global>.none;

	// Token: 0x04003B45 RID: 15173
	public float GameStageMod;

	// Token: 0x04003B46 RID: 15174
	public float GameStageBonus;

	// Token: 0x04003B47 RID: 15175
	public float SpawnMultiplier = 1f;

	// Token: 0x04003B48 RID: 15176
	public bool ResetTraderQuests;

	// Token: 0x04003B49 RID: 15177
	public bool SingleQuest;

	// Token: 0x04003B4A RID: 15178
	public bool AlwaysAllow;

	// Token: 0x04003B4B RID: 15179
	public bool AllowRemove = true;

	// Token: 0x04003B4C RID: 15180
	public int MaxQuestCount;

	// Token: 0x04003B4D RID: 15181
	public QuestClass.CompletionTypes CompletionType;

	// Token: 0x04003B4E RID: 15182
	public List<BaseQuestCriteria> Criteria = new List<BaseQuestCriteria>();

	// Token: 0x04003B4F RID: 15183
	public List<BaseQuestAction> Actions = new List<BaseQuestAction>();

	// Token: 0x04003B50 RID: 15184
	public List<QuestEvent> Events = new List<QuestEvent>();

	// Token: 0x04003B51 RID: 15185
	public List<BaseRequirement> Requirements = new List<BaseRequirement>();

	// Token: 0x04003B52 RID: 15186
	public List<BaseObjective> Objectives = new List<BaseObjective>();

	// Token: 0x04003B53 RID: 15187
	public List<BaseReward> Rewards = new List<BaseReward>();

	// Token: 0x04003B54 RID: 15188
	public Dictionary<string, string> Variables = new Dictionary<string, string>();

	// Token: 0x04003B55 RID: 15189
	public DynamicProperties Properties = new DynamicProperties();

	// Token: 0x020009D6 RID: 2518
	public enum CompletionTypes
	{
		// Token: 0x04003B57 RID: 15191
		AutoComplete,
		// Token: 0x04003B58 RID: 15192
		TurnIn
	}
}
