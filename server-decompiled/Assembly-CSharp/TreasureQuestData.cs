using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x0200098A RID: 2442
[Preserve]
public class TreasureQuestData : BaseQuestData
{
	// Token: 0x1700079C RID: 1948
	// (get) Token: 0x060046C8 RID: 18120 RVA: 0x001C1015 File Offset: 0x001BF215
	// (set) Token: 0x060046C9 RID: 18121 RVA: 0x001C101D File Offset: 0x001BF21D
	public int BlocksPerReduction
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700079D RID: 1949
	// (get) Token: 0x060046CA RID: 18122 RVA: 0x001C1026 File Offset: 0x001BF226
	// (set) Token: 0x060046CB RID: 18123 RVA: 0x001C102E File Offset: 0x001BF22E
	public Vector3i Position
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700079E RID: 1950
	// (get) Token: 0x060046CC RID: 18124 RVA: 0x001C1037 File Offset: 0x001BF237
	// (set) Token: 0x060046CD RID: 18125 RVA: 0x001C103F File Offset: 0x001BF23F
	public Vector3 TreasureOffset
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x060046CE RID: 18126 RVA: 0x001C1048 File Offset: 0x001BF248
	public TreasureQuestData(int _questCode, int _entityID, int _blocksPerReduction, Vector3i _position, Vector3 _treasureOffset)
	{
		this.questCode = _questCode;
		this.entityList.Add(_entityID);
		this.Position = _position;
		this.TreasureOffset = _treasureOffset;
		this.BlocksPerReduction = _blocksPerReduction;
	}

	// Token: 0x060046CF RID: 18127 RVA: 0x001C107A File Offset: 0x001BF27A
	public void AddSharedQuester(int _entityID, int _blocksPerReduction)
	{
		if (_blocksPerReduction < this.BlocksPerReduction)
		{
			this.SendBlocksPerReductionUpdate(this.BlocksPerReduction);
		}
		base.AddSharedQuester(_entityID);
	}

	// Token: 0x060046D0 RID: 18128 RVA: 0x001C1098 File Offset: 0x001BF298
	public void SendBlocksPerReductionUpdate(int _newBlocksPerReduction)
	{
		this.BlocksPerReduction = _newBlocksPerReduction;
		World world = GameManager.Instance.World;
		for (int i = 0; i < this.entityList.Count; i++)
		{
			EntityPlayer entityPlayer = world.GetEntity(this.entityList[i]) as EntityPlayer;
			if (entityPlayer is EntityPlayerLocal)
			{
				ObjectiveTreasureChest objectiveForQuest = entityPlayer.QuestJournal.GetObjectiveForQuest<ObjectiveTreasureChest>(this.questCode);
				if (objectiveForQuest != null)
				{
					objectiveForQuest.CurrentBlocksPerReduction = this.BlocksPerReduction;
				}
			}
			else
			{
				SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageQuestTreasurePoint>().Setup(this.questCode, this.BlocksPerReduction), false, this.entityList[i], -1, -1, null, 192, false);
			}
		}
	}

	// Token: 0x060046D1 RID: 18129 RVA: 0x001C1155 File Offset: 0x001BF355
	public void UpdatePosition(Vector3i _pos)
	{
		this.Position = _pos;
	}

	// Token: 0x060046D2 RID: 18130 RVA: 0x001C115E File Offset: 0x001BF35E
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void RemoveFromDictionary()
	{
		QuestEventManager.Current.TreasureQuestDictionary.Remove(this.questCode);
	}

	// Token: 0x060046D3 RID: 18131 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnRemove(EntityPlayer player)
	{
	}
}
