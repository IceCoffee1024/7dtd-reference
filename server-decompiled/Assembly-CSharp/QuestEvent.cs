using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x0200098B RID: 2443
[Preserve]
public class QuestEvent
{
	// Token: 0x060046D4 RID: 18132 RVA: 0x001C1176 File Offset: 0x001BF376
	public QuestEvent(string type)
	{
		this.EventType = type;
	}

	// Token: 0x060046D5 RID: 18133 RVA: 0x001C119C File Offset: 0x001BF39C
	public void HandleEvent(Quest quest)
	{
		if (this.IsServerOnly && !SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			return;
		}
		if (GameManager.Instance.World.GetGameRandom().RandomFloat < this.Chance)
		{
			for (int i = 0; i < this.Actions.Count; i++)
			{
				this.Actions[i].PerformAction(quest);
			}
		}
	}

	// Token: 0x060046D6 RID: 18134 RVA: 0x001C1202 File Offset: 0x001BF402
	public virtual void ParseProperties(DynamicProperties properties)
	{
		this.Properties = properties;
		this.Owner.HandleVariablesForProperties(properties);
		properties.ParseFloat(QuestEvent.PropChance, ref this.Chance);
		properties.ParseBool(QuestEvent.PropServerOnly, ref this.IsServerOnly);
	}

	// Token: 0x060046D7 RID: 18135 RVA: 0x001C123C File Offset: 0x001BF43C
	public QuestEvent Clone()
	{
		QuestEvent questEvent = new QuestEvent(this.EventType);
		questEvent.Chance = this.Chance;
		questEvent.IsServerOnly = this.IsServerOnly;
		if (this.Actions != null)
		{
			for (int i = 0; i < this.Actions.Count; i++)
			{
				BaseQuestAction baseQuestAction = this.Actions[i].Clone();
				baseQuestAction.Properties = new DynamicProperties();
				baseQuestAction.Owner = this.Owner;
				if (this.Actions[i].Properties != null)
				{
					baseQuestAction.Properties.CopyFrom(this.Actions[i].Properties, null);
				}
				questEvent.Actions.Add(baseQuestAction);
			}
		}
		return questEvent;
	}

	// Token: 0x04003924 RID: 14628
	public string EventType;

	// Token: 0x04003925 RID: 14629
	public float Chance = 1f;

	// Token: 0x04003926 RID: 14630
	public List<BaseQuestAction> Actions = new List<BaseQuestAction>();

	// Token: 0x04003927 RID: 14631
	public bool IsServerOnly;

	// Token: 0x04003928 RID: 14632
	public static string PropChance = "chance";

	// Token: 0x04003929 RID: 14633
	public static string PropServerOnly = "server_only";

	// Token: 0x0400392A RID: 14634
	public QuestClass Owner;

	// Token: 0x0400392B RID: 14635
	public DynamicProperties Properties;
}
