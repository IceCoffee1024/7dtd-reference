using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020009AC RID: 2476
[Preserve]
public class ObjectiveInteractWithNPC : BaseObjective
{
	// Token: 0x06004848 RID: 18504 RVA: 0x000027FC File Offset: 0x000009FC
	public override void SetupObjective()
	{
	}

	// Token: 0x06004849 RID: 18505 RVA: 0x001C6B9B File Offset: 0x001C4D9B
	public override void SetupDisplay()
	{
		base.Description = Localization.Get("ObjectiveTalkToTrader_keyword", false, null);
		this.StatusText = "";
	}

	// Token: 0x170007CA RID: 1994
	// (get) Token: 0x0600484A RID: 18506 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool PlayObjectiveComplete
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600484B RID: 18507 RVA: 0x001C6BBC File Offset: 0x001C4DBC
	public override void AddHooks()
	{
		QuestEventManager.Current.NPCInteract += this.Current_NPCInteract;
		if (this.useClosest)
		{
			List<Entity> entitiesInBounds = GameManager.Instance.World.GetEntitiesInBounds(null, new Bounds(base.OwnerQuest.Position, new Vector3(50f, 50f, 50f)));
			for (int i = 0; i < entitiesInBounds.Count; i++)
			{
				if (entitiesInBounds[i] is EntityNPC)
				{
					base.OwnerQuest.SetPositionData(Quest.PositionDataTypes.QuestGiver, entitiesInBounds[i].position);
					base.OwnerQuest.QuestGiverID = entitiesInBounds[i].entityId;
					base.OwnerQuest.QuestFaction = ((EntityNPC)entitiesInBounds[i]).NPCInfo.QuestFaction;
					base.OwnerQuest.RallyMarkerActivated = true;
					base.OwnerQuest.HandleMapObject(Quest.PositionDataTypes.QuestGiver, this.NavObjectName, -1);
					return;
				}
			}
		}
	}

	// Token: 0x0600484C RID: 18508 RVA: 0x001C6CB4 File Offset: 0x001C4EB4
	public override void RemoveHooks()
	{
		QuestEventManager.Current.NPCInteract -= this.Current_NPCInteract;
	}

	// Token: 0x0600484D RID: 18509 RVA: 0x001C6CCC File Offset: 0x001C4ECC
	[PublicizedFrom(EAccessModifier.Private)]
	public void Current_NPCInteract(EntityNPC npc)
	{
		if ((!base.OwnerQuest.QuestClass.ReturnToQuestGiver || base.OwnerQuest.QuestGiverID == -1 || base.OwnerQuest.CheckIsQuestGiver(npc.entityId)) && base.OwnerQuest.CheckRequirements())
		{
			if (base.OwnerQuest.QuestFaction == 0)
			{
				base.OwnerQuest.QuestFaction = npc.NPCInfo.QuestFaction;
			}
			this.interactedEntity = npc;
			base.CurrentValue = 1;
			this.Refresh();
		}
	}

	// Token: 0x0600484E RID: 18510 RVA: 0x001C6D50 File Offset: 0x001C4F50
	public override void Refresh()
	{
		if (base.Complete)
		{
			return;
		}
		bool flag = base.CurrentValue == 1;
		base.Complete = flag;
		if (base.Complete)
		{
			base.OwnerQuest.RefreshQuestCompletion(QuestClass.CompletionTypes.AutoComplete, null, this.PlayObjectiveComplete, null);
		}
	}

	// Token: 0x0600484F RID: 18511 RVA: 0x001C6D94 File Offset: 0x001C4F94
	public override BaseObjective Clone()
	{
		ObjectiveInteractWithNPC objectiveInteractWithNPC = new ObjectiveInteractWithNPC();
		this.CopyValues(objectiveInteractWithNPC);
		objectiveInteractWithNPC.useClosest = this.useClosest;
		return objectiveInteractWithNPC;
	}

	// Token: 0x06004850 RID: 18512 RVA: 0x001C6DBB File Offset: 0x001C4FBB
	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		if (properties.Values.ContainsKey(ObjectiveInteractWithNPC.PropUseClosest))
		{
			this.useClosest = StringParsers.ParseBool(properties.Values[ObjectiveInteractWithNPC.PropUseClosest], 0, -1, true);
		}
	}

	// Token: 0x06004851 RID: 18513 RVA: 0x001C6DF4 File Offset: 0x001C4FF4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InternalToParametersDictionary(ref Dictionary<string, object> parameters)
	{
		parameters.Add("interacted_npc", this.interactedEntity.npcID);
	}

	// Token: 0x040039EA RID: 14826
	public static string PropUseClosest = "use_closest";

	// Token: 0x040039EB RID: 14827
	[PublicizedFrom(EAccessModifier.Private)]
	public bool useClosest;

	// Token: 0x040039EC RID: 14828
	[PublicizedFrom(EAccessModifier.Private)]
	public EntityNPC interactedEntity;
}
