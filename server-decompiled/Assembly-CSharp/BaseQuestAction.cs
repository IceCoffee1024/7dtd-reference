using System;
using System.Collections;
using System.Globalization;
using UnityEngine;

// Token: 0x02000977 RID: 2423
public abstract class BaseQuestAction
{
	// Token: 0x17000790 RID: 1936
	// (get) Token: 0x06004657 RID: 18007 RVA: 0x001BFE93 File Offset: 0x001BE093
	// (set) Token: 0x06004658 RID: 18008 RVA: 0x001BFE9B File Offset: 0x001BE09B
	public Quest OwnerQuest { get; set; }

	// Token: 0x17000791 RID: 1937
	// (get) Token: 0x06004659 RID: 18009 RVA: 0x001BFEA4 File Offset: 0x001BE0A4
	// (set) Token: 0x0600465A RID: 18010 RVA: 0x001BFEAC File Offset: 0x001BE0AC
	public QuestClass Owner { get; set; }

	// Token: 0x17000792 RID: 1938
	// (get) Token: 0x0600465B RID: 18011 RVA: 0x001BFEB5 File Offset: 0x001BE0B5
	// (set) Token: 0x0600465C RID: 18012 RVA: 0x001BFEBD File Offset: 0x001BE0BD
	public int Phase { get; set; }

	// Token: 0x17000793 RID: 1939
	// (get) Token: 0x0600465D RID: 18013 RVA: 0x001BFEC6 File Offset: 0x001BE0C6
	// (set) Token: 0x0600465E RID: 18014 RVA: 0x001BFECE File Offset: 0x001BE0CE
	public float Delay { get; set; }

	// Token: 0x17000794 RID: 1940
	// (get) Token: 0x0600465F RID: 18015 RVA: 0x001BFED7 File Offset: 0x001BE0D7
	// (set) Token: 0x06004660 RID: 18016 RVA: 0x001BFEDF File Offset: 0x001BE0DF
	public bool OnComplete { get; set; }

	// Token: 0x06004661 RID: 18017 RVA: 0x001BFEE8 File Offset: 0x001BE0E8
	public BaseQuestAction()
	{
		this.Phase = 1;
	}

	// Token: 0x06004662 RID: 18018 RVA: 0x001BFEF7 File Offset: 0x001BE0F7
	[PublicizedFrom(EAccessModifier.Protected)]
	public void CopyValues(BaseQuestAction action)
	{
		action.ID = this.ID;
		action.Value = this.Value;
		action.Phase = this.Phase;
		action.Delay = this.Delay;
		action.OnComplete = this.OnComplete;
	}

	// Token: 0x06004663 RID: 18019 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void SetupAction()
	{
	}

	// Token: 0x06004664 RID: 18020 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void PerformAction(Quest ownerQuest)
	{
	}

	// Token: 0x06004665 RID: 18021 RVA: 0x001BFF35 File Offset: 0x001BE135
	public void HandlePerformAction()
	{
		if (this.Delay == 0f)
		{
			this.PerformAction(this.OwnerQuest);
			return;
		}
		GameManager.Instance.StartCoroutine(this.PerformActionLater());
	}

	// Token: 0x06004666 RID: 18022 RVA: 0x001BFF62 File Offset: 0x001BE162
	[PublicizedFrom(EAccessModifier.Protected)]
	public IEnumerator PerformActionLater()
	{
		yield return new WaitForSeconds(this.Delay);
		if (XUi.IsGameRunning())
		{
			this.PerformAction(this.OwnerQuest);
		}
		yield break;
	}

	// Token: 0x06004667 RID: 18023 RVA: 0x001BFF71 File Offset: 0x001BE171
	public virtual void HandleVariables()
	{
		this.ID = this.OwnerQuest.ParseVariable(this.ID);
		this.Value = this.OwnerQuest.ParseVariable(this.Value);
	}

	// Token: 0x06004668 RID: 18024 RVA: 0x0001FF22 File Offset: 0x0001E122
	public virtual BaseQuestAction Clone()
	{
		return null;
	}

	// Token: 0x06004669 RID: 18025 RVA: 0x001BFFA4 File Offset: 0x001BE1A4
	public virtual void ParseProperties(DynamicProperties properties)
	{
		this.Properties = properties;
		this.Owner.HandleVariablesForProperties(properties);
		if (properties.Values.ContainsKey(BaseQuestAction.PropID))
		{
			this.ID = properties.Values[BaseQuestAction.PropID];
		}
		if (properties.Values.ContainsKey(BaseQuestAction.PropValue))
		{
			this.Value = properties.Values[BaseQuestAction.PropValue];
		}
		if (properties.Values.ContainsKey(BaseQuestAction.PropPhase))
		{
			this.Phase = (int)Convert.ToByte(properties.Values[BaseQuestAction.PropPhase]);
		}
		if (properties.Values.ContainsKey(BaseQuestAction.PropPhase))
		{
			this.Phase = (int)Convert.ToByte(properties.Values[BaseQuestAction.PropPhase]);
		}
		if (properties.Values.ContainsKey(BaseQuestAction.PropDelay))
		{
			this.Delay = StringParsers.ParseFloat(properties.Values[BaseQuestAction.PropDelay], 0, -1, NumberStyles.Any);
		}
		if (properties.Values.ContainsKey(BaseQuestAction.PropOnComplete))
		{
			this.OnComplete = StringParsers.ParseBool(properties.Values[BaseQuestAction.PropOnComplete], 0, -1, true);
		}
	}

	// Token: 0x040038EC RID: 14572
	public static string PropID = "id";

	// Token: 0x040038ED RID: 14573
	public static string PropValue = "value";

	// Token: 0x040038EE RID: 14574
	public static string PropPhase = "phase";

	// Token: 0x040038EF RID: 14575
	public static string PropDelay = "delay";

	// Token: 0x040038F0 RID: 14576
	public static string PropOnComplete = "on_complete";

	// Token: 0x040038F1 RID: 14577
	public string ID;

	// Token: 0x040038F2 RID: 14578
	public string Value;

	// Token: 0x040038F8 RID: 14584
	public DynamicProperties Properties;
}
