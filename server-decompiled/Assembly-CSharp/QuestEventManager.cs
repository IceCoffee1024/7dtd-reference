using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Challenges;
using Quests;
using UnityEngine;

// Token: 0x020009F1 RID: 2545
public class QuestEventManager
{
	// Token: 0x17000824 RID: 2084
	// (get) Token: 0x06004AB3 RID: 19123 RVA: 0x001D3653 File Offset: 0x001D1853
	public static QuestEventManager Current
	{
		get
		{
			if (QuestEventManager.instance == null)
			{
				QuestEventManager.instance = new QuestEventManager();
			}
			return QuestEventManager.instance;
		}
	}

	// Token: 0x17000825 RID: 2085
	// (get) Token: 0x06004AB4 RID: 19124 RVA: 0x001D366B File Offset: 0x001D186B
	public static bool HasInstance
	{
		get
		{
			return QuestEventManager.instance != null;
		}
	}

	// Token: 0x06004AB5 RID: 19125 RVA: 0x001D3678 File Offset: 0x001D1878
	public void SetupTraderPrefabList(TraderArea area)
	{
		if (!this.TraderPrefabList.ContainsKey(area))
		{
			Vector3 vector = area.Position.ToVector3();
			List<PrefabInstance> list = new List<PrefabInstance>();
			GameManager.Instance.GetDynamicPrefabDecorator().GetPOIPrefabs(list);
			List<QuestEventManager.PrefabListData> list2 = new List<QuestEventManager.PrefabListData>();
			QuestEventManager.PrefabListData prefabListData = new QuestEventManager.PrefabListData();
			QuestEventManager.PrefabListData prefabListData2 = new QuestEventManager.PrefabListData();
			QuestEventManager.PrefabListData prefabListData3 = new QuestEventManager.PrefabListData();
			list2.Add(prefabListData);
			list2.Add(prefabListData2);
			list2.Add(prefabListData3);
			for (int i = 0; i < list.Count; i++)
			{
				float num = Vector3.Distance(vector, list[i].boundingBoxPosition);
				if (num <= 500f)
				{
					prefabListData.AddPOI(list[i]);
				}
				else if (num <= 1500f)
				{
					prefabListData2.AddPOI(list[i]);
				}
				else
				{
					prefabListData3.AddPOI(list[i]);
				}
			}
			this.TraderPrefabList.Add(area, list2);
		}
	}

	// Token: 0x06004AB6 RID: 19126 RVA: 0x001D3768 File Offset: 0x001D1968
	public List<PrefabInstance> GetPrefabsForTrader(TraderArea traderArea, int difficulty, int index, GameRandom gameRandom)
	{
		if (traderArea == null)
		{
			return null;
		}
		if (!this.TraderPrefabList.ContainsKey(traderArea))
		{
			this.SetupTraderPrefabList(traderArea);
		}
		QuestEventManager.PrefabListData prefabListData = this.TraderPrefabList[traderArea][index];
		if (gameRandom != null)
		{
			prefabListData.ShuffleDifficulty(difficulty, gameRandom);
		}
		List<PrefabInstance> list;
		if (prefabListData.TierData.TryGetValue(difficulty, out list))
		{
			return list;
		}
		return null;
	}

	// Token: 0x06004AB7 RID: 19127 RVA: 0x001D37C4 File Offset: 0x001D19C4
	public int GetTraderPoiCount(TraderArea traderArea, int difficulty, int index)
	{
		int num = 0;
		if (traderArea == null)
		{
			return 0;
		}
		if (!this.TraderPrefabList.ContainsKey(traderArea))
		{
			this.SetupTraderPrefabList(traderArea);
		}
		List<PrefabInstance> list;
		if (this.TraderPrefabList[traderArea][index].TierData.TryGetValue(difficulty, out list))
		{
			num = list.Count;
		}
		return num;
	}

	// Token: 0x06004AB8 RID: 19128 RVA: 0x001D3818 File Offset: 0x001D1A18
	public List<PrefabInstance> GetPrefabsByDifficultyTier(int difficulty)
	{
		if (this.tierPrefabList.Count == 0)
		{
			List<PrefabInstance> list = new List<PrefabInstance>();
			GameManager.Instance.GetDynamicPrefabDecorator().GetPOIPrefabs(list);
			for (int i = 0; i < list.Count; i++)
			{
				if (!this.tierPrefabList.ContainsKey((int)list[i].prefab.DifficultyTier))
				{
					this.tierPrefabList.Add((int)list[i].prefab.DifficultyTier, new List<PrefabInstance>());
				}
				this.tierPrefabList[(int)list[i].prefab.DifficultyTier].Add(list[i]);
			}
		}
		if (this.tierPrefabList.ContainsKey(difficulty))
		{
			return this.tierPrefabList[difficulty];
		}
		return null;
	}

	// Token: 0x06004AB9 RID: 19129 RVA: 0x001D38E0 File Offset: 0x001D1AE0
	[PublicizedFrom(EAccessModifier.Private)]
	public QuestEventManager()
	{
	}

	// Token: 0x14000053 RID: 83
	// (add) Token: 0x06004ABA RID: 19130 RVA: 0x001D3990 File Offset: 0x001D1B90
	// (remove) Token: 0x06004ABB RID: 19131 RVA: 0x001D39C8 File Offset: 0x001D1BC8
	public event QuestEvent_BlockEvent BlockActivate;

	// Token: 0x06004ABC RID: 19132 RVA: 0x001D39FD File Offset: 0x001D1BFD
	public void BlockActivated(string blockName, Vector3i blockPos)
	{
		if (this.BlockActivate != null)
		{
			this.BlockActivate(blockName, blockPos);
		}
	}

	// Token: 0x14000054 RID: 84
	// (add) Token: 0x06004ABD RID: 19133 RVA: 0x001D3A14 File Offset: 0x001D1C14
	// (remove) Token: 0x06004ABE RID: 19134 RVA: 0x001D3A4C File Offset: 0x001D1C4C
	public event QuestEvent_BlockChangedEvent BlockChange;

	// Token: 0x06004ABF RID: 19135 RVA: 0x001D3A81 File Offset: 0x001D1C81
	public void BlockChanged(Block blockOld, Block blockNew, Vector3i blockPos)
	{
		if (this.BlockChange != null)
		{
			this.BlockChange(blockOld, blockNew, blockPos);
		}
	}

	// Token: 0x14000055 RID: 85
	// (add) Token: 0x06004AC0 RID: 19136 RVA: 0x001D3A9C File Offset: 0x001D1C9C
	// (remove) Token: 0x06004AC1 RID: 19137 RVA: 0x001D3AD4 File Offset: 0x001D1CD4
	public event QuestEvent_BlockDestroyEvent BlockDestroy;

	// Token: 0x06004AC2 RID: 19138 RVA: 0x001D3B0C File Offset: 0x001D1D0C
	public void BlockDestroyed(Block block, BlockValueRef bvRef, Entity byEntity = null)
	{
		Vector3i vector3i;
		if (!bvRef.TryGetBlockPos(out vector3i))
		{
			return;
		}
		if (this.BlockDestroy != null)
		{
			this.BlockDestroy(block, vector3i);
		}
		if (block.AllowBlockTriggers && byEntity)
		{
			EntityPlayer entityPlayer = byEntity as EntityPlayer;
			if (!entityPlayer)
			{
				entityPlayer = byEntity.world.GetClosestPlayer(byEntity, 500f, false);
			}
			if (entityPlayer)
			{
				BlockValue blockValue = default(BlockValue);
				blockValue.type = block.blockID;
				block.HandleTrigger(entityPlayer, entityPlayer.world, vector3i, blockValue);
			}
		}
	}

	// Token: 0x14000056 RID: 86
	// (add) Token: 0x06004AC3 RID: 19139 RVA: 0x001D3B98 File Offset: 0x001D1D98
	// (remove) Token: 0x06004AC4 RID: 19140 RVA: 0x001D3BD0 File Offset: 0x001D1DD0
	public event QuestEvent_BlockEvent BlockPickup;

	// Token: 0x06004AC5 RID: 19141 RVA: 0x001D3C05 File Offset: 0x001D1E05
	public void BlockPickedUp(string blockName, Vector3i blockPos)
	{
		if (this.BlockPickup != null)
		{
			this.BlockPickup(blockName, blockPos);
		}
	}

	// Token: 0x14000057 RID: 87
	// (add) Token: 0x06004AC6 RID: 19142 RVA: 0x001D3C1C File Offset: 0x001D1E1C
	// (remove) Token: 0x06004AC7 RID: 19143 RVA: 0x001D3C54 File Offset: 0x001D1E54
	public event QuestEvent_BlockEvent BlockPlace;

	// Token: 0x06004AC8 RID: 19144 RVA: 0x001D3C89 File Offset: 0x001D1E89
	public void BlockPlaced(string blockName, Vector3i blockPos)
	{
		if (this.BlockPlace != null)
		{
			this.BlockPlace(blockName, blockPos);
		}
	}

	// Token: 0x14000058 RID: 88
	// (add) Token: 0x06004AC9 RID: 19145 RVA: 0x001D3CA0 File Offset: 0x001D1EA0
	// (remove) Token: 0x06004ACA RID: 19146 RVA: 0x001D3CD8 File Offset: 0x001D1ED8
	public event QuestEvent_BlockEvent BlockUpgrade;

	// Token: 0x06004ACB RID: 19147 RVA: 0x001D3D0D File Offset: 0x001D1F0D
	public void BlockUpgraded(string blockName, Vector3i blockPos)
	{
		if (this.BlockUpgrade != null)
		{
			this.BlockUpgrade(blockName, blockPos);
		}
	}

	// Token: 0x14000059 RID: 89
	// (add) Token: 0x06004ACC RID: 19148 RVA: 0x001D3D24 File Offset: 0x001D1F24
	// (remove) Token: 0x06004ACD RID: 19149 RVA: 0x001D3D5C File Offset: 0x001D1F5C
	public event QuestEvent_ItemStackActionEvent AddItem;

	// Token: 0x06004ACE RID: 19150 RVA: 0x001D3D91 File Offset: 0x001D1F91
	public void ItemAdded(ItemStack newStack)
	{
		if (this.AddItem != null)
		{
			this.AddItem(newStack);
		}
	}

	// Token: 0x1400005A RID: 90
	// (add) Token: 0x06004ACF RID: 19151 RVA: 0x001D3DA8 File Offset: 0x001D1FA8
	// (remove) Token: 0x06004AD0 RID: 19152 RVA: 0x001D3DE0 File Offset: 0x001D1FE0
	public event QuestEvent_HarvestStackActionEvent HarvestItem;

	// Token: 0x06004AD1 RID: 19153 RVA: 0x001D3E15 File Offset: 0x001D2015
	public void HarvestedItem(ItemValue heldItem, ItemStack newStack, BlockValue bv)
	{
		if (this.HarvestItem != null)
		{
			this.HarvestItem(heldItem, newStack, bv);
		}
	}

	// Token: 0x1400005B RID: 91
	// (add) Token: 0x06004AD2 RID: 19154 RVA: 0x001D3E30 File Offset: 0x001D2030
	// (remove) Token: 0x06004AD3 RID: 19155 RVA: 0x001D3E68 File Offset: 0x001D2068
	public event QuestEvent_ItemStackActionEvent AssembleItem;

	// Token: 0x06004AD4 RID: 19156 RVA: 0x001D3E9D File Offset: 0x001D209D
	public void AssembledItem(ItemStack newStack)
	{
		if (this.AssembleItem != null)
		{
			this.AssembleItem(newStack);
		}
	}

	// Token: 0x1400005C RID: 92
	// (add) Token: 0x06004AD5 RID: 19157 RVA: 0x001D3EB4 File Offset: 0x001D20B4
	// (remove) Token: 0x06004AD6 RID: 19158 RVA: 0x001D3EEC File Offset: 0x001D20EC
	public event QuestEvent_ItemStackActionEvent CraftItem;

	// Token: 0x06004AD7 RID: 19159 RVA: 0x001D3F21 File Offset: 0x001D2121
	public void CraftedItem(ItemStack newStack)
	{
		if (this.CraftItem != null)
		{
			this.CraftItem(newStack);
		}
	}

	// Token: 0x1400005D RID: 93
	// (add) Token: 0x06004AD8 RID: 19160 RVA: 0x001D3F38 File Offset: 0x001D2138
	// (remove) Token: 0x06004AD9 RID: 19161 RVA: 0x001D3F70 File Offset: 0x001D2170
	public event QuestEvent_ItemStackActionEvent ExchangeFromItem;

	// Token: 0x06004ADA RID: 19162 RVA: 0x001D3FA5 File Offset: 0x001D21A5
	public void ExchangedFromItem(ItemStack newStack)
	{
		if (this.ExchangeFromItem != null)
		{
			this.ExchangeFromItem(newStack);
		}
	}

	// Token: 0x1400005E RID: 94
	// (add) Token: 0x06004ADB RID: 19163 RVA: 0x001D3FBC File Offset: 0x001D21BC
	// (remove) Token: 0x06004ADC RID: 19164 RVA: 0x001D3FF4 File Offset: 0x001D21F4
	public event QuestEvent_ItemStackActionEvent ScrapItem;

	// Token: 0x06004ADD RID: 19165 RVA: 0x001D4029 File Offset: 0x001D2229
	public void ScrappedItem(ItemStack newStack)
	{
		if (this.ScrapItem != null)
		{
			this.ScrapItem(newStack);
		}
	}

	// Token: 0x1400005F RID: 95
	// (add) Token: 0x06004ADE RID: 19166 RVA: 0x001D4040 File Offset: 0x001D2240
	// (remove) Token: 0x06004ADF RID: 19167 RVA: 0x001D4078 File Offset: 0x001D2278
	public event QuestEvent_ItemValueActionEvent RepairItem;

	// Token: 0x06004AE0 RID: 19168 RVA: 0x001D40AD File Offset: 0x001D22AD
	public void RepairedItem(ItemValue newValue)
	{
		if (this.RepairItem != null)
		{
			this.RepairItem(newValue);
		}
	}

	// Token: 0x14000060 RID: 96
	// (add) Token: 0x06004AE1 RID: 19169 RVA: 0x001D40C4 File Offset: 0x001D22C4
	// (remove) Token: 0x06004AE2 RID: 19170 RVA: 0x001D40FC File Offset: 0x001D22FC
	public event QuestEvent_SkillPointSpent SkillPointSpent;

	// Token: 0x14000061 RID: 97
	// (add) Token: 0x06004AE3 RID: 19171 RVA: 0x001D4134 File Offset: 0x001D2334
	// (remove) Token: 0x06004AE4 RID: 19172 RVA: 0x001D416C File Offset: 0x001D236C
	public event QuestEvent_ItemValueActionEvent HoldItem;

	// Token: 0x06004AE5 RID: 19173 RVA: 0x001D41A1 File Offset: 0x001D23A1
	public void HeldItem(ItemValue newValue)
	{
		if (this.HoldItem != null)
		{
			this.HoldItem(newValue);
		}
	}

	// Token: 0x14000062 RID: 98
	// (add) Token: 0x06004AE6 RID: 19174 RVA: 0x001D41B8 File Offset: 0x001D23B8
	// (remove) Token: 0x06004AE7 RID: 19175 RVA: 0x001D41F0 File Offset: 0x001D23F0
	public event QuestEvent_ItemValueActionEvent WearItem;

	// Token: 0x06004AE8 RID: 19176 RVA: 0x001D4225 File Offset: 0x001D2425
	public void WoreItem(ItemValue newValue)
	{
		if (this.WearItem != null)
		{
			this.WearItem(newValue);
		}
	}

	// Token: 0x06004AE9 RID: 19177 RVA: 0x001D423B File Offset: 0x001D243B
	public void SpendSkillPoint(ProgressionValue skill)
	{
		if (this.SkillPointSpent != null)
		{
			this.SkillPointSpent(skill.ProgressionClass.Name);
		}
	}

	// Token: 0x14000063 RID: 99
	// (add) Token: 0x06004AEA RID: 19178 RVA: 0x001D425C File Offset: 0x001D245C
	// (remove) Token: 0x06004AEB RID: 19179 RVA: 0x001D4294 File Offset: 0x001D2494
	public event QuestEvent_WindowChanged WindowChanged;

	// Token: 0x06004AEC RID: 19180 RVA: 0x001D42C9 File Offset: 0x001D24C9
	public void ChangedWindow(string windowName)
	{
		if (this.WindowChanged != null)
		{
			this.WindowChanged(windowName);
		}
	}

	// Token: 0x14000064 RID: 100
	// (add) Token: 0x06004AED RID: 19181 RVA: 0x001D42E0 File Offset: 0x001D24E0
	// (remove) Token: 0x06004AEE RID: 19182 RVA: 0x001D4318 File Offset: 0x001D2518
	public event QuestEvent_ContainerOpened ContainerOpened;

	// Token: 0x06004AEF RID: 19183 RVA: 0x001D434D File Offset: 0x001D254D
	public void OpenedContainer(Vector3i containerLocation, TEFeatureStorage tileEntity, bool firstTimeTouched)
	{
		if (this.ContainerOpened != null)
		{
			this.ContainerOpened(containerLocation, tileEntity, firstTimeTouched);
		}
	}

	// Token: 0x14000065 RID: 101
	// (add) Token: 0x06004AF0 RID: 19184 RVA: 0x001D4368 File Offset: 0x001D2568
	// (remove) Token: 0x06004AF1 RID: 19185 RVA: 0x001D43A0 File Offset: 0x001D25A0
	public event QuestEvent_OpenContainer ContainerClosed;

	// Token: 0x06004AF2 RID: 19186 RVA: 0x001D43D5 File Offset: 0x001D25D5
	public void ClosedContainer(Vector3i containerLocation, TEFeatureStorage tileEntity)
	{
		if (this.ContainerClosed != null)
		{
			this.ContainerClosed(containerLocation, tileEntity);
		}
	}

	// Token: 0x14000066 RID: 102
	// (add) Token: 0x06004AF3 RID: 19187 RVA: 0x001D43EC File Offset: 0x001D25EC
	// (remove) Token: 0x06004AF4 RID: 19188 RVA: 0x001D4424 File Offset: 0x001D2624
	public event QuestEvent_EntityKillEvent EntityKill;

	// Token: 0x06004AF5 RID: 19189 RVA: 0x001D4459 File Offset: 0x001D2659
	public void EntityKilled(EntityAlive killedBy, EntityAlive killedEntity)
	{
		if (this.EntityKill != null && killedBy != null && killedEntity != null)
		{
			this.EntityKill(killedBy, killedEntity);
		}
	}

	// Token: 0x14000067 RID: 103
	// (add) Token: 0x06004AF6 RID: 19190 RVA: 0x001D4484 File Offset: 0x001D2684
	// (remove) Token: 0x06004AF7 RID: 19191 RVA: 0x001D44BC File Offset: 0x001D26BC
	public event QuestEvent_NPCInteracted NPCInteract;

	// Token: 0x06004AF8 RID: 19192 RVA: 0x001D44F1 File Offset: 0x001D26F1
	public void NPCInteracted(EntityNPC entityNPC)
	{
		if (this.NPCInteract != null)
		{
			this.NPCInteract(entityNPC);
		}
	}

	// Token: 0x14000068 RID: 104
	// (add) Token: 0x06004AF9 RID: 19193 RVA: 0x001D4508 File Offset: 0x001D2708
	// (remove) Token: 0x06004AFA RID: 19194 RVA: 0x001D4540 File Offset: 0x001D2740
	public event QuestEvent_NPCInteracted NPCMeet;

	// Token: 0x06004AFB RID: 19195 RVA: 0x001D4575 File Offset: 0x001D2775
	public void NPCMet(EntityNPC entityNPC)
	{
		if (this.NPCMeet != null)
		{
			this.NPCMeet(entityNPC);
		}
	}

	// Token: 0x14000069 RID: 105
	// (add) Token: 0x06004AFC RID: 19196 RVA: 0x001D458C File Offset: 0x001D278C
	// (remove) Token: 0x06004AFD RID: 19197 RVA: 0x001D45C4 File Offset: 0x001D27C4
	public event QuestEvent_SleepersCleared SleepersCleared;

	// Token: 0x06004AFE RID: 19198 RVA: 0x001D45F9 File Offset: 0x001D27F9
	public void ClearedSleepers(Vector3 prefabPos)
	{
		if (this.SleepersCleared != null)
		{
			this.SleepersCleared(prefabPos);
		}
	}

	// Token: 0x1400006A RID: 106
	// (add) Token: 0x06004AFF RID: 19199 RVA: 0x001D4610 File Offset: 0x001D2810
	// (remove) Token: 0x06004B00 RID: 19200 RVA: 0x001D4648 File Offset: 0x001D2848
	public event QuestEvent_Explosion ExplosionDetected;

	// Token: 0x06004B01 RID: 19201 RVA: 0x001D467D File Offset: 0x001D287D
	public void DetectedExplosion(Vector3 explosionPos, int entityID, float blockDamage)
	{
		if (this.ExplosionDetected != null)
		{
			this.ExplosionDetected(explosionPos, entityID, blockDamage);
		}
	}

	// Token: 0x1400006B RID: 107
	// (add) Token: 0x06004B02 RID: 19202 RVA: 0x001D4698 File Offset: 0x001D2898
	// (remove) Token: 0x06004B03 RID: 19203 RVA: 0x001D46D0 File Offset: 0x001D28D0
	public event QuestEvent_PurchaseEvent BuyItems;

	// Token: 0x1400006C RID: 108
	// (add) Token: 0x06004B04 RID: 19204 RVA: 0x001D4708 File Offset: 0x001D2908
	// (remove) Token: 0x06004B05 RID: 19205 RVA: 0x001D4740 File Offset: 0x001D2940
	public event QuestEvent_PurchaseEvent SellItems;

	// Token: 0x06004B06 RID: 19206 RVA: 0x001D4775 File Offset: 0x001D2975
	public void BoughtItems(string traderName, int itemCount)
	{
		if (this.BuyItems != null)
		{
			this.BuyItems(traderName, itemCount);
		}
	}

	// Token: 0x06004B07 RID: 19207 RVA: 0x001D478C File Offset: 0x001D298C
	public void SoldItems(string traderName, int itemCount)
	{
		if (this.SellItems != null)
		{
			this.SellItems(traderName, itemCount);
		}
	}

	// Token: 0x1400006D RID: 109
	// (add) Token: 0x06004B08 RID: 19208 RVA: 0x001D47A4 File Offset: 0x001D29A4
	// (remove) Token: 0x06004B09 RID: 19209 RVA: 0x001D47DC File Offset: 0x001D29DC
	public event QuestEvent_ChallengeCompleteEvent ChallengeComplete;

	// Token: 0x06004B0A RID: 19210 RVA: 0x001D4811 File Offset: 0x001D2A11
	public void ChallengeCompleted(ChallengeClass challenge, bool isRedeemed)
	{
		if (this.ChallengeComplete != null)
		{
			this.ChallengeComplete(challenge, isRedeemed);
		}
	}

	// Token: 0x1400006E RID: 110
	// (add) Token: 0x06004B0B RID: 19211 RVA: 0x001D4828 File Offset: 0x001D2A28
	// (remove) Token: 0x06004B0C RID: 19212 RVA: 0x001D4860 File Offset: 0x001D2A60
	public event QuestEvent_TwitchEvent TwitchEventReceive;

	// Token: 0x06004B0D RID: 19213 RVA: 0x001D4895 File Offset: 0x001D2A95
	public void TwitchEventReceived(TwitchObjectiveTypes actionType, string param)
	{
		if (this.TwitchEventReceive != null)
		{
			this.TwitchEventReceive(actionType, param);
		}
	}

	// Token: 0x1400006F RID: 111
	// (add) Token: 0x06004B0E RID: 19214 RVA: 0x001D48AC File Offset: 0x001D2AAC
	// (remove) Token: 0x06004B0F RID: 19215 RVA: 0x001D48E4 File Offset: 0x001D2AE4
	public event QuestEvent_QuestCompleteEvent QuestComplete;

	// Token: 0x06004B10 RID: 19216 RVA: 0x001D4919 File Offset: 0x001D2B19
	public void QuestCompleted(FastTags<TagGroup.Global> questTags, QuestClass questClass)
	{
		if (this.QuestComplete != null)
		{
			this.QuestComplete(questTags, questClass);
		}
	}

	// Token: 0x14000070 RID: 112
	// (add) Token: 0x06004B11 RID: 19217 RVA: 0x001D4930 File Offset: 0x001D2B30
	// (remove) Token: 0x06004B12 RID: 19218 RVA: 0x001D4968 File Offset: 0x001D2B68
	public event QuestEvent_ChallengeAwardCredit ChallengeAwardCredit;

	// Token: 0x06004B13 RID: 19219 RVA: 0x001D499D File Offset: 0x001D2B9D
	public void ChallengeAwardCredited(string challengeStat, int creditAmount)
	{
		if (this.ChallengeAwardCredit != null)
		{
			this.ChallengeAwardCredit(challengeStat, creditAmount);
		}
	}

	// Token: 0x14000071 RID: 113
	// (add) Token: 0x06004B14 RID: 19220 RVA: 0x001D49B4 File Offset: 0x001D2BB4
	// (remove) Token: 0x06004B15 RID: 19221 RVA: 0x001D49EC File Offset: 0x001D2BEC
	public event QuestEvent_ChallengeAwardCredit QuestAwardCredit;

	// Token: 0x06004B16 RID: 19222 RVA: 0x001D4A21 File Offset: 0x001D2C21
	public void QuestAwardCredited(string stat, int creditAmount)
	{
		if (this.QuestAwardCredit != null)
		{
			this.QuestAwardCredit(stat, creditAmount);
		}
	}

	// Token: 0x14000072 RID: 114
	// (add) Token: 0x06004B17 RID: 19223 RVA: 0x001D4A38 File Offset: 0x001D2C38
	// (remove) Token: 0x06004B18 RID: 19224 RVA: 0x001D4A70 File Offset: 0x001D2C70
	public event QuestEvent_BiomeEvent BiomeEnter;

	// Token: 0x06004B19 RID: 19225 RVA: 0x001D4AA5 File Offset: 0x001D2CA5
	public void BiomeEntered(BiomeDefinition biomeDef)
	{
		if (this.BiomeEnter != null)
		{
			this.BiomeEnter(biomeDef);
		}
	}

	// Token: 0x14000073 RID: 115
	// (add) Token: 0x06004B1A RID: 19226 RVA: 0x001D4ABC File Offset: 0x001D2CBC
	// (remove) Token: 0x06004B1B RID: 19227 RVA: 0x001D4AF4 File Offset: 0x001D2CF4
	public event QuestEvent_ItemValueActionEvent UseItem;

	// Token: 0x06004B1C RID: 19228 RVA: 0x001D4B29 File Offset: 0x001D2D29
	public void UsedItem(ItemValue newValue)
	{
		if (this.UseItem != null)
		{
			this.UseItem(newValue);
		}
	}

	// Token: 0x14000074 RID: 116
	// (add) Token: 0x06004B1D RID: 19229 RVA: 0x001D4B40 File Offset: 0x001D2D40
	// (remove) Token: 0x06004B1E RID: 19230 RVA: 0x001D4B78 File Offset: 0x001D2D78
	public event QuestEvent_FloatEvent TimeSurvive;

	// Token: 0x06004B1F RID: 19231 RVA: 0x001D4BAD File Offset: 0x001D2DAD
	public void TimeSurvived(float time)
	{
		if (this.TimeSurvive != null)
		{
			this.TimeSurvive(time);
		}
	}

	// Token: 0x14000075 RID: 117
	// (add) Token: 0x06004B20 RID: 19232 RVA: 0x001D4BC4 File Offset: 0x001D2DC4
	// (remove) Token: 0x06004B21 RID: 19233 RVA: 0x001D4BFC File Offset: 0x001D2DFC
	public event QuestEvent_Event BloodMoonSurvive;

	// Token: 0x06004B22 RID: 19234 RVA: 0x001D4C31 File Offset: 0x001D2E31
	public void BloodMoonSurvived()
	{
		if (this.BloodMoonSurvive != null)
		{
			this.BloodMoonSurvive();
		}
	}

	// Token: 0x06004B23 RID: 19235 RVA: 0x001D4C46 File Offset: 0x001D2E46
	public void ForceUpdate()
	{
		this.Update();
	}

	// Token: 0x06004B24 RID: 19236 RVA: 0x001D4C50 File Offset: 0x001D2E50
	public void Update()
	{
		ObjectiveRallyPoint.SetupFlags(this.objectivesToUpdate);
		float deltaTime = Time.deltaTime;
		for (int i = 0; i < this.objectivesToUpdate.Count; i++)
		{
			this.objectivesToUpdate[i].HandleUpdate(deltaTime);
		}
		for (int j = 0; j < this.challengeObjectivesToUpdate.Count; j++)
		{
			this.challengeObjectivesToUpdate[j].HandleUpdate(deltaTime);
		}
		for (int k = this.questTrackersToUpdate.Count - 1; k >= 0; k--)
		{
			if (!this.questTrackersToUpdate[k].Update(deltaTime))
			{
				this.questTrackersToUpdate.RemoveAt(k);
			}
		}
		if (this.challengeTrackerToUpdate != null && !this.challengeTrackerToUpdate.Update(deltaTime))
		{
			this.challengeTrackerToUpdate = null;
		}
		foreach (KeyValuePair<Vector3, SleeperEventData> keyValuePair in this.SleeperVolumeUpdateDictionary)
		{
			if (keyValuePair.Value.Update())
			{
				this.removeSleeperDataList.Add(keyValuePair.Value.position);
			}
		}
		for (int l = 0; l < this.removeSleeperDataList.Count; l++)
		{
			this.SleeperVolumeUpdateDictionary.Remove(this.removeSleeperDataList[l]);
		}
		this.removeSleeperDataList.Clear();
	}

	// Token: 0x06004B25 RID: 19237 RVA: 0x001D4DB8 File Offset: 0x001D2FB8
	public void HandlePlayerDisconnect(EntityPlayer player)
	{
		for (int i = 0; i < player.QuestJournal.quests.Count; i++)
		{
			Quest quest = player.QuestJournal.quests[i];
			if (quest.CurrentState == Quest.QuestState.InProgress)
			{
				quest.HandleUnlockPOI(player);
				this.FinishTreasureQuest(quest.QuestCode, player);
			}
		}
	}

	// Token: 0x06004B26 RID: 19238 RVA: 0x001D4E10 File Offset: 0x001D3010
	public void HandleAllPlayersDisconnect()
	{
		foreach (int num in this.TreasureQuestDictionary.Keys)
		{
			this.TreasureQuestDictionary[num].Remove();
		}
		this.TreasureQuestDictionary.Clear();
	}

	// Token: 0x06004B27 RID: 19239 RVA: 0x001D4E80 File Offset: 0x001D3080
	[PublicizedFrom(EAccessModifier.Internal)]
	public void AddTraderResetQuestsForPlayer(int playerID, int traderID)
	{
		if (!this.ForceResetQuestTrader.ContainsKey(playerID))
		{
			this.ForceResetQuestTrader.Add(playerID, traderID);
			return;
		}
		this.ForceResetQuestTrader[playerID] = traderID;
	}

	// Token: 0x06004B28 RID: 19240 RVA: 0x001D4EAB File Offset: 0x001D30AB
	public void ClearTraderResetQuestsForPlayer(int playerID)
	{
		if (this.ForceResetQuestTrader.ContainsKey(playerID))
		{
			this.ForceResetQuestTrader.Remove(playerID);
		}
	}

	// Token: 0x06004B29 RID: 19241 RVA: 0x001D4EC8 File Offset: 0x001D30C8
	[PublicizedFrom(EAccessModifier.Private)]
	public bool CheckResetQuestTrader(int playerEntityID, int npcEntityID)
	{
		if (!this.ForceResetQuestTrader.ContainsKey(playerEntityID))
		{
			return false;
		}
		Log.Out(string.Format("CheckResetQuestTrader {0}", this.ForceResetQuestTrader[playerEntityID] == npcEntityID));
		return this.ForceResetQuestTrader[playerEntityID] == npcEntityID;
	}

	// Token: 0x06004B2A RID: 19242 RVA: 0x001D4F17 File Offset: 0x001D3117
	public void AddObjectiveToBeUpdated(BaseObjective obj)
	{
		if (!this.objectivesToUpdate.Contains(obj))
		{
			this.objectivesToUpdate.Add(obj);
		}
	}

	// Token: 0x06004B2B RID: 19243 RVA: 0x001D4F33 File Offset: 0x001D3133
	public void RemoveObjectiveToBeUpdated(BaseObjective obj)
	{
		if (this.objectivesToUpdate.Contains(obj))
		{
			this.objectivesToUpdate.Remove(obj);
		}
	}

	// Token: 0x06004B2C RID: 19244 RVA: 0x001D4F50 File Offset: 0x001D3150
	public void AddObjectiveToBeUpdated(BaseChallengeObjective obj)
	{
		if (!this.challengeObjectivesToUpdate.Contains(obj))
		{
			this.challengeObjectivesToUpdate.Add(obj);
		}
	}

	// Token: 0x06004B2D RID: 19245 RVA: 0x001D4F6C File Offset: 0x001D316C
	public void RemoveObjectiveToBeUpdated(BaseChallengeObjective obj)
	{
		if (this.challengeObjectivesToUpdate.Contains(obj))
		{
			this.challengeObjectivesToUpdate.Remove(obj);
		}
	}

	// Token: 0x06004B2E RID: 19246 RVA: 0x001D4F89 File Offset: 0x001D3189
	public void AddTrackerToBeUpdated(TrackingHandler track)
	{
		if (!this.questTrackersToUpdate.Contains(track))
		{
			this.questTrackersToUpdate.Add(track);
		}
	}

	// Token: 0x06004B2F RID: 19247 RVA: 0x001D4FA5 File Offset: 0x001D31A5
	public void RemoveTrackerToBeUpdated(TrackingHandler track)
	{
		if (this.questTrackersToUpdate.Contains(track))
		{
			this.questTrackersToUpdate.Remove(track);
		}
	}

	// Token: 0x06004B30 RID: 19248 RVA: 0x001D4FC2 File Offset: 0x001D31C2
	public void AddTrackerToBeUpdated(ChallengeTrackingHandler track)
	{
		this.challengeTrackerToUpdate = track;
	}

	// Token: 0x06004B31 RID: 19249 RVA: 0x001D4FCB File Offset: 0x001D31CB
	public void RemoveTrackerToBeUpdated(ChallengeTrackingHandler track)
	{
		this.challengeTrackerToUpdate = null;
	}

	// Token: 0x14000076 RID: 118
	// (add) Token: 0x06004B32 RID: 19250 RVA: 0x001D4FD4 File Offset: 0x001D31D4
	// (remove) Token: 0x06004B33 RID: 19251 RVA: 0x001D500C File Offset: 0x001D320C
	public event QuestEvent_SleeperVolumePositionChanged SleeperVolumePositionAdd;

	// Token: 0x14000077 RID: 119
	// (add) Token: 0x06004B34 RID: 19252 RVA: 0x001D5044 File Offset: 0x001D3244
	// (remove) Token: 0x06004B35 RID: 19253 RVA: 0x001D507C File Offset: 0x001D327C
	public event QuestEvent_SleeperVolumePositionChanged SleeperVolumePositionRemove;

	// Token: 0x06004B36 RID: 19254 RVA: 0x001D50B1 File Offset: 0x001D32B1
	public void SleeperVolumePositionAdded(Vector3 pos)
	{
		if (this.SleeperVolumePositionAdd != null)
		{
			this.SleeperVolumePositionAdd(pos);
		}
	}

	// Token: 0x06004B37 RID: 19255 RVA: 0x001D50C7 File Offset: 0x001D32C7
	public void SleeperVolumePositionRemoved(Vector3 pos)
	{
		if (this.SleeperVolumePositionRemove != null)
		{
			this.SleeperVolumePositionRemove(pos);
		}
	}

	// Token: 0x06004B38 RID: 19256 RVA: 0x001D50DD File Offset: 0x001D32DD
	public void AddSleeperVolumeLocation(Vector3 newLocation)
	{
		this.SleeperVolumeLocationList.Add(newLocation);
	}

	// Token: 0x06004B39 RID: 19257 RVA: 0x001D50EC File Offset: 0x001D32EC
	public void SubscribeToUpdateEvent(int entityID, Vector3 prefabPos)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			if (!this.SleeperVolumeUpdateDictionary.ContainsKey(prefabPos))
			{
				SleeperEventData sleeperEventData = new SleeperEventData();
				sleeperEventData.SetupData(prefabPos);
				this.SleeperVolumeUpdateDictionary.Add(prefabPos, sleeperEventData);
			}
			SleeperEventData sleeperEventData2 = this.SleeperVolumeUpdateDictionary[prefabPos];
			this.removeSleeperDataList.Remove(prefabPos);
			if (!sleeperEventData2.EntityList.Contains(entityID))
			{
				sleeperEventData2.EntityList.Add(entityID);
				return;
			}
		}
		else
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageQuestEvent>().Setup(NetPackageQuestEvent.QuestEventTypes.ClearSleeper, entityID, prefabPos, true), false);
		}
	}

	// Token: 0x06004B3A RID: 19258 RVA: 0x001D517C File Offset: 0x001D337C
	public void UnSubscribeToUpdateEvent(int entityID, Vector3 prefabPos)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			if (!this.SleeperVolumeUpdateDictionary.ContainsKey(prefabPos))
			{
				return;
			}
			SleeperEventData sleeperEventData = this.SleeperVolumeUpdateDictionary[prefabPos];
			if (!sleeperEventData.EntityList.Contains(entityID))
			{
				return;
			}
			sleeperEventData.EntityList.Remove(entityID);
			if (sleeperEventData.EntityList.Count == 0)
			{
				this.removeSleeperDataList.Add(prefabPos);
			}
			using (List<SleeperVolume>.Enumerator enumerator = sleeperEventData.SleeperVolumes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SleeperVolume sleeperVolume = enumerator.Current;
					QuestEventManager.Current.SleeperVolumePositionRemoved(sleeperVolume.Center);
				}
				return;
			}
		}
		SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageQuestEvent>().Setup(NetPackageQuestEvent.QuestEventTypes.ClearSleeper, entityID, prefabPos, false), false);
	}

	// Token: 0x06004B3B RID: 19259 RVA: 0x001D5254 File Offset: 0x001D3454
	public IEnumerator QuestLockPOI(int entityID, QuestClass questClass, Vector3 prefabPos, FastTags<TagGroup.Global> questTags, int[] sharedWithList)
	{
		List<PrefabInstance> prefabsFromWorldPosInside = GameManager.Instance.GetDynamicPrefabDecorator().GetPrefabsFromWorldPosInside(prefabPos, questTags);
		for (int i = 0; i < prefabsFromWorldPosInside.Count; i++)
		{
			PrefabInstance prefabInstance = prefabsFromWorldPosInside[i];
			if (prefabInstance.prefab.GetQuestTag(questTags) && (prefabInstance.lockInstance == null || prefabInstance.lockInstance.CheckQuestLock()))
			{
				prefabInstance.lockInstance = new QuestLockInstance(entityID);
				if (sharedWithList != null)
				{
					prefabInstance.lockInstance.AddQuesters(sharedWithList);
				}
			}
		}
		yield return GameManager.Instance.World.ResetPOIS(prefabsFromWorldPosInside, questTags, entityID, sharedWithList, questClass);
		yield return null;
		if (GameManager.Instance.World.GetPrimaryPlayerId() != entityID)
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageQuestEvent>().Setup(NetPackageQuestEvent.QuestEventTypes.POILocked, entityID), false, entityID, -1, -1, null, 192, false);
		}
		yield break;
	}

	// Token: 0x06004B3C RID: 19260 RVA: 0x001D5284 File Offset: 0x001D3484
	public void QuestUnlockPOI(int entityID, Vector3 prefabPos)
	{
		PrefabInstance prefabFromWorldPos = GameManager.Instance.GetDynamicPrefabDecorator().GetPrefabFromWorldPos((int)prefabPos.x, (int)prefabPos.z);
		if (prefabFromWorldPos.lockInstance != null)
		{
			prefabFromWorldPos.lockInstance.RemoveQuester(entityID);
		}
	}

	// Token: 0x06004B3D RID: 19261 RVA: 0x001D52C4 File Offset: 0x001D34C4
	public QuestEventManager.POILockoutReasonTypes CheckForPOILockouts(int entityId, Vector2 prefabPos, out ulong extraData)
	{
		World world = GameManager.Instance.World;
		PrefabInstance prefabFromWorldPos = GameManager.Instance.GetDynamicPrefabDecorator().GetPrefabFromWorldPos((int)prefabPos.x, (int)prefabPos.y);
		Rect rect = new Rect((float)prefabFromWorldPos.boundingBoxPosition.x, (float)prefabFromWorldPos.boundingBoxPosition.z, (float)prefabFromWorldPos.boundingBoxSize.x, (float)prefabFromWorldPos.boundingBoxSize.z);
		if (prefabFromWorldPos.lockInstance != null && prefabFromWorldPos.lockInstance.CheckQuestLock())
		{
			prefabFromWorldPos.lockInstance = null;
		}
		if (prefabFromWorldPos.lockInstance != null)
		{
			extraData = prefabFromWorldPos.lockInstance.LockedOutUntil;
			return QuestEventManager.POILockoutReasonTypes.QuestLock;
		}
		extraData = 0UL;
		EntityPlayer entityPlayer = (EntityPlayer)world.GetEntity(entityId);
		if (entityPlayer != null)
		{
			for (int i = 0; i < world.Players.list.Count; i++)
			{
				Vector3 position = world.Players.list[i].GetPosition();
				EntityPlayer entityPlayer2 = world.Players.list[i];
				if (entityPlayer != entityPlayer2 && (!entityPlayer.IsInParty() || !entityPlayer.Party.MemberList.Contains(entityPlayer2)) && rect.Contains(new Vector2(position.x, position.z)))
				{
					return QuestEventManager.POILockoutReasonTypes.PlayerInside;
				}
			}
		}
		GameUtils.EPlayerHomeType eplayerHomeType = prefabFromWorldPos.CheckForAnyPlayerHome(world);
		if (eplayerHomeType == GameUtils.EPlayerHomeType.Landclaim)
		{
			return QuestEventManager.POILockoutReasonTypes.LandClaim;
		}
		if (eplayerHomeType == GameUtils.EPlayerHomeType.Bedroll)
		{
			return QuestEventManager.POILockoutReasonTypes.Bedroll;
		}
		return QuestEventManager.POILockoutReasonTypes.None;
	}

	// Token: 0x06004B3E RID: 19262 RVA: 0x001D542C File Offset: 0x001D362C
	public void SetupRepairForMP(List<Vector3i> repairBlockList, List<bool> repairStates, World _world, Vector3 prefabPos)
	{
		PrefabInstance prefabFromWorldPos = GameManager.Instance.GetDynamicPrefabDecorator().GetPrefabFromWorldPos((int)prefabPos.x, (int)prefabPos.z);
		Vector3i vector3i = new Vector3i(prefabPos);
		Vector3i size = prefabFromWorldPos.prefab.size;
		int num = World.toChunkXZ(vector3i.x - 1);
		int num2 = World.toChunkXZ(vector3i.x + size.x + 1);
		int num3 = World.toChunkXZ(vector3i.z - 1);
		int num4 = World.toChunkXZ(vector3i.z + size.z + 1);
		repairBlockList.Clear();
		repairStates.Clear();
		Rect rect = new Rect((float)vector3i.x, (float)vector3i.z, (float)size.x, (float)size.z);
		for (int i = num; i <= num2; i++)
		{
			for (int j = num3; j <= num4; j++)
			{
				Chunk chunk = _world.GetChunkSync(i, j) as Chunk;
				if (chunk != null)
				{
					List<Vector3i> list = chunk.IndexedBlocks[Constants.cQuestRestorePowerIndexName];
					if (list != null)
					{
						for (int k = 0; k < list.Count; k++)
						{
							BlockValue block = chunk.GetBlock(list[k]);
							if (!block.ischild)
							{
								Vector3i vector3i2 = chunk.ToWorldPos(list[k]);
								if (rect.Contains(new Vector2((float)vector3i2.x, (float)vector3i2.z)))
								{
									repairStates.Add(!block.Block.UpgradeBlock.isair);
									repairBlockList.Add(vector3i2);
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06004B3F RID: 19263 RVA: 0x001D55C4 File Offset: 0x001D37C4
	public void SetupActivateForMP(int entityID, int questCode, string completeEvent, List<Vector3i> activateBlockList, World _world, Vector3 prefabPos, string indexName, int[] sharedWithList)
	{
		PrefabInstance prefabFromWorldPos = GameManager.Instance.GetDynamicPrefabDecorator().GetPrefabFromWorldPos((int)prefabPos.x, (int)prefabPos.z);
		Vector3i vector3i = new Vector3i(prefabPos);
		Vector3i size = prefabFromWorldPos.prefab.size;
		EntityPlayer entityPlayer = _world.GetEntity(entityID) as EntityPlayer;
		int num = World.toChunkXZ(vector3i.x - 1);
		int num2 = World.toChunkXZ(vector3i.x + size.x + 1);
		int num3 = World.toChunkXZ(vector3i.z - 1);
		int num4 = World.toChunkXZ(vector3i.z + size.z + 1);
		activateBlockList.Clear();
		Rect rect = new Rect((float)vector3i.x, (float)vector3i.z, (float)size.x, (float)size.z);
		new BlockChangeInfo();
		List<BlockChangeInfo> list = new List<BlockChangeInfo>();
		for (int i = num; i <= num2; i++)
		{
			for (int j = num3; j <= num4; j++)
			{
				Chunk chunk = _world.GetChunkSync(i, j) as Chunk;
				if (chunk != null)
				{
					List<Vector3i> list2 = chunk.IndexedBlocks[indexName];
					if (list2 != null)
					{
						for (int k = 0; k < list2.Count; k++)
						{
							BlockValue block = chunk.GetBlock(list2[k]);
							if (!block.ischild)
							{
								Vector3i vector3i2 = chunk.ToWorldPos(list2[k]);
								if (rect.Contains(new Vector2((float)vector3i2.x, (float)vector3i2.z)))
								{
									activateBlockList.Add(vector3i2);
									if (block.Block is BlockQuestActivate)
									{
										(block.Block as BlockQuestActivate).SetupForQuest(_world, chunk, vector3i2, block, list);
									}
								}
							}
						}
					}
				}
			}
		}
		if (entityPlayer is EntityPlayerLocal)
		{
			entityPlayer.QuestJournal.HandleRestorePowerReceived(prefabPos, activateBlockList);
		}
		else
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageQuestEvent>().Setup(NetPackageQuestEvent.QuestEventTypes.SetupRestorePower, entityPlayer.entityId, questCode, completeEvent, prefabPos, activateBlockList), false, entityPlayer.entityId, -1, -1, null, 192, false);
		}
		QuestEventManager.Current.AddRestorePowerQuest(questCode, entityID, new Vector3i(prefabPos), completeEvent);
		if (entityPlayer.IsInParty() && sharedWithList != null)
		{
			Party party = entityPlayer.Party;
			for (int l = 0; l < sharedWithList.Length; l++)
			{
				EntityPlayer entityPlayer2 = _world.GetEntity(sharedWithList[l]) as EntityPlayer;
				if (entityPlayer2 is EntityPlayerLocal)
				{
					entityPlayer2.QuestJournal.HandleRestorePowerReceived(prefabPos, activateBlockList);
				}
				else
				{
					SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageQuestEvent>().Setup(NetPackageQuestEvent.QuestEventTypes.SetupRestorePower, entityPlayer2.entityId, questCode, completeEvent, prefabPos, activateBlockList), false, entityPlayer2.entityId, -1, -1, null, 192, false);
				}
				QuestEventManager.Current.AddRestorePowerQuest(questCode, sharedWithList[l], new Vector3i(prefabPos), completeEvent);
			}
		}
		if (list.Count > 0)
		{
			GameManager.Instance.StartCoroutine(this.UpdateBlocks(list));
		}
		GameEventManager.Current.HandleAction("quest_poi_lights_off", null, entityPlayer, false, vector3i, "", "", false, true, "", null, null);
	}

	// Token: 0x06004B40 RID: 19264 RVA: 0x001D58EC File Offset: 0x001D3AEC
	[PublicizedFrom(EAccessModifier.Protected)]
	public IEnumerator UpdateBlocks(List<BlockChangeInfo> blockChanges)
	{
		yield return new WaitForSeconds(1f);
		if (GameManager.Instance != null && GameManager.Instance.World != null)
		{
			GameManager.Instance.World.SetBlocksRPC(blockChanges);
		}
		yield break;
	}

	// Token: 0x06004B41 RID: 19265 RVA: 0x001D58FC File Offset: 0x001D3AFC
	public void SetupFetchForMP(int entityID, Vector3 prefabPos, ObjectiveFetchFromContainer.FetchModeTypes fetchMode, int[] sharedWithList)
	{
		PrefabInstance prefabFromWorldPos = GameManager.Instance.GetDynamicPrefabDecorator().GetPrefabFromWorldPos((int)prefabPos.x, (int)prefabPos.z);
		this.HandleContainerPositions(GameManager.Instance.World, entityID, new Vector3i(prefabPos), prefabFromWorldPos.prefab.size, fetchMode, sharedWithList);
	}

	// Token: 0x06004B42 RID: 19266 RVA: 0x001D594C File Offset: 0x001D3B4C
	public void HandleContainerPositions(World _world, int _entityID, Vector3i _prefabPosition, Vector3i _prefabSize, ObjectiveFetchFromContainer.FetchModeTypes fetchMode, int[] sharedWithList)
	{
		int num = World.toChunkXZ(_prefabPosition.x - 1);
		int num2 = World.toChunkXZ(_prefabPosition.x + _prefabSize.x + 1);
		int num3 = World.toChunkXZ(_prefabPosition.z - 1);
		int num4 = World.toChunkXZ(_prefabPosition.z + _prefabSize.z + 1);
		List<Vector3i> list = new List<Vector3i>();
		Rect rect = new Rect((float)_prefabPosition.x, (float)_prefabPosition.z, (float)_prefabSize.x, (float)_prefabSize.z);
		for (int i = num; i <= num2; i++)
		{
			for (int j = num3; j <= num4; j++)
			{
				Chunk chunk = _world.GetChunkSync(i, j) as Chunk;
				if (chunk != null)
				{
					List<Vector3i> list2 = chunk.IndexedBlocks[Constants.cQuestLootFetchContainerIndexName];
					if (list2 != null)
					{
						for (int k = 0; k < list2.Count; k++)
						{
							if (!chunk.GetBlock(list2[k]).ischild)
							{
								Vector3i vector3i = chunk.ToWorldPos(list2[k]);
								if (rect.Contains(new Vector2((float)vector3i.x, (float)vector3i.z)))
								{
									list.Add(vector3i);
								}
							}
						}
					}
				}
			}
		}
		if (list.Count == 0)
		{
			Log.Error("Valid container not found for fetch loot.");
			return;
		}
		List<int> list3 = new List<int>();
		EntityPlayer entityPlayer = _world.GetEntity(_entityID) as EntityPlayer;
		Quest.PositionDataTypes positionDataTypes = ((fetchMode == ObjectiveFetchFromContainer.FetchModeTypes.Standard) ? Quest.PositionDataTypes.FetchContainer : Quest.PositionDataTypes.HiddenCache);
		int num5 = _world.GetGameRandom().RandomRange(list.Count);
		if (entityPlayer is EntityPlayerLocal)
		{
			entityPlayer.QuestJournal.SetActivePositionData(positionDataTypes, list[num5]);
		}
		else
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageQuestEvent>().Setup(NetPackageQuestEvent.QuestEventTypes.SetupFetch, _entityID, list[num5].ToVector3(), fetchMode), false, -1, -1, -1, null, 192, false);
		}
		list3.Add(num5);
		if (entityPlayer.IsInParty() && sharedWithList != null)
		{
			Party party = entityPlayer.Party;
			for (int l = 0; l < sharedWithList.Length; l++)
			{
				entityPlayer = _world.GetEntity(sharedWithList[l]) as EntityPlayer;
				num5 = _world.GetGameRandom().RandomRange(list.Count);
				if (entityPlayer is EntityPlayerLocal)
				{
					entityPlayer.QuestJournal.SetActivePositionData(positionDataTypes, list[num5]);
				}
				else
				{
					SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(NetPackageManager.GetPackage<NetPackageQuestEvent>().Setup(NetPackageQuestEvent.QuestEventTypes.SetupFetch, entityPlayer.entityId, list[num5].ToVector3(), fetchMode), false, -1, -1, -1, null, 192, false);
				}
				if (!list3.Contains(num5))
				{
					list3.Add(num5);
				}
			}
		}
		List<BlockChangeInfo> list4 = new List<BlockChangeInfo>();
		GameRandom gameRandom = GameManager.Instance.World.GetGameRandom();
		for (int m = 0; m < list.Count; m++)
		{
			if (!list3.Contains(m))
			{
				Chunk chunk2 = (Chunk)_world.GetChunkFromWorldPos(list[m]);
				BlockValue blockValue = BlockPlaceholderMap.Instance.Replace(Block.GetBlockValue("cntQuestRandomLootHelper", false), gameRandom, chunk2, list[m].x, 0, list[m].z, FastTags<TagGroup.Global>.none, false, true);
				list4.Add(new BlockChangeInfo(list[m], blockValue));
			}
		}
		if (list4.Count > 0)
		{
			GameManager.Instance.StartCoroutine(this.UpdateBlocks(list4));
		}
	}

	// Token: 0x06004B43 RID: 19267 RVA: 0x001D5CD4 File Offset: 0x001D3ED4
	public void Cleanup()
	{
		this.BlockPickup = null;
		this.BlockPlace = null;
		this.BlockUpgrade = null;
		this.AddItem = null;
		this.AssembleItem = null;
		this.CraftItem = null;
		this.ExchangeFromItem = null;
		this.ScrapItem = null;
		this.RepairItem = null;
		this.SkillPointSpent = null;
		this.WearItem = null;
		this.WindowChanged = null;
		this.ContainerOpened = null;
		this.EntityKill = null;
		this.HarvestItem = null;
		this.SellItems = null;
		this.BuyItems = null;
		this.ExplosionDetected = null;
		this.ChallengeComplete = null;
		this.BiomeEnter = null;
		this.UseItem = null;
		this.TimeSurvive = null;
		this.BloodMoonSurvive = null;
		this.objectivesToUpdate = null;
		this.npcQuestData.Clear();
		this.npcQuestData = null;
		this.questTierRewards.Clear();
		this.questTierRewards = null;
		QuestEventManager.instance = null;
	}

	// Token: 0x06004B44 RID: 19268 RVA: 0x001D5DB4 File Offset: 0x001D3FB4
	public void SetupQuestList(EntityTrader npc, int playerEntityID, List<Quest> questList)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsClient)
		{
			return;
		}
		if (!this.npcQuestData.ContainsKey(npc.entityId))
		{
			this.npcQuestData.Add(npc.entityId, new NPCQuestData());
		}
		if (!this.npcQuestData[npc.entityId].PlayerQuestList.ContainsKey(playerEntityID))
		{
			this.npcQuestData[npc.entityId].PlayerQuestList.Add(playerEntityID, new NPCQuestData.PlayerQuestData(questList));
		}
		else
		{
			this.npcQuestData[npc.entityId].PlayerQuestList[playerEntityID].QuestList = questList;
		}
		if (!(GameManager.Instance.World.GetEntity(playerEntityID) is EntityPlayerLocal))
		{
			NetPackageNPCQuestList.SendQuestPacketsToPlayer(npc, playerEntityID);
		}
	}

	// Token: 0x06004B45 RID: 19269 RVA: 0x001D5E7C File Offset: 0x001D407C
	public List<Quest> GetQuestList(World world, int npcEntityID, int playerEntityID)
	{
		if (this.npcQuestData.ContainsKey(npcEntityID))
		{
			NPCQuestData npcquestData = this.npcQuestData[npcEntityID];
			if (npcquestData.PlayerQuestList.ContainsKey(playerEntityID))
			{
				NPCQuestData.PlayerQuestData playerQuestData = npcquestData.PlayerQuestList[playerEntityID];
				if (QuestEventManager.Current.CheckResetQuestTrader(playerEntityID, npcEntityID))
				{
					playerQuestData.QuestList.Clear();
					playerQuestData.QuestList = null;
					QuestEventManager.Current.ClearTraderResetQuestsForPlayer(playerEntityID);
				}
				else if ((int)(world.GetWorldTime() - playerQuestData.LastUpdate) > 24000)
				{
					playerQuestData.QuestList.Clear();
					playerQuestData.QuestList = null;
				}
				return playerQuestData.QuestList;
			}
		}
		return null;
	}

	// Token: 0x06004B46 RID: 19270 RVA: 0x001D5F1E File Offset: 0x001D411E
	public void ClearQuestList(int npcEntityID)
	{
		if (this.npcQuestData.ContainsKey(npcEntityID))
		{
			this.npcQuestData[npcEntityID].PlayerQuestList.Clear();
		}
	}

	// Token: 0x06004B47 RID: 19271 RVA: 0x001D5F44 File Offset: 0x001D4144
	public void ClearQuestListForPlayer(int npcEntityID, int playerID)
	{
		if (this.npcQuestData.ContainsKey(npcEntityID))
		{
			NPCQuestData npcquestData = this.npcQuestData[npcEntityID];
			if (npcquestData.PlayerQuestList.ContainsKey(playerID))
			{
				npcquestData.PlayerQuestList.Remove(playerID);
			}
		}
	}

	// Token: 0x06004B48 RID: 19272 RVA: 0x001D5F87 File Offset: 0x001D4187
	public void AddQuestTierReward(QuestTierReward reward)
	{
		if (this.questTierRewards == null)
		{
			this.questTierRewards = new List<QuestTierReward>();
		}
		this.questTierRewards.Add(reward);
	}

	// Token: 0x06004B49 RID: 19273 RVA: 0x001D5FA8 File Offset: 0x001D41A8
	public void HandleNewCompletedQuest(EntityPlayer player, byte questFaction, int completedQuestTier, bool addsToTierComplete)
	{
		if (addsToTierComplete)
		{
			int currentFactionTier = player.QuestJournal.GetCurrentFactionTier(questFaction, 0, true);
			int currentFactionTier2 = player.QuestJournal.GetCurrentFactionTier(questFaction, completedQuestTier, true);
			if (currentFactionTier != currentFactionTier2)
			{
				for (int i = 0; i < this.questTierRewards.Count; i++)
				{
					if (this.questTierRewards[i].Tier == currentFactionTier2)
					{
						this.questTierRewards[i].GiveRewards(player);
					}
				}
			}
		}
	}

	// Token: 0x06004B4A RID: 19274 RVA: 0x001D6018 File Offset: 0x001D4218
	public void HandleRallyMarkerActivate(EntityPlayerLocal _player, Vector3i blockPos, BlockValue blockValue)
	{
		Quest quest = _player.QuestJournal.HasQuestAtRallyPosition(blockPos.ToVector3(), true);
		if (quest != null)
		{
			Action action = delegate
			{
				QuestEventManager.Current.BlockActivated(blockValue.Block.GetBlockName(), blockPos);
			};
			if (_player.IsInParty())
			{
				List<EntityPlayer> sharedWithListNotInRange = quest.GetSharedWithListNotInRange();
				if (sharedWithListNotInRange != null && sharedWithListNotInRange.Count > 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					for (int i = 0; i < sharedWithListNotInRange.Count; i++)
					{
						stringBuilder.Append(sharedWithListNotInRange[i].PlayerDisplayName);
						if (i < sharedWithListNotInRange.Count - 1)
						{
							stringBuilder.Append(", ");
						}
					}
					XUiC_MessageBoxWindowGroup.ShowOkCancel(_player.PlayerUI.xui, "Rally Activate", string.Format(Localization.Get("xuiQuestRallyOutOfRange", false, null), stringBuilder.ToString().Trim(',')), "", action, null, false, true, false);
					return;
				}
				action();
				return;
			}
			else
			{
				action();
			}
		}
	}

	// Token: 0x06004B4B RID: 19275 RVA: 0x001D6120 File Offset: 0x001D4320
	public void AddTreasureQuest(int _questCode, int _entityID, int _blocksPerReduction, Vector3i _position, Vector3 _treasureOffset)
	{
		if (!this.TreasureQuestDictionary.ContainsKey(_questCode))
		{
			TreasureQuestData treasureQuestData = new TreasureQuestData(_questCode, _entityID, _blocksPerReduction, _position, _treasureOffset);
			this.TreasureQuestDictionary.Add(_questCode, treasureQuestData);
		}
	}

	// Token: 0x06004B4C RID: 19276 RVA: 0x001D6155 File Offset: 0x001D4355
	public void SetTreasureContainerPosition(int _questCode, Vector3i _updatedPosition)
	{
		if (this.TreasureQuestDictionary.ContainsKey(_questCode))
		{
			this.TreasureQuestDictionary[_questCode].UpdatePosition(_updatedPosition);
		}
	}

	// Token: 0x06004B4D RID: 19277 RVA: 0x001D6178 File Offset: 0x001D4378
	public bool GetTreasureContainerPosition(int _questCode, float _distance, int _offset, float _treasureRadius, Vector3 _startPosition, int _entityID, bool _useNearby, int _currentBlocksPerReduction, out int _blocksPerReduction, out Vector3i _position, out Vector3 _treasureOffset)
	{
		_position = Vector3i.zero;
		_treasureOffset = Vector3.zero;
		if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageQuestTreasurePoint>().Setup(_questCode, _distance, _offset, _treasureRadius, _startPosition, _entityID, _useNearby, _currentBlocksPerReduction), false);
			_position = Vector3i.zero;
			_treasureOffset = Vector3.zero;
			_blocksPerReduction = _currentBlocksPerReduction;
			return true;
		}
		if (this.TreasureQuestDictionary.ContainsKey(_questCode))
		{
			_position = this.TreasureQuestDictionary[_questCode].Position;
			_treasureOffset = this.TreasureQuestDictionary[_questCode].TreasureOffset;
			this.TreasureQuestDictionary[_questCode].AddSharedQuester(_entityID, _currentBlocksPerReduction);
			_blocksPerReduction = this.TreasureQuestDictionary[_questCode].BlocksPerReduction;
			return true;
		}
		_blocksPerReduction = _currentBlocksPerReduction;
		float num = _distance + 25f;
		for (float num2 = _distance; num2 < num; num2 += 2.5f)
		{
			for (int i = 0; i < 5; i++)
			{
				if (ObjectiveTreasureChest.CalculateTreasurePoint(_startPosition, num2, _offset, _treasureRadius - 1f, _useNearby, out _position, out _treasureOffset))
				{
					this.AddTreasureQuest(_questCode, _entityID, _blocksPerReduction, _position, _treasureOffset);
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06004B4E RID: 19278 RVA: 0x001D62BC File Offset: 0x001D44BC
	public void UpdateTreasureBlocksPerReduction(int _questCode, int _newBlocksPerReduction)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			if (this.TreasureQuestDictionary.ContainsKey(_questCode))
			{
				this.TreasureQuestDictionary[_questCode].SendBlocksPerReductionUpdate(_newBlocksPerReduction);
				return;
			}
		}
		else
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageQuestTreasurePoint>().Setup(_questCode, _newBlocksPerReduction), false);
		}
	}

	// Token: 0x06004B4F RID: 19279 RVA: 0x001D6310 File Offset: 0x001D4510
	public void FinishTreasureQuest(int _questCode, EntityPlayer _player)
	{
		TreasureQuestData treasureQuestData;
		if (this.TreasureQuestDictionary.TryGetValue(_questCode, out treasureQuestData))
		{
			treasureQuestData.RemoveSharedQuester(_player);
			ChunkProviderGenerateWorld chunkProviderGenerateWorld = GameManager.Instance.World.ChunkCache.ChunkProvider as ChunkProviderGenerateWorld;
			if (chunkProviderGenerateWorld != null)
			{
				Debug.Log(string.Format("[FinishTreasureQuest] Requesting reset at world position: {0}", treasureQuestData.Position));
				Vector2i vector2i = World.toChunkXZ(treasureQuestData.Position);
				for (int i = vector2i.x - 1; i <= vector2i.x + 1; i++)
				{
					for (int j = vector2i.y - 1; j <= vector2i.y + 1; j++)
					{
						long num = WorldChunkCache.MakeChunkKey(i, j);
						chunkProviderGenerateWorld.RequestChunkReset(num);
					}
				}
			}
		}
	}

	// Token: 0x06004B50 RID: 19280 RVA: 0x001D63C4 File Offset: 0x001D45C4
	public void AddRestorePowerQuest(int _questCode, int _entityID, Vector3i _position, string _completeEvent)
	{
		if (!this.BlockActivateQuestDictionary.ContainsKey(_questCode))
		{
			RestorePowerQuestData restorePowerQuestData = new RestorePowerQuestData(_questCode, _entityID, _position, _completeEvent);
			this.BlockActivateQuestDictionary.Add(_questCode, restorePowerQuestData);
			return;
		}
		this.BlockActivateQuestDictionary[_questCode].AddSharedQuester(_entityID);
	}

	// Token: 0x06004B51 RID: 19281 RVA: 0x001D640A File Offset: 0x001D460A
	public void FinishManagedQuest(int _questCode, EntityPlayer _player)
	{
		if (this.BlockActivateQuestDictionary.ContainsKey(_questCode))
		{
			this.BlockActivateQuestDictionary[_questCode].RemoveSharedQuester(_player);
		}
	}

	// Token: 0x04003B59 RID: 15193
	[PublicizedFrom(EAccessModifier.Private)]
	public static QuestEventManager instance = null;

	// Token: 0x04003B5A RID: 15194
	[PublicizedFrom(EAccessModifier.Private)]
	public List<BaseObjective> objectivesToUpdate = new List<BaseObjective>();

	// Token: 0x04003B5B RID: 15195
	[PublicizedFrom(EAccessModifier.Private)]
	public List<BaseChallengeObjective> challengeObjectivesToUpdate = new List<BaseChallengeObjective>();

	// Token: 0x04003B5C RID: 15196
	[PublicizedFrom(EAccessModifier.Private)]
	public List<TrackingHandler> questTrackersToUpdate = new List<TrackingHandler>();

	// Token: 0x04003B5D RID: 15197
	[PublicizedFrom(EAccessModifier.Private)]
	public ChallengeTrackingHandler challengeTrackerToUpdate;

	// Token: 0x04003B5E RID: 15198
	[PublicizedFrom(EAccessModifier.Private)]
	public List<Vector3> removeSleeperDataList = new List<Vector3>();

	// Token: 0x04003B5F RID: 15199
	public Dictionary<int, NPCQuestData> npcQuestData = new Dictionary<int, NPCQuestData>();

	// Token: 0x04003B60 RID: 15200
	public List<QuestTierReward> questTierRewards = new List<QuestTierReward>();

	// Token: 0x04003B61 RID: 15201
	public Dictionary<Vector3, SleeperEventData> SleeperVolumeUpdateDictionary = new Dictionary<Vector3, SleeperEventData>();

	// Token: 0x04003B62 RID: 15202
	public List<Vector3> SleeperVolumeLocationList = new List<Vector3>();

	// Token: 0x04003B63 RID: 15203
	public Dictionary<int, TreasureQuestData> TreasureQuestDictionary = new Dictionary<int, TreasureQuestData>();

	// Token: 0x04003B64 RID: 15204
	public Dictionary<int, RestorePowerQuestData> BlockActivateQuestDictionary = new Dictionary<int, RestorePowerQuestData>();

	// Token: 0x04003B65 RID: 15205
	public Dictionary<int, List<PrefabInstance>> tierPrefabList = new Dictionary<int, List<PrefabInstance>>();

	// Token: 0x04003B66 RID: 15206
	public Dictionary<TraderArea, List<QuestEventManager.PrefabListData>> TraderPrefabList = new Dictionary<TraderArea, List<QuestEventManager.PrefabListData>>();

	// Token: 0x04003B67 RID: 15207
	public Rect QuestBounds;

	// Token: 0x04003B68 RID: 15208
	public List<Vector3i> ActiveQuestBlocks = new List<Vector3i>();

	// Token: 0x04003B69 RID: 15209
	public Dictionary<int, int> ForceResetQuestTrader = new Dictionary<int, int>();

	// Token: 0x04003B6A RID: 15210
	public static FastTags<TagGroup.Global> manualResetTag = FastTags<TagGroup.Global>.Parse("manual");

	// Token: 0x04003B6B RID: 15211
	public static FastTags<TagGroup.Global> traderTag = FastTags<TagGroup.Global>.Parse("trader");

	// Token: 0x04003B6C RID: 15212
	public static FastTags<TagGroup.Global> clearTag = FastTags<TagGroup.Global>.Parse("clear");

	// Token: 0x04003B6D RID: 15213
	public static FastTags<TagGroup.Global> treasureTag = FastTags<TagGroup.Global>.Parse("treasure");

	// Token: 0x04003B6E RID: 15214
	public static FastTags<TagGroup.Global> fetchTag = FastTags<TagGroup.Global>.Parse("fetch");

	// Token: 0x04003B6F RID: 15215
	public static FastTags<TagGroup.Global> craftingTag = FastTags<TagGroup.Global>.Parse("crafting");

	// Token: 0x04003B70 RID: 15216
	public static FastTags<TagGroup.Global> restorePowerTag = FastTags<TagGroup.Global>.Parse("restore_power");

	// Token: 0x04003B71 RID: 15217
	public static FastTags<TagGroup.Global> infestedTag = FastTags<TagGroup.Global>.Parse("infested");

	// Token: 0x04003B72 RID: 15218
	public static FastTags<TagGroup.Global> banditTag = FastTags<TagGroup.Global>.Parse("bandit");

	// Token: 0x04003B73 RID: 15219
	public static FastTags<TagGroup.Global> allQuestTags = FastTags<TagGroup.Global>.CombineTags(FastTags<TagGroup.Global>.CombineTags(QuestEventManager.traderTag, QuestEventManager.clearTag, QuestEventManager.treasureTag, QuestEventManager.fetchTag), FastTags<TagGroup.Global>.CombineTags(QuestEventManager.craftingTag, QuestEventManager.restorePowerTag, QuestEventManager.infestedTag));

	// Token: 0x04003B74 RID: 15220
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cTreasurePointAttempts = 5;

	// Token: 0x04003B75 RID: 15221
	[PublicizedFrom(EAccessModifier.Private)]
	public const float cTreasurePointDistanceAdd = 2.5f;

	// Token: 0x04003B76 RID: 15222
	[PublicizedFrom(EAccessModifier.Private)]
	public const float cTreasurePointMaxDistanceAdd = 25f;

	// Token: 0x020009F2 RID: 2546
	public enum POILockoutReasonTypes
	{
		// Token: 0x04003B9D RID: 15261
		None,
		// Token: 0x04003B9E RID: 15262
		PlayerInside,
		// Token: 0x04003B9F RID: 15263
		Bedroll,
		// Token: 0x04003BA0 RID: 15264
		LandClaim,
		// Token: 0x04003BA1 RID: 15265
		QuestLock
	}

	// Token: 0x020009F3 RID: 2547
	public class PrefabListData
	{
		// Token: 0x06004B53 RID: 19283 RVA: 0x001D6500 File Offset: 0x001D4700
		public void AddPOI(PrefabInstance poi)
		{
			int difficultyTier = (int)poi.prefab.DifficultyTier;
			if (!this.TierData.ContainsKey(difficultyTier))
			{
				this.TierData.Add(difficultyTier, new List<PrefabInstance>());
			}
			this.TierData[difficultyTier].Add(poi);
		}

		// Token: 0x06004B54 RID: 19284 RVA: 0x001D654C File Offset: 0x001D474C
		public void ShuffleDifficulty(int difficulty, GameRandom gameRandom)
		{
			List<PrefabInstance> list;
			if (this.TierData.TryGetValue(difficulty, out list))
			{
				list.Shuffle<PrefabInstance>(gameRandom);
			}
		}

		// Token: 0x04003BA2 RID: 15266
		public Dictionary<int, List<PrefabInstance>> TierData = new Dictionary<int, List<PrefabInstance>>();
	}
}
