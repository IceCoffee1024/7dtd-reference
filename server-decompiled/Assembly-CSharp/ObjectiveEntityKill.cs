using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020009A1 RID: 2465
[Preserve]
public class ObjectiveEntityKill : BaseObjective
{
	// Token: 0x170007BB RID: 1979
	// (get) Token: 0x060047B6 RID: 18358 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override BaseObjective.ObjectiveValueTypes ObjectiveValueType
	{
		get
		{
			return BaseObjective.ObjectiveValueTypes.Number;
		}
	}

	// Token: 0x170007BC RID: 1980
	// (get) Token: 0x060047B7 RID: 18359 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool RequiresZombies
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060047B8 RID: 18360 RVA: 0x001C3C78 File Offset: 0x001C1E78
	public override void SetupObjective()
	{
		this.neededKillCount = Convert.ToInt32(this.Value);
		if (this.ID != null)
		{
			string[] array = this.ID.Split(',', StringSplitOptions.None);
			if (array.Length > 1)
			{
				this.ID = array[0];
				this.entityNames = new string[array.Length - 1];
				for (int i = 1; i < array.Length; i++)
				{
					this.entityNames[i - 1] = array[i];
				}
			}
		}
	}

	// Token: 0x060047B9 RID: 18361 RVA: 0x001C3CE8 File Offset: 0x001C1EE8
	public override void SetupDisplay()
	{
		this.keyword = Localization.Get("ObjectiveZombieKill_keyword", false, null);
		if (this.localizedName == "")
		{
			this.localizedName = ((this.ID != null && this.ID != "") ? Localization.Get(this.ID, false, null) : "Any Zombie");
		}
		base.Description = string.Format(this.keyword, this.localizedName);
		this.StatusText = string.Format("{0}/{1}", base.CurrentValue, this.neededKillCount);
	}

	// Token: 0x060047BA RID: 18362 RVA: 0x001C3D8A File Offset: 0x001C1F8A
	public override void AddHooks()
	{
		QuestEventManager.Current.EntityKill += this.Current_EntityKill;
	}

	// Token: 0x060047BB RID: 18363 RVA: 0x001C3DA2 File Offset: 0x001C1FA2
	public override void RemoveHooks()
	{
		QuestEventManager.Current.EntityKill -= this.Current_EntityKill;
	}

	// Token: 0x060047BC RID: 18364 RVA: 0x001C3DBC File Offset: 0x001C1FBC
	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_EntityKill(EntityAlive killedBy, EntityAlive killedEntity)
	{
		if (base.Complete)
		{
			return;
		}
		bool flag = false;
		string entityClassName = killedEntity.EntityClass.entityClassName;
		if (this.targetTags.IsEmpty)
		{
			if (this.ID == null || entityClassName.EqualsCaseInsensitive(this.ID))
			{
				flag = true;
			}
			if (!flag && this.entityNames != null)
			{
				for (int i = 0; i < this.entityNames.Length; i++)
				{
					if (this.entityNames[i].EqualsCaseInsensitive(entityClassName))
					{
						flag = true;
						break;
					}
				}
			}
		}
		else
		{
			flag = killedEntity.EntityClass.Tags.Test_AnySet(this.targetTags);
		}
		if (flag && base.OwnerQuest.CheckRequirements())
		{
			byte currentValue = base.CurrentValue;
			base.CurrentValue = currentValue + 1;
			this.Refresh();
		}
	}

	// Token: 0x060047BD RID: 18365 RVA: 0x001C3E77 File Offset: 0x001C2077
	public override void Refresh()
	{
		if (base.Complete)
		{
			return;
		}
		base.Complete = (int)base.CurrentValue >= this.neededKillCount;
		if (base.Complete)
		{
			base.OwnerQuest.RefreshQuestCompletion(QuestClass.CompletionTypes.AutoComplete, null, true, null);
		}
	}

	// Token: 0x060047BE RID: 18366 RVA: 0x001C3EB0 File Offset: 0x001C20B0
	public override BaseObjective Clone()
	{
		ObjectiveEntityKill objectiveEntityKill = new ObjectiveEntityKill();
		this.CopyValues(objectiveEntityKill);
		objectiveEntityKill.localizedName = this.localizedName;
		objectiveEntityKill.targetTags = this.targetTags;
		return objectiveEntityKill;
	}

	// Token: 0x060047BF RID: 18367 RVA: 0x001C3EE4 File Offset: 0x001C20E4
	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		if (properties.Values.ContainsKey(ObjectiveEntityKill.PropObjectiveKey))
		{
			this.localizedName = Localization.Get(properties.Values[ObjectiveEntityKill.PropObjectiveKey], false, null);
		}
		properties.ParseString(ObjectiveEntityKill.PropEntityNames, ref this.ID);
		properties.ParseString(ObjectiveEntityKill.PropNeededCount, ref this.Value);
		string text = "";
		properties.ParseString(ObjectiveEntityKill.PropTargetTags, ref text);
		this.targetTags = FastTags<TagGroup.Global>.Parse(text);
	}

	// Token: 0x060047C0 RID: 18368 RVA: 0x001C3F68 File Offset: 0x001C2168
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		string text = this.ID ?? "";
		if (this.entityNames != null)
		{
			for (int i = 0; i < this.entityNames.Length; i++)
			{
				if (!string.IsNullOrEmpty(this.entityNames[i]))
				{
					text = ((text.Length > 0) ? (text + "," + this.entityNames[i]) : this.entityNames[i]);
				}
			}
		}
		parameters.Add("target_ids", text);
		parameters.Add("count", this.neededKillCount);
	}

	// Token: 0x060047C1 RID: 18369 RVA: 0x001C3FFC File Offset: 0x001C21FC
	public override string ParseBinding(string bindingName)
	{
		string id = this.ID;
		string value = this.Value;
		if (this.localizedName == "")
		{
			this.localizedName = ((id != null && id != "") ? Localization.Get(id, false, null) : "Any Zombie");
		}
		if (bindingName == "target")
		{
			return this.localizedName;
		}
		if (!(bindingName == "targetwithcount"))
		{
			return "";
		}
		return Convert.ToInt32(value).ToString() + " " + this.localizedName;
	}

	// Token: 0x040039A9 RID: 14761
	[PublicizedFrom(EAccessModifier.Private)]
	public string localizedName = "";

	// Token: 0x040039AA RID: 14762
	[PublicizedFrom(EAccessModifier.Private)]
	public int neededKillCount;

	// Token: 0x040039AB RID: 14763
	[PublicizedFrom(EAccessModifier.Private)]
	public string[] entityNames;

	// Token: 0x040039AC RID: 14764
	[PublicizedFrom(EAccessModifier.Private)]
	public FastTags<TagGroup.Global> targetTags = FastTags<TagGroup.Global>.none;

	// Token: 0x040039AD RID: 14765
	public static string PropObjectiveKey = "objective_name_key";

	// Token: 0x040039AE RID: 14766
	public static string PropNeededCount = "needed_count";

	// Token: 0x040039AF RID: 14767
	public static string PropEntityNames = "entity_names";

	// Token: 0x040039B0 RID: 14768
	public static string PropTargetTags = "target_tags";
}
