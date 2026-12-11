using System;
using UnityEngine.Scripting;

// Token: 0x02000989 RID: 2441
[Preserve]
public class RestorePowerQuestData : BaseQuestData
{
	// Token: 0x1700079B RID: 1947
	// (get) Token: 0x060046C2 RID: 18114 RVA: 0x001C0F5D File Offset: 0x001BF15D
	// (set) Token: 0x060046C3 RID: 18115 RVA: 0x001C0F65 File Offset: 0x001BF165
	public Vector3i PrefabPosition
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x060046C4 RID: 18116 RVA: 0x001C0F6E File Offset: 0x001BF16E
	public RestorePowerQuestData(int _questCode, int _entityID, Vector3i _position, string _completeEvent)
	{
		this.CompleteEvent = _completeEvent;
		this.questCode = _questCode;
		this.entityList.Add(_entityID);
		this.PrefabPosition = _position;
	}

	// Token: 0x060046C5 RID: 18117 RVA: 0x001C0FA3 File Offset: 0x001BF1A3
	public void UpdatePosition(Vector3i _pos)
	{
		this.PrefabPosition = _pos;
	}

	// Token: 0x060046C6 RID: 18118 RVA: 0x001C0FAC File Offset: 0x001BF1AC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void RemoveFromDictionary()
	{
		QuestEventManager.Current.BlockActivateQuestDictionary.Remove(this.questCode);
	}

	// Token: 0x060046C7 RID: 18119 RVA: 0x001C0FC4 File Offset: 0x001BF1C4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnRemove(EntityPlayer player)
	{
		if (this.CompleteEvent != "")
		{
			GameEventManager.Current.HandleAction(this.CompleteEvent, null, player, false, this.PrefabPosition, "", "", false, true, "", null, null);
		}
	}

	// Token: 0x04003920 RID: 14624
	public string CompleteEvent = "";
}
