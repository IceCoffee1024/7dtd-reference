using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000991 RID: 2449
public abstract class BaseObjective
{
	// Token: 0x14000052 RID: 82
	// (add) Token: 0x060046FD RID: 18173 RVA: 0x001C1BCC File Offset: 0x001BFDCC
	// (remove) Token: 0x060046FE RID: 18174 RVA: 0x001C1C04 File Offset: 0x001BFE04
	public event ObjectiveValueChanged ValueChanged;

	// Token: 0x170007A0 RID: 1952
	// (get) Token: 0x060046FF RID: 18175 RVA: 0x001C1C39 File Offset: 0x001BFE39
	// (set) Token: 0x06004700 RID: 18176 RVA: 0x001C1C41 File Offset: 0x001BFE41
	public byte CurrentVersion { get; set; }

	// Token: 0x170007A1 RID: 1953
	// (get) Token: 0x06004701 RID: 18177 RVA: 0x001C1C4A File Offset: 0x001BFE4A
	// (set) Token: 0x06004702 RID: 18178 RVA: 0x001C1C52 File Offset: 0x001BFE52
	public BaseObjective.ObjectiveStates ObjectiveState { get; set; }

	// Token: 0x170007A2 RID: 1954
	// (get) Token: 0x06004703 RID: 18179 RVA: 0x001C1C5B File Offset: 0x001BFE5B
	// (set) Token: 0x06004704 RID: 18180 RVA: 0x001C1C71 File Offset: 0x001BFE71
	public bool Complete
	{
		get
		{
			return this.ObjectiveState == BaseObjective.ObjectiveStates.Complete || this.ObjectiveState == BaseObjective.ObjectiveStates.Warning;
		}
		set
		{
			if (value)
			{
				this.ObjectiveState = BaseObjective.ObjectiveStates.Complete;
				this.DisableModifiers();
			}
		}
	}

	// Token: 0x170007A3 RID: 1955
	// (get) Token: 0x06004705 RID: 18181 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool useUpdateLoop
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return false;
		}
	}

	// Token: 0x170007A4 RID: 1956
	// (get) Token: 0x06004706 RID: 18182 RVA: 0x001C1C83 File Offset: 0x001BFE83
	// (set) Token: 0x06004707 RID: 18183 RVA: 0x001C1C8B File Offset: 0x001BFE8B
	public QuestClass OwnerQuestClass { get; set; }

	// Token: 0x170007A5 RID: 1957
	// (get) Token: 0x06004708 RID: 18184 RVA: 0x001C1C94 File Offset: 0x001BFE94
	// (set) Token: 0x06004709 RID: 18185 RVA: 0x001C1C9C File Offset: 0x001BFE9C
	public Quest OwnerQuest { get; set; }

	// Token: 0x170007A6 RID: 1958
	// (get) Token: 0x0600470A RID: 18186 RVA: 0x001C1CA5 File Offset: 0x001BFEA5
	// (set) Token: 0x0600470B RID: 18187 RVA: 0x001C1CAD File Offset: 0x001BFEAD
	public byte Phase { get; set; }

	// Token: 0x0600470C RID: 18188 RVA: 0x001C1CB8 File Offset: 0x001BFEB8
	public BaseObjective()
	{
		this.ObjectiveState = BaseObjective.ObjectiveStates.NotStarted;
		this.Phase = 1;
	}

	// Token: 0x170007A7 RID: 1959
	// (get) Token: 0x0600470D RID: 18189 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual BaseObjective.ObjectiveValueTypes ObjectiveValueType
	{
		get
		{
			return BaseObjective.ObjectiveValueTypes.Boolean;
		}
	}

	// Token: 0x170007A8 RID: 1960
	// (get) Token: 0x0600470E RID: 18190 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool PlayObjectiveComplete
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170007A9 RID: 1961
	// (get) Token: 0x0600470F RID: 18191 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool RequiresZombies
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004710 RID: 18192 RVA: 0x001C1D08 File Offset: 0x001BFF08
	[PublicizedFrom(EAccessModifier.Internal)]
	public void ChangeStatus(bool isSuccess)
	{
		this.ObjectiveState = (isSuccess ? BaseObjective.ObjectiveStates.Complete : BaseObjective.ObjectiveStates.Failed);
		if (isSuccess)
		{
			this.OwnerQuest.RallyMarkerActivated = true;
			this.OwnerQuest.RemoveMapObject();
			this.OwnerQuest.Tracked = true;
			this.OwnerQuest.OwnerJournal.TrackedQuest = this.OwnerQuest;
			this.OwnerQuest.OwnerJournal.RefreshTracked();
			this.OwnerQuest.OwnerJournal.ActiveQuest = this.OwnerQuest;
			this.OwnerQuest.RefreshQuestCompletion(QuestClass.CompletionTypes.AutoComplete, null, true, null);
			return;
		}
		this.OwnerQuest.CloseQuest(Quest.QuestState.Failed, null);
	}

	// Token: 0x170007AA RID: 1962
	// (get) Token: 0x06004711 RID: 18193 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool UpdateUI
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170007AB RID: 1963
	// (get) Token: 0x06004712 RID: 18194 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool NeedsNPCSetPosition
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170007AC RID: 1964
	// (get) Token: 0x06004713 RID: 18195 RVA: 0x001C1DA1 File Offset: 0x001BFFA1
	// (set) Token: 0x06004714 RID: 18196 RVA: 0x001C1DBE File Offset: 0x001BFFBE
	public string Description
	{
		get
		{
			if (!this.displaySetup)
			{
				this.SetupDisplay();
				this.displaySetup = true;
			}
			return this.description;
		}
		[PublicizedFrom(EAccessModifier.Protected)]
		set
		{
			this.description = value;
		}
	}

	// Token: 0x170007AD RID: 1965
	// (get) Token: 0x06004715 RID: 18197 RVA: 0x001C1DC7 File Offset: 0x001BFFC7
	// (set) Token: 0x06004716 RID: 18198 RVA: 0x001C1DE4 File Offset: 0x001BFFE4
	public virtual string StatusText
	{
		get
		{
			if (!this.displaySetup)
			{
				this.SetupDisplay();
				this.displaySetup = true;
			}
			return this.statusText;
		}
		[PublicizedFrom(EAccessModifier.Protected)]
		set
		{
			this.statusText = value;
		}
	}

	// Token: 0x170007AE RID: 1966
	// (get) Token: 0x06004717 RID: 18199 RVA: 0x001C1DED File Offset: 0x001BFFED
	// (set) Token: 0x06004718 RID: 18200 RVA: 0x001C1DF5 File Offset: 0x001BFFF5
	public byte CurrentValue
	{
		get
		{
			return this.currentValue;
		}
		set
		{
			this.currentValue = value;
			this.SetupDisplay();
			if (this.ValueChanged != null)
			{
				this.ValueChanged();
			}
		}
	}

	// Token: 0x170007AF RID: 1967
	// (get) Token: 0x06004719 RID: 18201 RVA: 0x001C1E17 File Offset: 0x001C0017
	// (set) Token: 0x0600471A RID: 18202 RVA: 0x001C1E1F File Offset: 0x001C001F
	public bool Optional { get; set; }

	// Token: 0x170007B0 RID: 1968
	// (get) Token: 0x0600471B RID: 18203 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool AlwaysComplete
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170007B1 RID: 1969
	// (get) Token: 0x0600471C RID: 18204 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool ShowInQuestLog
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600471D RID: 18205 RVA: 0x001C1E28 File Offset: 0x001C0028
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void CopyValues(BaseObjective objective)
	{
		objective.ID = this.ID;
		objective.Value = this.Value;
		objective.Optional = this.Optional;
		objective.currentValue = this.currentValue;
		objective.Phase = this.Phase;
		objective.NavObjectName = this.NavObjectName;
		objective.HiddenObjective = this.HiddenObjective;
		objective.ForcePhaseFinish = this.ForcePhaseFinish;
		if (this.Modifiers != null)
		{
			for (int i = 0; i < this.Modifiers.Count; i++)
			{
				objective.AddModifier(this.Modifiers[i].Clone());
			}
		}
	}

	// Token: 0x0600471E RID: 18206 RVA: 0x001C1ECA File Offset: 0x001C00CA
	public virtual void HandleVariables()
	{
		this.ID = this.OwnerQuest.ParseVariable(this.ID);
		this.Value = this.OwnerQuest.ParseVariable(this.Value);
	}

	// Token: 0x0600471F RID: 18207 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void SetupQuestTag()
	{
	}

	// Token: 0x06004720 RID: 18208 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void SetupObjective()
	{
	}

	// Token: 0x06004721 RID: 18209 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void SetupDisplay()
	{
	}

	// Token: 0x06004722 RID: 18210 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool SetupPosition(EntityNPC ownerNPC = null, EntityPlayer player = null, List<Vector2> usedPOILocations = null, int entityIDforQuests = -1)
	{
		return false;
	}

	// Token: 0x06004723 RID: 18211 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool SetupActivationList(Vector3 prefabPos, List<Vector3i> activateList)
	{
		return false;
	}

	// Token: 0x06004724 RID: 18212 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void SetPosition(Vector3 position, Vector3 size)
	{
	}

	// Token: 0x06004725 RID: 18213 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void SetPosition(Quest.PositionDataTypes dataType, Vector3i position)
	{
	}

	// Token: 0x06004726 RID: 18214 RVA: 0x001C1EFC File Offset: 0x001C00FC
	public void HandleAddHooks()
	{
		this.AddHooks();
		if (!this.Complete && this.Modifiers != null)
		{
			for (int i = 0; i < this.Modifiers.Count; i++)
			{
				this.Modifiers[i].OwnerObjective = this;
				this.Modifiers[i].HandleAddHooks();
			}
		}
		if (this.useUpdateLoop)
		{
			QuestEventManager.Current.AddObjectiveToBeUpdated(this);
		}
	}

	// Token: 0x06004727 RID: 18215 RVA: 0x001C1F6C File Offset: 0x001C016C
	public void HandleRemoveHooks()
	{
		this.RemoveHooks();
		this.RemoveNavObject();
		if (this.Modifiers != null)
		{
			for (int i = 0; i < this.Modifiers.Count; i++)
			{
				this.Modifiers[i].HandleRemoveHooks();
			}
		}
		if (this.useUpdateLoop)
		{
			QuestEventManager.Current.RemoveObjectiveToBeUpdated(this);
		}
	}

	// Token: 0x06004728 RID: 18216 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void AddHooks()
	{
	}

	// Token: 0x06004729 RID: 18217 RVA: 0x001C1FC7 File Offset: 0x001C01C7
	public virtual void AddNavObject(Vector3 position)
	{
		if (this.NavObjectName != "")
		{
			this.NavObject = NavObjectManager.Instance.RegisterNavObject(this.NavObjectName, position, "", false, -1, null);
		}
	}

	// Token: 0x0600472A RID: 18218 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void RemoveHooks()
	{
	}

	// Token: 0x0600472B RID: 18219 RVA: 0x001C1FFA File Offset: 0x001C01FA
	public virtual void RemoveNavObject()
	{
		if (this.NavObject != null)
		{
			NavObjectManager.Instance.UnRegisterNavObject(this.NavObject);
			this.NavObject = null;
		}
	}

	// Token: 0x0600472C RID: 18220 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Refresh()
	{
	}

	// Token: 0x0600472D RID: 18221 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void RemoveObjectives()
	{
	}

	// Token: 0x0600472E RID: 18222 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void HandleCompleted()
	{
	}

	// Token: 0x0600472F RID: 18223 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void HandlePhaseCompleted()
	{
	}

	// Token: 0x06004730 RID: 18224 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void HandleFailed()
	{
	}

	// Token: 0x06004731 RID: 18225 RVA: 0x001C201B File Offset: 0x001C021B
	public virtual void ResetObjective()
	{
		this.CurrentValue = 0;
	}

	// Token: 0x06004732 RID: 18226 RVA: 0x001C2024 File Offset: 0x001C0224
	public virtual void Read(PooledBinaryReader _br)
	{
		this.CurrentVersion = _br.ReadByte();
		this.currentValue = _br.ReadByte();
	}

	// Token: 0x06004733 RID: 18227 RVA: 0x001C203E File Offset: 0x001C023E
	public virtual void Write(PooledBinaryWriter _bw)
	{
		_bw.Write(BaseObjective.FileVersion);
		_bw.Write(this.CurrentValue);
	}

	// Token: 0x06004734 RID: 18228 RVA: 0x0001FF22 File Offset: 0x0001E122
	public virtual BaseObjective Clone()
	{
		return null;
	}

	// Token: 0x06004735 RID: 18229 RVA: 0x001C2057 File Offset: 0x001C0257
	public void HandleUpdate(float deltaTime)
	{
		if (this.Phase == this.OwnerQuest.CurrentPhase)
		{
			this.Update(deltaTime);
		}
	}

	// Token: 0x06004736 RID: 18230 RVA: 0x001C2074 File Offset: 0x001C0274
	public virtual void Update(float deltaTime)
	{
		if (Time.time > this.updateTime)
		{
			this.updateTime = Time.time + 1f;
			switch (this.CurrentValue)
			{
			case 0:
				this.UpdateState_NeedSetup();
				return;
			case 1:
				this.UpdateState_WaitingForServer();
				return;
			case 2:
				this.UpdateState_Update();
				return;
			case 3:
				this.UpdateState_Completed();
				QuestEventManager.Current.RemoveObjectiveToBeUpdated(this);
				break;
			default:
				return;
			}
		}
	}

	// Token: 0x06004737 RID: 18231 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void UpdateState_NeedSetup()
	{
	}

	// Token: 0x06004738 RID: 18232 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void UpdateState_WaitingForServer()
	{
	}

	// Token: 0x06004739 RID: 18233 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void UpdateState_Update()
	{
	}

	// Token: 0x0600473A RID: 18234 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void UpdateState_Completed()
	{
	}

	// Token: 0x0600473B RID: 18235 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool SetLocation(Vector3 pos, Vector3 size)
	{
		return false;
	}

	// Token: 0x0600473C RID: 18236 RVA: 0x00032197 File Offset: 0x00030397
	public virtual string ParseBinding(string bindingName)
	{
		return "";
	}

	// Token: 0x0600473D RID: 18237 RVA: 0x001C20E4 File Offset: 0x001C02E4
	public virtual void ParseProperties(DynamicProperties properties)
	{
		this.Properties = properties;
		this.OwnerQuestClass.HandleVariablesForProperties(properties);
		if (properties.Values.ContainsKey(BaseObjective.PropID))
		{
			this.ID = properties.Values[BaseObjective.PropID];
		}
		if (properties.Values.ContainsKey(BaseObjective.PropValue))
		{
			this.Value = properties.Values[BaseObjective.PropValue];
		}
		if (properties.Values.ContainsKey(BaseObjective.PropPhase))
		{
			this.Phase = Convert.ToByte(properties.Values[BaseObjective.PropPhase]);
			if (this.Phase > this.OwnerQuestClass.HighestPhase)
			{
				this.OwnerQuestClass.HighestPhase = this.Phase;
			}
		}
		if (properties.Values.ContainsKey(BaseObjective.PropOptional))
		{
			bool flag;
			StringParsers.TryParseBool(properties.Values[BaseObjective.PropOptional], out flag);
			this.Optional = flag;
		}
		if (properties.Values.ContainsKey(BaseObjective.PropNavObject))
		{
			this.NavObjectName = properties.Values[BaseObjective.PropNavObject];
		}
		if (properties.Values.ContainsKey(BaseObjective.PropHidden))
		{
			this.HiddenObjective = StringParsers.ParseBool(properties.Values[BaseObjective.PropHidden], 0, -1, true);
		}
		properties.ParseBool(BaseObjective.PropForcePhaseFinish, ref this.ForcePhaseFinish);
	}

	// Token: 0x0600473E RID: 18238 RVA: 0x001C223F File Offset: 0x001C043F
	public void AddModifier(BaseObjectiveModifier modifier)
	{
		if (this.Modifiers == null)
		{
			this.Modifiers = new List<BaseObjectiveModifier>();
		}
		this.Modifiers.Add(modifier);
		modifier.OwnerObjective = this;
	}

	// Token: 0x0600473F RID: 18239 RVA: 0x001C2268 File Offset: 0x001C0468
	[PublicizedFrom(EAccessModifier.Private)]
	public void DisableModifiers()
	{
		if (this.Modifiers != null)
		{
			for (int i = 0; i < this.Modifiers.Count; i++)
			{
				this.Modifiers[i].HandleRemoveHooks();
			}
		}
	}

	// Token: 0x06004740 RID: 18240 RVA: 0x001C22A4 File Offset: 0x001C04A4
	public IReadOnlyDictionary<string, object> ToParametersDictionary()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("objective_state", this.ObjectiveState.ToString());
		dictionary.Add("objective_optional", this.Optional);
		dictionary.Add("objective_hidden", this.HiddenObjective);
		dictionary.Add("objective_phase", this.Phase);
		this.InternalToParametersDictionary(ref dictionary);
		return dictionary;
	}

	// Token: 0x06004741 RID: 18241
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract void InternalToParametersDictionary(ref Dictionary<string, object> parameters);

	// Token: 0x04003944 RID: 14660
	public static byte FileVersion = 0;

	// Token: 0x04003945 RID: 14661
	public static string PropID = "id";

	// Token: 0x04003946 RID: 14662
	public static string PropValue = "value";

	// Token: 0x04003947 RID: 14663
	public static string PropPhase = "phase";

	// Token: 0x04003948 RID: 14664
	public static string PropOptional = "optional";

	// Token: 0x04003949 RID: 14665
	public static string PropNavObject = "nav_object";

	// Token: 0x0400394A RID: 14666
	public static string PropHidden = "hidden";

	// Token: 0x0400394B RID: 14667
	public static string PropForcePhaseFinish = "force_phase_finish";

	// Token: 0x0400394D RID: 14669
	public string ID;

	// Token: 0x0400394F RID: 14671
	public string Value;

	// Token: 0x04003953 RID: 14675
	[PublicizedFrom(EAccessModifier.Private)]
	public bool displaySetup;

	// Token: 0x04003955 RID: 14677
	[PublicizedFrom(EAccessModifier.Protected)]
	public string keyword = "";

	// Token: 0x04003956 RID: 14678
	[PublicizedFrom(EAccessModifier.Private)]
	public string description = "";

	// Token: 0x04003957 RID: 14679
	[PublicizedFrom(EAccessModifier.Private)]
	public string statusText = "";

	// Token: 0x04003958 RID: 14680
	public bool HiddenObjective;

	// Token: 0x04003959 RID: 14681
	public bool ForcePhaseFinish;

	// Token: 0x0400395A RID: 14682
	[PublicizedFrom(EAccessModifier.Protected)]
	public NavObject NavObject;

	// Token: 0x0400395B RID: 14683
	[PublicizedFrom(EAccessModifier.Protected)]
	public string NavObjectName = "";

	// Token: 0x0400395C RID: 14684
	public List<BaseObjectiveModifier> Modifiers;

	// Token: 0x0400395D RID: 14685
	public DynamicProperties Properties;

	// Token: 0x0400395E RID: 14686
	[PublicizedFrom(EAccessModifier.Protected)]
	public byte currentValue;

	// Token: 0x04003960 RID: 14688
	[PublicizedFrom(EAccessModifier.Private)]
	public float updateTime;

	// Token: 0x02000992 RID: 2450
	public enum ObjectiveStates
	{
		// Token: 0x04003962 RID: 14690
		NotStarted,
		// Token: 0x04003963 RID: 14691
		InProgress,
		// Token: 0x04003964 RID: 14692
		Warning,
		// Token: 0x04003965 RID: 14693
		Complete,
		// Token: 0x04003966 RID: 14694
		Failed
	}

	// Token: 0x02000993 RID: 2451
	public enum ObjectiveTypes
	{
		// Token: 0x04003968 RID: 14696
		AnimalKill,
		// Token: 0x04003969 RID: 14697
		Assemble,
		// Token: 0x0400396A RID: 14698
		BlockPickup,
		// Token: 0x0400396B RID: 14699
		BlockPlace,
		// Token: 0x0400396C RID: 14700
		BlockUpgrade,
		// Token: 0x0400396D RID: 14701
		Buff,
		// Token: 0x0400396E RID: 14702
		ExchangeItemFrom,
		// Token: 0x0400396F RID: 14703
		Fetch,
		// Token: 0x04003970 RID: 14704
		FetchKeep,
		// Token: 0x04003971 RID: 14705
		CraftItem,
		// Token: 0x04003972 RID: 14706
		Repair,
		// Token: 0x04003973 RID: 14707
		Scrap,
		// Token: 0x04003974 RID: 14708
		SkillsPurchased,
		// Token: 0x04003975 RID: 14709
		Time,
		// Token: 0x04003976 RID: 14710
		Wear,
		// Token: 0x04003977 RID: 14711
		WindowOpen,
		// Token: 0x04003978 RID: 14712
		ZombieKill
	}

	// Token: 0x02000994 RID: 2452
	public enum ObjectiveValueTypes
	{
		// Token: 0x0400397A RID: 14714
		Boolean,
		// Token: 0x0400397B RID: 14715
		Number,
		// Token: 0x0400397C RID: 14716
		Time,
		// Token: 0x0400397D RID: 14717
		Distance
	}

	// Token: 0x02000995 RID: 2453
	[PublicizedFrom(EAccessModifier.Protected)]
	public enum UpdateStates
	{
		// Token: 0x0400397F RID: 14719
		NeedSetup,
		// Token: 0x04003980 RID: 14720
		WaitingForServer,
		// Token: 0x04003981 RID: 14721
		Update,
		// Token: 0x04003982 RID: 14722
		Completed
	}
}
