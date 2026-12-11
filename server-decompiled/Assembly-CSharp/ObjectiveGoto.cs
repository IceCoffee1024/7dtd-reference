using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020009AB RID: 2475
[Preserve]
public class ObjectiveGoto : BaseObjective
{
	// Token: 0x170007C5 RID: 1989
	// (get) Token: 0x0600482F RID: 18479 RVA: 0x0004700E File Offset: 0x0004520E
	public override BaseObjective.ObjectiveValueTypes ObjectiveValueType
	{
		get
		{
			return BaseObjective.ObjectiveValueTypes.Distance;
		}
	}

	// Token: 0x170007C6 RID: 1990
	// (get) Token: 0x06004830 RID: 18480 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool NeedsNPCSetPosition
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06004831 RID: 18481 RVA: 0x001C5D80 File Offset: 0x001C3F80
	public override void SetupObjective()
	{
		if (this.ID == "trader")
		{
			Localization.Get("xuiTrader", false, null);
		}
		this.keyword = string.Format(Localization.Get("ObjectiveGoto_keyword", false, null), Localization.Get(this.locationName, false, null));
		this.distance = StringParsers.ParseFloat(this.Value, 0, -1, NumberStyles.Any);
		this.SetupIcon();
		if (base.OwnerQuest.Active)
		{
			base.OwnerQuest.HandleMapObject(Quest.PositionDataTypes.POIPosition, this.NavObjectName, -1);
		}
	}

	// Token: 0x170007C7 RID: 1991
	// (get) Token: 0x06004832 RID: 18482 RVA: 0x001C31BC File Offset: 0x001C13BC
	public override bool UpdateUI
	{
		get
		{
			return base.ObjectiveState != BaseObjective.ObjectiveStates.Failed;
		}
	}

	// Token: 0x170007C8 RID: 1992
	// (get) Token: 0x06004833 RID: 18483 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool useUpdateLoop
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return true;
		}
	}

	// Token: 0x06004834 RID: 18484 RVA: 0x001C31CA File Offset: 0x001C13CA
	public override void SetupDisplay()
	{
		base.Description = this.keyword;
		this.StatusText = "";
	}

	// Token: 0x170007C9 RID: 1993
	// (get) Token: 0x06004835 RID: 18485 RVA: 0x001C5E10 File Offset: 0x001C4010
	public override string StatusText
	{
		get
		{
			if (this.poiNotFound && base.OwnerQuest.Position == Vector3.zero)
			{
				return "NO TRADER";
			}
			if (base.OwnerQuest.CurrentState == Quest.QuestState.InProgress)
			{
				return ValueDisplayFormatters.Distance(this.currentDistance);
			}
			if (base.OwnerQuest.CurrentState == Quest.QuestState.NotStarted)
			{
				return "";
			}
			if (base.ObjectiveState == BaseObjective.ObjectiveStates.Failed)
			{
				return Localization.Get("failed", false, null);
			}
			return Localization.Get("completed", false, null);
		}
	}

	// Token: 0x06004836 RID: 18486 RVA: 0x001C5E91 File Offset: 0x001C4091
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void SetupIcon()
	{
		if (this.ID.EqualsCaseInsensitive("trader"))
		{
			this.icon = "ui_game_symbol_map_trader";
		}
	}

	// Token: 0x06004837 RID: 18487 RVA: 0x001C5EB0 File Offset: 0x001C40B0
	public override bool SetupPosition(EntityNPC ownerNPC = null, EntityPlayer player = null, List<Vector2> usedPOILocations = null, int entityIDforQuests = -1)
	{
		return this.GetPosition(ownerNPC, player, usedPOILocations, entityIDforQuests) != Vector3.zero;
	}

	// Token: 0x06004838 RID: 18488 RVA: 0x001C5EC8 File Offset: 0x001C40C8
	public override void SetPosition(Vector3 POIPosition, Vector3 POISize)
	{
		if (POISize.x > POISize.z)
		{
			this.distanceOffset = POISize.x;
		}
		else
		{
			this.distanceOffset = POISize.z;
		}
		base.OwnerQuest.SetPositionData(Quest.PositionDataTypes.POIPosition, POIPosition);
		base.OwnerQuest.SetPositionData(Quest.PositionDataTypes.POISize, POISize);
		this.position = this.GetMidPOIPosition(POIPosition, POISize);
		base.OwnerQuest.Position = this.position;
	}

	// Token: 0x06004839 RID: 18489 RVA: 0x001C5F38 File Offset: 0x001C4138
	[PublicizedFrom(EAccessModifier.Protected)]
	public Vector3 GetMidPOIPosition(Vector3 poiPosition, Vector3 poiSize)
	{
		int num = (int)(poiPosition.x + poiSize.x / 2f);
		int num2 = (int)(poiPosition.z + poiSize.z / 2f);
		int num3 = (int)GameManager.Instance.World.GetHeightAt((float)num, (float)num2);
		return new Vector3((float)num, (float)num3, (float)num2);
	}

	// Token: 0x0600483A RID: 18490 RVA: 0x001C5F94 File Offset: 0x001C4194
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual Vector3 GetPosition(EntityNPC ownerNPC = null, EntityPlayer entityPlayer = null, List<Vector2> usedPOILocations = null, int entityIDforQuests = -1)
	{
		EntityAlive entityAlive = ((ownerNPC == null) ? base.OwnerQuest.OwnerJournal.OwnerPlayer : ownerNPC);
		if (entityPlayer == null)
		{
			entityPlayer = base.OwnerQuest.OwnerJournal.OwnerPlayer;
		}
		int num = ((ownerNPC == null) ? (-1) : ownerNPC.entityId);
		int num2 = ((entityPlayer == null) ? (-1) : entityPlayer.entityId);
		FastTags<TagGroup.Global> fastTags = FastTags<TagGroup.Global>.none;
		if (!string.IsNullOrEmpty(this.ID))
		{
			fastTags = FastTags<TagGroup.Global>.Parse(this.ID);
		}
		Vector3 zero = Vector3.zero;
		if (base.OwnerQuest.GetPositionData(out this.position, Quest.PositionDataTypes.POIPosition) && base.OwnerQuest.GetPositionData(out zero, Quest.PositionDataTypes.POISize))
		{
			this.position = this.GetMidPOIPosition(this.position, zero);
			base.OwnerQuest.Position = this.position;
			this.positionSet = true;
			if (zero.x > zero.z)
			{
				this.distanceOffset = zero.x;
			}
			else
			{
				this.distanceOffset = zero.z;
			}
			base.OwnerQuest.HandleMapObject(Quest.PositionDataTypes.POIPosition, this.NavObjectName, -1);
			base.CurrentValue = 2;
			return this.position;
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			PrefabInstance prefabInstance = null;
			if (prefabInstance == null)
			{
				prefabInstance = base.OwnerQuest.QuestPrefab;
			}
			int num3 = (int)((ownerNPC != null) ? ownerNPC.NPCInfo.QuestFaction : base.OwnerQuest.QuestFaction);
			usedPOILocations = ((entityPlayer != null) ? entityPlayer.QuestJournal.GetTraderList(num3) : null);
			if (prefabInstance == null)
			{
				string text = "";
				if (base.OwnerQuest != null && base.OwnerQuest.QuestClass != null)
				{
					text = base.OwnerQuest.QuestClass.UniqueKey;
				}
				prefabInstance = GameManager.Instance.World.ChunkCache.ChunkProvider.GetDynamicPrefabDecorator().GetClosestPOIToWorldPos(fastTags, new Vector2(entityAlive.position.x, entityAlive.position.z), usedPOILocations, -1, !this.allowCurrentPoi, this.biomeFilterType, this.biomeFilter, text);
				if (prefabInstance == null)
				{
					prefabInstance = GameManager.Instance.World.ChunkCache.ChunkProvider.GetDynamicPrefabDecorator().GetClosestPOIToWorldPos(fastTags, new Vector2(entityAlive.position.x, entityAlive.position.z), usedPOILocations, -1, !this.allowCurrentPoi, BiomeFilterTypes.SameBiome, "", text);
				}
			}
			if (prefabInstance == null)
			{
				return Vector3.zero;
			}
			Vector2 vector = new Vector2((float)prefabInstance.boundingBoxPosition.x + (float)prefabInstance.boundingBoxSize.x / 2f, (float)prefabInstance.boundingBoxPosition.z + (float)prefabInstance.boundingBoxSize.z / 2f);
			if (vector.x == -0.1f && vector.y == -0.1f)
			{
				Log.Error("ObjectiveGoto: No Trader found.");
				return Vector3.zero;
			}
			int num4 = (int)vector.x;
			int num5 = (int)vector.y;
			int num6 = (int)GameManager.Instance.World.GetHeightAt(vector.x, vector.y);
			this.position = new Vector3((float)num4, (float)num6, (float)num5);
			if (GameManager.Instance.World.IsPositionInBounds(this.position))
			{
				base.OwnerQuest.Position = this.position;
				this.FinalizePoint(new Vector3((float)prefabInstance.boundingBoxPosition.x, (float)prefabInstance.boundingBoxPosition.y, (float)prefabInstance.boundingBoxPosition.z), new Vector3((float)prefabInstance.boundingBoxSize.x, (float)prefabInstance.boundingBoxSize.y, (float)prefabInstance.boundingBoxSize.z));
				base.OwnerQuest.QuestPrefab = prefabInstance;
				base.OwnerQuest.DataVariables.Add("POIName", Localization.Get(base.OwnerQuest.QuestPrefab.location.Name, false, null));
				base.OwnerQuest.DataVariables.Add("POINameKey", base.OwnerQuest.QuestPrefab.location.Name);
				return this.position;
			}
		}
		else
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageQuestGotoPoint>().Setup(num, num2, fastTags, base.OwnerQuest.QuestCode, NetPackageQuestGotoPoint.QuestGotoTypes.Trader, base.OwnerQuest.QuestClass.DifficultyTier, 0, -1, 0f, 0f, 0f, -1f, this.biomeFilterType, this.biomeFilter), false);
			base.CurrentValue = 1;
		}
		return Vector3.zero;
	}

	// Token: 0x0600483B RID: 18491 RVA: 0x001C6424 File Offset: 0x001C4624
	public void FinalizePoint(Vector3 POIPosition, Vector3 POISize)
	{
		if (POISize.x > POISize.z)
		{
			this.distanceOffset = POISize.x;
		}
		else
		{
			this.distanceOffset = POISize.z;
		}
		base.OwnerQuest.SetPositionData(Quest.PositionDataTypes.POIPosition, POIPosition);
		base.OwnerQuest.SetPositionData(Quest.PositionDataTypes.POISize, POISize);
		this.position = this.GetMidPOIPosition(POIPosition, POISize);
		this.positionSet = true;
		base.OwnerQuest.HandleMapObject(Quest.PositionDataTypes.POIPosition, this.NavObjectName, -1);
		if (GameSparksCollector.CollectGamePlayData && base.OwnerQuest.QuestClass.ID == "quest_whiterivercitizen1")
		{
			GameSparksCollector.IncrementCounter(GameSparksCollector.GSDataKey.QuestStarterTraderDistance, ((int)Vector3.Distance(this.position, base.OwnerQuest.OwnerJournal.OwnerPlayer.position) / 50 * 50).ToString(), 1, true, GameSparksCollector.GSDataCollection.SessionUpdates);
		}
		base.CurrentValue = 2;
	}

	// Token: 0x0600483C RID: 18492 RVA: 0x001C6500 File Offset: 0x001C4700
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateState_NeedSetup()
	{
		int num = -1;
		if (base.OwnerQuest != null)
		{
			num = base.OwnerQuest.OwnerJournal.OwnerPlayer.entityId;
		}
		if (this.GetPosition(null, base.OwnerQuest.OwnerJournal.OwnerPlayer, null, num) != Vector3.zero)
		{
			this.poiNotFound = false;
			return;
		}
		this.poiNotFound = true;
	}

	// Token: 0x0600483D RID: 18493 RVA: 0x001C6564 File Offset: 0x001C4764
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateState_Update()
	{
		if (!this.positionSet)
		{
			this.GetPosition(null, null, null, -1);
			return;
		}
		if (this.position.y == 0f)
		{
			this.position.y = (float)((int)GameManager.Instance.World.GetHeightAt(this.position.x, this.position.z));
		}
		EntityPlayer ownerPlayer = base.OwnerQuest.OwnerJournal.OwnerPlayer;
		if (base.OwnerQuest.NavObject != null && base.OwnerQuest.NavObject.TrackedPosition != this.position)
		{
			base.OwnerQuest.NavObject.TrackedPosition = this.position;
		}
		this.currentDistance = Vector3.Distance(ownerPlayer.position, this.position);
		if (this.currentDistance < this.distance + this.distanceOffset && base.OwnerQuest.CheckRequirements())
		{
			base.CurrentValue = 3;
			this.Refresh();
		}
	}

	// Token: 0x0600483E RID: 18494 RVA: 0x001C6660 File Offset: 0x001C4860
	public override void Refresh()
	{
		bool flag = base.CurrentValue == 3;
		base.Complete = flag;
		if (base.Complete)
		{
			base.OwnerQuest.RefreshQuestCompletion(QuestClass.CompletionTypes.AutoComplete, null, true, null);
		}
	}

	// Token: 0x0600483F RID: 18495 RVA: 0x001C6698 File Offset: 0x001C4898
	public override BaseObjective Clone()
	{
		ObjectiveGoto objectiveGoto = new ObjectiveGoto();
		this.CopyValues(objectiveGoto);
		return objectiveGoto;
	}

	// Token: 0x06004840 RID: 18496 RVA: 0x001C66B4 File Offset: 0x001C48B4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void CopyValues(BaseObjective objective)
	{
		base.CopyValues(objective);
		ObjectiveGoto objectiveGoto = (ObjectiveGoto)objective;
		objectiveGoto.distance = this.distance;
		objectiveGoto.biomeFilterType = this.biomeFilterType;
		objectiveGoto.biomeFilter = this.biomeFilter;
		objectiveGoto.locationName = this.locationName;
		objectiveGoto.allowCurrentPoi = this.allowCurrentPoi;
	}

	// Token: 0x06004841 RID: 18497 RVA: 0x001C6709 File Offset: 0x001C4909
	public override bool SetLocation(Vector3 pos, Vector3 size)
	{
		this.FinalizePoint(pos, size);
		return true;
	}

	// Token: 0x06004842 RID: 18498 RVA: 0x001C6714 File Offset: 0x001C4914
	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		if (properties.Values.ContainsKey(ObjectiveGoto.PropDistance))
		{
			this.Value = properties.Values[ObjectiveGoto.PropDistance];
			this.distance = StringParsers.ParseFloat(this.Value, 0, -1, NumberStyles.Any);
		}
		if (properties.Values.ContainsKey(ObjectiveGoto.PropAllowCurrentPOI))
		{
			this.allowCurrentPoi = StringParsers.ParseBool(properties.Values[ObjectiveGoto.PropAllowCurrentPOI], 0, -1, true);
		}
		properties.ParseString(ObjectiveGoto.PropLocation, ref this.ID);
		properties.ParseEnum<BiomeFilterTypes>(ObjectiveGoto.PropBiomeFilterType, ref this.biomeFilterType);
		properties.ParseString(ObjectiveGoto.PropBiomeFilter, ref this.biomeFilter);
		properties.ParseString(ObjectiveGoto.PropLocationName, ref this.locationName);
	}

	// Token: 0x06004843 RID: 18499 RVA: 0x001C67DC File Offset: 0x001C49DC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("location_name", this.locationName);
		parameters.Add("position", this.position.ToString());
	}

	// Token: 0x06004844 RID: 18500 RVA: 0x001C6810 File Offset: 0x001C4A10
	public override void HandleCompleted()
	{
		Vector3 vector;
		if (base.OwnerQuest.OwnerJournal != null && base.OwnerQuest.GetPositionData(out vector, Quest.PositionDataTypes.POIPosition))
		{
			base.OwnerQuest.OwnerJournal.AddTraderPOI(new Vector2(vector.x, vector.z), (int)base.OwnerQuest.QuestFaction);
		}
	}

	// Token: 0x06004845 RID: 18501 RVA: 0x001C6868 File Offset: 0x001C4A68
	public override string ParseBinding(string bindingName)
	{
		string id = this.ID;
		string value = this.Value;
		if (bindingName == "location")
		{
			return this.ID;
		}
		if (!(bindingName == "name"))
		{
			if (!(bindingName == "distance"))
			{
				if (!(bindingName == "direction"))
				{
					if (bindingName == "directionfull")
					{
						if (base.OwnerQuest.QuestGiverID != -1)
						{
							EntityNPC entityNPC = GameManager.Instance.World.GetEntity(base.OwnerQuest.QuestGiverID) as EntityNPC;
							if (entityNPC != null)
							{
								this.position.y = 0f;
								Vector3 vector = entityNPC.position;
								vector.y = 0f;
								return ValueDisplayFormatters.Direction(GameUtils.GetDirByNormal(new Vector2(this.position.x - vector.x, this.position.z - vector.z)), true);
							}
						}
					}
				}
				else if (base.OwnerQuest.QuestGiverID != -1)
				{
					EntityNPC entityNPC2 = GameManager.Instance.World.GetEntity(base.OwnerQuest.QuestGiverID) as EntityNPC;
					if (entityNPC2 != null)
					{
						this.position.y = 0f;
						Vector3 vector2 = entityNPC2.position;
						vector2.y = 0f;
						return ValueDisplayFormatters.Direction(GameUtils.GetDirByNormal(new Vector2(this.position.x - vector2.x, this.position.z - vector2.z)), false);
					}
				}
			}
			else if (base.OwnerQuest.QuestGiverID != -1)
			{
				EntityNPC entityNPC3 = GameManager.Instance.World.GetEntity(base.OwnerQuest.QuestGiverID) as EntityNPC;
				if (entityNPC3 != null)
				{
					Vector3 vector3 = entityNPC3.position;
					this.currentDistance = Vector3.Distance(vector3, this.position);
					return ValueDisplayFormatters.Distance(this.currentDistance);
				}
			}
			return "";
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			if (base.OwnerQuest.DataVariables.ContainsKey("POIName"))
			{
				return base.OwnerQuest.DataVariables["POIName"];
			}
			if (base.OwnerQuest.QuestPrefab == null)
			{
				return "";
			}
			return Localization.Get(base.OwnerQuest.QuestPrefab.location.Name, false, null);
		}
		else
		{
			if (!base.OwnerQuest.DataVariables.ContainsKey("POIName"))
			{
				return "";
			}
			return base.OwnerQuest.DataVariables["POIName"];
		}
	}

	// Token: 0x040039D8 RID: 14808
	public static string PropAllowCurrentPOI = "allow_current_poi";

	// Token: 0x040039D9 RID: 14809
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool allowCurrentPoi;

	// Token: 0x040039DA RID: 14810
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool positionSet;

	// Token: 0x040039DB RID: 14811
	[PublicizedFrom(EAccessModifier.Protected)]
	public float distance = 20f;

	// Token: 0x040039DC RID: 14812
	[PublicizedFrom(EAccessModifier.Protected)]
	public float distanceOffset;

	// Token: 0x040039DD RID: 14813
	[PublicizedFrom(EAccessModifier.Protected)]
	public float currentDistance;

	// Token: 0x040039DE RID: 14814
	[PublicizedFrom(EAccessModifier.Protected)]
	public Vector3 position;

	// Token: 0x040039DF RID: 14815
	[PublicizedFrom(EAccessModifier.Protected)]
	public string icon = "ui_game_symbol_quest";

	// Token: 0x040039E0 RID: 14816
	[PublicizedFrom(EAccessModifier.Protected)]
	public string locationVariable = "gotolocation";

	// Token: 0x040039E1 RID: 14817
	[PublicizedFrom(EAccessModifier.Protected)]
	public BiomeFilterTypes biomeFilterType = BiomeFilterTypes.SameBiome;

	// Token: 0x040039E2 RID: 14818
	[PublicizedFrom(EAccessModifier.Protected)]
	public string biomeFilter = "";

	// Token: 0x040039E3 RID: 14819
	[PublicizedFrom(EAccessModifier.Protected)]
	public string locationName = "";

	// Token: 0x040039E4 RID: 14820
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool poiNotFound;

	// Token: 0x040039E5 RID: 14821
	public static string PropLocation = "location_tag";

	// Token: 0x040039E6 RID: 14822
	public static string PropDistance = "distance";

	// Token: 0x040039E7 RID: 14823
	public static string PropBiomeFilterType = "biome_filter_type";

	// Token: 0x040039E8 RID: 14824
	public static string PropBiomeFilter = "biome_filter";

	// Token: 0x040039E9 RID: 14825
	public static string PropLocationName = "location_name";
}
