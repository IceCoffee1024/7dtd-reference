using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008BC RID: 2236
public class TraderInfo
{
	// Token: 0x170006DB RID: 1755
	// (get) Token: 0x0600404A RID: 16458 RVA: 0x0019415B File Offset: 0x0019235B
	// (set) Token: 0x0600404B RID: 16459 RVA: 0x00194162 File Offset: 0x00192362
	public static float BuyMarkup
	{
		get
		{
			return TraderInfo.buyMarkup;
		}
		set
		{
			TraderInfo.buyMarkup = value;
		}
	}

	// Token: 0x170006DC RID: 1756
	// (get) Token: 0x0600404C RID: 16460 RVA: 0x0019416A File Offset: 0x0019236A
	// (set) Token: 0x0600404D RID: 16461 RVA: 0x00194171 File Offset: 0x00192371
	public static float SellMarkdown
	{
		get
		{
			return TraderInfo.sellMarkdown;
		}
		set
		{
			TraderInfo.sellMarkdown = value;
		}
	}

	// Token: 0x170006DD RID: 1757
	// (get) Token: 0x0600404E RID: 16462 RVA: 0x00194179 File Offset: 0x00192379
	// (set) Token: 0x0600404F RID: 16463 RVA: 0x00194180 File Offset: 0x00192380
	public static float QualityMinMod
	{
		get
		{
			return TraderInfo.qualityMinMod;
		}
		set
		{
			TraderInfo.qualityMinMod = value;
		}
	}

	// Token: 0x170006DE RID: 1758
	// (get) Token: 0x06004050 RID: 16464 RVA: 0x00194188 File Offset: 0x00192388
	// (set) Token: 0x06004051 RID: 16465 RVA: 0x0019418F File Offset: 0x0019238F
	public static float QualityMaxMod
	{
		get
		{
			return TraderInfo.qualityMaxMod;
		}
		set
		{
			TraderInfo.qualityMaxMod = value;
		}
	}

	// Token: 0x170006DF RID: 1759
	// (get) Token: 0x06004052 RID: 16466 RVA: 0x00194197 File Offset: 0x00192397
	// (set) Token: 0x06004053 RID: 16467 RVA: 0x0019419E File Offset: 0x0019239E
	public static string CurrencyItem { get; set; }

	// Token: 0x170006E0 RID: 1760
	// (get) Token: 0x06004054 RID: 16468 RVA: 0x001941A6 File Offset: 0x001923A6
	// (set) Token: 0x06004055 RID: 16469 RVA: 0x001941E4 File Offset: 0x001923E4
	public int ResetInterval
	{
		get
		{
			if (this.PlayerOwned || this.Rentable)
			{
				return -1;
			}
			if (this.IsVendingMachine)
			{
				if (TraderInfo.VendingResetInterval != -1)
				{
					return TraderInfo.VendingResetInterval;
				}
			}
			else if (TraderInfo.GlobalResetInterval != -1)
			{
				return TraderInfo.GlobalResetInterval;
			}
			return this.resetInterval;
		}
		set
		{
			this.resetInterval = value;
		}
	}

	// Token: 0x170006E1 RID: 1761
	// (get) Token: 0x06004056 RID: 16470 RVA: 0x001941ED File Offset: 0x001923ED
	// (set) Token: 0x06004057 RID: 16471 RVA: 0x0019422B File Offset: 0x0019242B
	public int ResetIntervalInTicks
	{
		get
		{
			if (this.PlayerOwned || this.Rentable)
			{
				return -1;
			}
			if (this.IsVendingMachine)
			{
				if (TraderInfo.VendingResetIntervalInTicks != -1)
				{
					return TraderInfo.VendingResetIntervalInTicks;
				}
			}
			else if (TraderInfo.GlobalResetIntervalInTicks != -1)
			{
				return TraderInfo.GlobalResetIntervalInTicks;
			}
			return this.resetIntervalInTicks;
		}
		set
		{
			this.resetIntervalInTicks = value;
		}
	}

	// Token: 0x170006E2 RID: 1762
	// (get) Token: 0x06004058 RID: 16472 RVA: 0x00194234 File Offset: 0x00192434
	// (set) Token: 0x06004059 RID: 16473 RVA: 0x0019423C File Offset: 0x0019243C
	public static TraderInfo.TraderHourPresets TraderHoursPreset
	{
		get
		{
			return TraderInfo.traderHoursPreset;
		}
		set
		{
			TraderInfo.traderHoursPreset = value;
			if (TraderInfo.traderHoursPreset != TraderInfo.TraderHourPresets.Default)
			{
				switch (TraderInfo.traderHoursPreset)
				{
				case TraderInfo.TraderHourPresets.MorningOnly:
					TraderInfo.GlobalOpenTime = GameUtils.DayTimeToWorldTime(1, 4, 1);
					TraderInfo.GlobalCloseTime = GameUtils.DayTimeToWorldTime(1, 11, 50);
					break;
				case TraderInfo.TraderHourPresets.MidDayOnly:
					TraderInfo.GlobalOpenTime = GameUtils.DayTimeToWorldTime(1, 10, 1);
					TraderInfo.GlobalCloseTime = GameUtils.DayTimeToWorldTime(1, 17, 50);
					break;
				case TraderInfo.TraderHourPresets.EveningOnly:
					TraderInfo.GlobalOpenTime = GameUtils.DayTimeToWorldTime(1, 16, 1);
					TraderInfo.GlobalCloseTime = GameUtils.DayTimeToWorldTime(1, 21, 50);
					break;
				case TraderInfo.TraderHourPresets.NightOnly:
					TraderInfo.GlobalOpenTime = GameUtils.DayTimeToWorldTime(1, 22, 1);
					TraderInfo.GlobalCloseTime = GameUtils.DayTimeToWorldTime(1, 3, 50);
					break;
				case TraderInfo.TraderHourPresets.OnlyClosedOnBM:
				{
					ValueTuple<int, int> valueTuple = GameUtils.CalcDuskDawnHours(GameStats.GetInt(EnumGameStats.DayLightLength));
					int item = valueTuple.Item1;
					int item2 = valueTuple.Item2;
					TraderInfo.GlobalOpenTime = GameUtils.DayTimeToWorldTime(1, item2, 0);
					TraderInfo.GlobalCloseTime = GameUtils.DayTimeToWorldTime(1, item - 1, 50);
					break;
				}
				}
				TraderInfo.GlobalWarningTime = TraderInfo.GlobalCloseTime - 300UL;
			}
		}
	}

	// Token: 0x170006E3 RID: 1763
	// (get) Token: 0x0600405A RID: 16474 RVA: 0x00194344 File Offset: 0x00192544
	public int RentTimeInSeconds
	{
		get
		{
			return this.RentTimeInDays * 60 * GamePrefs.GetInt(EnumGamePrefs.DayNightLength);
		}
	}

	// Token: 0x170006E4 RID: 1764
	// (get) Token: 0x0600405B RID: 16475 RVA: 0x00194357 File Offset: 0x00192557
	public int RentTimeInTicks
	{
		get
		{
			return this.RentTimeInDays * 24000;
		}
	}

	// Token: 0x0600405C RID: 16476 RVA: 0x00194365 File Offset: 0x00192565
	public ulong GetOpenTime()
	{
		if (TraderInfo.traderHoursPreset != TraderInfo.TraderHourPresets.Default)
		{
			return TraderInfo.GlobalOpenTime;
		}
		return this.OpenTime;
	}

	// Token: 0x0600405D RID: 16477 RVA: 0x0019437A File Offset: 0x0019257A
	public ulong GetCloseTime()
	{
		if (TraderInfo.traderHoursPreset != TraderInfo.TraderHourPresets.Default)
		{
			return TraderInfo.GlobalCloseTime;
		}
		return this.CloseTime;
	}

	// Token: 0x0600405E RID: 16478 RVA: 0x0019438F File Offset: 0x0019258F
	public ulong GetWarningTime()
	{
		if (TraderInfo.traderHoursPreset != TraderInfo.TraderHourPresets.Default)
		{
			return TraderInfo.GlobalWarningTime;
		}
		return this.WarningTime;
	}

	// Token: 0x170006E5 RID: 1765
	// (get) Token: 0x0600405F RID: 16479 RVA: 0x001943A4 File Offset: 0x001925A4
	public bool IsOpen
	{
		get
		{
			if (TraderInfo.traderHoursPreset == TraderInfo.TraderHourPresets.OnlyClosedOnBM)
			{
				int @int = GameStats.GetInt(EnumGameStats.BloodMoonDay);
				int num = GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime);
				ulong num2 = GameManager.Instance.World.worldTime % 24000UL;
				ulong openTime = this.GetOpenTime();
				ulong closeTime = this.GetCloseTime();
				return (num != @int || num2 < closeTime) && (num != @int + 1 || num2 > openTime);
			}
			if (!this.UseOpenHours || TraderInfo.traderHoursPreset == TraderInfo.TraderHourPresets.AlwaysOpen || World.SandboxUseTraderArea != TraderAreaStates.Default)
			{
				return true;
			}
			ulong num3 = GameManager.Instance.World.worldTime % 24000UL;
			ulong openTime2 = this.GetOpenTime();
			ulong closeTime2 = this.GetCloseTime();
			if (openTime2 < closeTime2)
			{
				return openTime2 < num3 && num3 < closeTime2;
			}
			return num3 > openTime2 || num3 < closeTime2;
		}
	}

	// Token: 0x170006E6 RID: 1766
	// (get) Token: 0x06004060 RID: 16480 RVA: 0x00194478 File Offset: 0x00192678
	public bool IsTraderActivitiesOpen
	{
		get
		{
			if (TraderInfo.traderHoursPreset == TraderInfo.TraderHourPresets.OnlyClosedOnBM)
			{
				return !GameManager.Instance.World.isEventBloodMoon;
			}
			ulong num = GameManager.Instance.World.worldTime % 24000UL;
			ulong openTime = this.GetOpenTime();
			ulong closeTime = this.GetCloseTime();
			if (openTime < closeTime)
			{
				return openTime < num && num < closeTime;
			}
			return num > openTime || num < closeTime;
		}
	}

	// Token: 0x170006E7 RID: 1767
	// (get) Token: 0x06004061 RID: 16481 RVA: 0x001944E0 File Offset: 0x001926E0
	public bool ShouldPlayOpenSound
	{
		get
		{
			if (TraderInfo.traderHoursPreset == TraderInfo.TraderHourPresets.OnlyClosedOnBM)
			{
				bool isEventBloodMoon = GameManager.Instance.World.isEventBloodMoon;
				if (this.lastClosedBM != isEventBloodMoon)
				{
					if (!this.lastClosedBM)
					{
						this.lastClosedBM = isEventBloodMoon;
						return false;
					}
					this.lastClosedBM = isEventBloodMoon;
				}
			}
			ulong openTime = this.GetOpenTime();
			ulong num = GameManager.Instance.World.worldTime % 24000UL;
			return num > openTime && num < openTime + 100UL;
		}
	}

	// Token: 0x170006E8 RID: 1768
	// (get) Token: 0x06004062 RID: 16482 RVA: 0x00194554 File Offset: 0x00192754
	public bool ShouldPlayCloseSound
	{
		get
		{
			if (TraderInfo.traderHoursPreset == TraderInfo.TraderHourPresets.OnlyClosedOnBM && GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime) != GameStats.GetInt(EnumGameStats.BloodMoonDay))
			{
				return false;
			}
			ulong closeTime = this.GetCloseTime();
			ulong num = GameManager.Instance.World.worldTime % 24000UL;
			return num > closeTime && num < closeTime + 100UL;
		}
	}

	// Token: 0x170006E9 RID: 1769
	// (get) Token: 0x06004063 RID: 16483 RVA: 0x001945B4 File Offset: 0x001927B4
	public bool IsWarningTime
	{
		get
		{
			if (TraderInfo.traderHoursPreset == TraderInfo.TraderHourPresets.OnlyClosedOnBM)
			{
				int @int = GameStats.GetInt(EnumGameStats.BloodMoonDay);
				int num = GameUtils.WorldTimeToDays(GameManager.Instance.World.worldTime);
				ulong num2 = GameManager.Instance.World.worldTime % 24000UL;
				ulong warningTime = this.GetWarningTime();
				return num == @int && warningTime < num2 && num2 < warningTime + 100UL;
			}
			if (!this.UseOpenHours || TraderInfo.traderHoursPreset == TraderInfo.TraderHourPresets.AlwaysOpen || World.SandboxUseTraderArea != TraderAreaStates.Default)
			{
				return false;
			}
			ulong num3 = GameManager.Instance.World.worldTime % 24000UL;
			ulong openTime = this.GetOpenTime();
			ulong warningTime2 = this.GetWarningTime();
			if (openTime < warningTime2)
			{
				return warningTime2 < num3 && num3 < warningTime2 + 100UL;
			}
			return warningTime2 > openTime || num3 < warningTime2 + 100UL;
		}
	}

	// Token: 0x06004065 RID: 16485 RVA: 0x001946E7 File Offset: 0x001928E7
	public static void InitStatic()
	{
		TraderInfo.traderInfoList = new TraderInfo[256];
		TraderInfo.traderItemGroups = new Dictionary<string, TraderInfo.TraderItemGroup>();
	}

	// Token: 0x06004066 RID: 16486 RVA: 0x00194702 File Offset: 0x00192902
	public void Init()
	{
		TraderInfo.traderInfoList[this.Id] = this;
	}

	// Token: 0x06004067 RID: 16487 RVA: 0x00194711 File Offset: 0x00192911
	public static void Cleanup()
	{
		TraderInfo.traderInfoList = null;
		TraderInfo.traderItemGroups = null;
	}

	// Token: 0x06004068 RID: 16488 RVA: 0x0019471F File Offset: 0x0019291F
	public static string GetNextTraderTime()
	{
		if (TraderInfo.traderDisplayInfo == null)
		{
			if (TraderInfo.traderInfoList.Length == 0)
			{
				return "";
			}
			TraderInfo.traderDisplayInfo = new TraderInfo.TraderDisplayInfo();
		}
		TraderInfo.traderDisplayInfo.Refresh();
		return TraderInfo.traderDisplayInfo.GetTimeText();
	}

	// Token: 0x06004069 RID: 16489 RVA: 0x00194754 File Offset: 0x00192954
	public static string GetNextTraderText()
	{
		if (TraderInfo.traderDisplayInfo == null)
		{
			if (TraderInfo.traderInfoList.Length == 0)
			{
				return "";
			}
			TraderInfo.traderDisplayInfo = new TraderInfo.TraderDisplayInfo();
		}
		TraderInfo.traderDisplayInfo.Refresh();
		return TraderInfo.traderDisplayInfo.GetTimeTitle();
	}

	// Token: 0x0600406A RID: 16490 RVA: 0x0019478C File Offset: 0x0019298C
	[PublicizedFrom(EAccessModifier.Private)]
	public void applyRandomDegradation(ref ItemValue _itemValue)
	{
		_itemValue.Meta = ItemClass.GetForId(_itemValue.type).GetInitialMetadata(_itemValue);
		int maxUseTimes = _itemValue.MaxUseTimes;
		if (maxUseTimes == 0)
		{
			return;
		}
		float num = GameManager.Instance.World.GetGameRandom().RandomFloat * 0.6f + 0.2f;
		_itemValue.UseTimes = (float)((int)((float)maxUseTimes * num));
	}

	// Token: 0x0600406B RID: 16491 RVA: 0x001947F0 File Offset: 0x001929F0
	[PublicizedFrom(EAccessModifier.Private)]
	public void applyQuality(ref ItemValue _itemValue, int minQuality = 1, int maxQuality = 6)
	{
		if (ItemClass.list[_itemValue.type].HasQuality || ItemClass.list[_itemValue.type].HasSubItems)
		{
			_itemValue = new ItemValue(_itemValue.type, Mathf.Clamp(minQuality, 1, maxQuality), maxQuality, false, null, 1f);
		}
	}

	// Token: 0x0600406C RID: 16492 RVA: 0x00194844 File Offset: 0x00192A44
	public List<ItemStack> Spawn(GameRandom random)
	{
		List<ItemStack> list = new List<ItemStack>();
		this.SpawnLootItemsFromList(random, this.traderItems, -1, list, null);
		return list;
	}

	// Token: 0x0600406D RID: 16493 RVA: 0x00194868 File Offset: 0x00192A68
	public List<ItemStack> SpawnTierGroup(GameRandom random, int tierGroupIndex)
	{
		List<ItemStack> list = new List<ItemStack>();
		this.TierItemGroups[tierGroupIndex].traderItems.Shuffle<TraderInfo.TraderItemEntry>();
		int num = this.RandomSpawnCount(random, this.minCount, this.maxCount);
		this.SpawnLootItemsFromList(random, this.TierItemGroups[tierGroupIndex].traderItems, num, list, null);
		return list;
	}

	// Token: 0x0600406E RID: 16494 RVA: 0x001948C4 File Offset: 0x00192AC4
	[PublicizedFrom(EAccessModifier.Private)]
	public void SpawnItem(GameRandom random, TraderInfo.TraderItemEntry template, ItemValue item, int countToSpawn, List<ItemStack> spawnedItems)
	{
		if (countToSpawn < 1)
		{
			return;
		}
		ItemClass itemClass = item.ItemClass;
		if (itemClass == null)
		{
			return;
		}
		if (item.HasQuality && TraderInfo.TraderMaxTier == 0)
		{
			return;
		}
		ItemClass itemClass2 = ItemClass.HandleSandboxTechType(itemClass);
		if (itemClass2 != itemClass)
		{
			if (itemClass2 == null)
			{
				return;
			}
			item = ItemClass.GetItem(itemClass2.Name, false);
			itemClass = itemClass2;
		}
		countToSpawn = Math.Min(countToSpawn, itemClass.MaxCount);
		int num = (itemClass.IsBlock() ? Block.list[item.type].EconomicBundleSize : itemClass.EconomicBundleSize);
		if (itemClass.EconomicValue == -1f)
		{
			return;
		}
		if (num > 1)
		{
			int num2 = countToSpawn % num;
			if (num2 > 0)
			{
				countToSpawn -= num2;
			}
			if (countToSpawn == 0)
			{
				countToSpawn = num;
			}
		}
		if (itemClass.CanStack())
		{
			int num3 = ItemClass.GetForId(item.type).MaxCount;
			for (int i = 0; i < spawnedItems.Count; i++)
			{
				ItemStack itemStack = spawnedItems[i];
				if (itemStack.itemValue.type == item.type)
				{
					if (itemStack.CanStack(countToSpawn))
					{
						itemStack.count += countToSpawn;
						spawnedItems[i] = itemStack;
						return;
					}
					int num4 = num3 - itemStack.count;
					itemStack.count = num3;
					spawnedItems[i] = itemStack;
					countToSpawn -= num4;
				}
			}
		}
		int num5 = template.minQuality;
		int num6 = template.maxQuality;
		ItemValue itemValue;
		if (item.HasQuality)
		{
			if (num5 <= -1)
			{
				num5 = 1;
				num6 = 6;
			}
			if (TraderInfo.TraderMaxTier != -1 && num6 > TraderInfo.TraderMaxTier)
			{
				num6 = TraderInfo.TraderMaxTier;
			}
			if (num6 < num5)
			{
				return;
			}
			if (template != null && template.parentGroup != null && template.parentGroup.modsToInstall.Length != 0)
			{
				itemValue = new ItemValue(item.type, num5, num6, true, template.parentGroup.modsToInstall, template.parentGroup.modChance);
			}
			else
			{
				itemValue = new ItemValue(item.type, num5, num6, true, template.modsToInstall, template.modChance);
			}
		}
		else
		{
			itemValue = new ItemValue(item.type, true);
		}
		if (itemValue.ItemClass != null && itemValue.ItemClass.Actions != null && itemValue.ItemClass.Actions.Length != 0 && itemValue.ItemClass.Actions[0] != null)
		{
			itemValue.Meta = 0;
		}
		itemClass.AddGSStats(itemValue, -1, random);
		ItemStack itemStack2 = new ItemStack(itemValue, countToSpawn);
		spawnedItems.Add(itemStack2);
	}

	// Token: 0x0600406F RID: 16495 RVA: 0x00194B1C File Offset: 0x00192D1C
	[PublicizedFrom(EAccessModifier.Private)]
	public int RandomSpawnCount(GameRandom random, int min, int max)
	{
		if (min < 0)
		{
			return -1;
		}
		float num = random.RandomRange((float)min - 0.49f, (float)max + 0.49f);
		if (num <= (float)min)
		{
			return min;
		}
		if (num > (float)max)
		{
			num = (float)max;
		}
		int num2 = (int)num;
		float num3 = num - (float)num2;
		if (random.RandomFloat < num3)
		{
			num2++;
		}
		return num2;
	}

	// Token: 0x06004070 RID: 16496 RVA: 0x00194B6C File Offset: 0x00192D6C
	[PublicizedFrom(EAccessModifier.Private)]
	public void SpawnAllItemsFromList(GameRandom random, List<TraderInfo.TraderItemEntry> itemSet, List<ItemStack> spawnedItems)
	{
		float num = (this.IsVendingMachine ? TraderInfo.VendingItemAbundance : TraderInfo.TraderItemAbundance);
		for (int i = 0; i < itemSet.Count; i++)
		{
			TraderInfo.TraderItemEntry traderItemEntry = itemSet[i];
			int num2 = this.RandomSpawnCount(random, traderItemEntry.minCount, traderItemEntry.maxCount);
			num2 = (int)Utils.FastMax((float)num2 * num, 1f);
			if (traderItemEntry.group != null)
			{
				this.SpawnItemsFromGroup(random, traderItemEntry.group, num2, spawnedItems, traderItemEntry.uniqueOnly);
			}
			else
			{
				this.SpawnItem(random, traderItemEntry, traderItemEntry.item.itemValue, num2, spawnedItems);
			}
		}
	}

	// Token: 0x06004071 RID: 16497 RVA: 0x00194C00 File Offset: 0x00192E00
	[PublicizedFrom(EAccessModifier.Private)]
	public void SpawnItemsFromGroup(GameRandom random, TraderInfo.TraderItemGroup group, int numToSpawn, List<ItemStack> spawnedItems, bool uniqueOnly)
	{
		List<int> list = null;
		if (group.uniqueOnly || uniqueOnly)
		{
			list = new List<int>();
		}
		for (int i = 0; i < numToSpawn; i++)
		{
			int num = this.RandomSpawnCount(random, group.minCount, group.maxCount);
			this.SpawnLootItemsFromList(random, group.items, num, spawnedItems, list);
		}
	}

	// Token: 0x06004072 RID: 16498 RVA: 0x00194C54 File Offset: 0x00192E54
	[PublicizedFrom(EAccessModifier.Private)]
	public void SpawnLootItemsFromList(GameRandom random, List<TraderInfo.TraderItemEntry> itemSet, int numToSpawn, List<ItemStack> spawnedItems, List<int> usedIndices)
	{
		if (numToSpawn < 1)
		{
			if (numToSpawn == -1)
			{
				this.SpawnAllItemsFromList(random, itemSet, spawnedItems);
			}
			return;
		}
		float num = 0f;
		for (int i = 0; i < itemSet.Count; i++)
		{
			TraderInfo.TraderItemEntry traderItemEntry = itemSet[i];
			if (usedIndices == null || !usedIndices.Contains(i))
			{
				num += traderItemEntry.prob;
			}
		}
		if (num == 0f)
		{
			return;
		}
		for (int j = 0; j < numToSpawn; j++)
		{
			float num2 = 0f;
			float randomFloat = random.RandomFloat;
			for (int k = 0; k < itemSet.Count; k++)
			{
				TraderInfo.TraderItemEntry traderItemEntry2 = itemSet[k];
				if (usedIndices == null || !usedIndices.Contains(k))
				{
					num2 += traderItemEntry2.prob / num;
					if (randomFloat <= num2)
					{
						int num3 = this.RandomSpawnCount(random, traderItemEntry2.minCount, traderItemEntry2.maxCount);
						if (usedIndices != null)
						{
							usedIndices.Add(k);
						}
						if (traderItemEntry2.group != null)
						{
							this.SpawnItemsFromGroup(random, traderItemEntry2.group, num3, spawnedItems, traderItemEntry2.uniqueOnly);
							break;
						}
						this.SpawnItem(random, traderItemEntry2, traderItemEntry2.item.itemValue, num3, spawnedItems);
						break;
					}
				}
			}
		}
	}

	// Token: 0x04003421 RID: 13345
	public static TraderInfo[] traderInfoList;

	// Token: 0x04003422 RID: 13346
	public static Dictionary<string, TraderInfo.TraderItemGroup> traderItemGroups;

	// Token: 0x04003423 RID: 13347
	[PublicizedFrom(EAccessModifier.Private)]
	public static float buyMarkup;

	// Token: 0x04003424 RID: 13348
	[PublicizedFrom(EAccessModifier.Private)]
	public static float sellMarkdown;

	// Token: 0x04003425 RID: 13349
	[PublicizedFrom(EAccessModifier.Private)]
	public static float qualityMinMod;

	// Token: 0x04003426 RID: 13350
	[PublicizedFrom(EAccessModifier.Private)]
	public static float qualityMaxMod;

	// Token: 0x04003428 RID: 13352
	public int Id;

	// Token: 0x04003429 RID: 13353
	public float SalesMarkup;

	// Token: 0x0400342A RID: 13354
	public static bool TraderDialog = true;

	// Token: 0x0400342B RID: 13355
	public static int GlobalResetInterval = -1;

	// Token: 0x0400342C RID: 13356
	public static int GlobalResetIntervalInTicks = -1;

	// Token: 0x0400342D RID: 13357
	public static int VendingResetInterval = -1;

	// Token: 0x0400342E RID: 13358
	public static int VendingResetIntervalInTicks = -1;

	// Token: 0x0400342F RID: 13359
	[PublicizedFrom(EAccessModifier.Private)]
	public int resetInterval = 1;

	// Token: 0x04003430 RID: 13360
	[PublicizedFrom(EAccessModifier.Private)]
	public int resetIntervalInTicks = 24000;

	// Token: 0x04003431 RID: 13361
	public int MaxItems = 50;

	// Token: 0x04003432 RID: 13362
	public int minCount;

	// Token: 0x04003433 RID: 13363
	public int maxCount;

	// Token: 0x04003434 RID: 13364
	public bool AllowBuy = true;

	// Token: 0x04003435 RID: 13365
	public bool AllowSell = true;

	// Token: 0x04003436 RID: 13366
	public bool IsVendingMachine;

	// Token: 0x04003437 RID: 13367
	public float OverrideBuyMarkup = -1f;

	// Token: 0x04003438 RID: 13368
	public float OverrideSellMarkdown = -1f;

	// Token: 0x04003439 RID: 13369
	public bool UseOpenHours;

	// Token: 0x0400343A RID: 13370
	public ulong OpenTime;

	// Token: 0x0400343B RID: 13371
	public ulong CloseTime;

	// Token: 0x0400343C RID: 13372
	public ulong WarningTime;

	// Token: 0x0400343D RID: 13373
	public bool PlayerOwned;

	// Token: 0x0400343E RID: 13374
	public bool Rentable;

	// Token: 0x0400343F RID: 13375
	public int RentCost;

	// Token: 0x04003440 RID: 13376
	public int RentTimeInDays;

	// Token: 0x04003441 RID: 13377
	public static int TraderMaxTier = 6;

	// Token: 0x04003442 RID: 13378
	public static int TraderBuyLimit = 3;

	// Token: 0x04003443 RID: 13379
	public static float TraderItemAbundance = 1f;

	// Token: 0x04003444 RID: 13380
	public static float VendingItemAbundance = 1f;

	// Token: 0x04003445 RID: 13381
	[PublicizedFrom(EAccessModifier.Private)]
	public bool lastClosedBM;

	// Token: 0x04003446 RID: 13382
	[PublicizedFrom(EAccessModifier.Private)]
	public static TraderInfo.TraderHourPresets traderHoursPreset;

	// Token: 0x04003447 RID: 13383
	public static TraderInfo.TraderDaysPresets TraderDayPreset;

	// Token: 0x04003448 RID: 13384
	[PublicizedFrom(EAccessModifier.Private)]
	public static ulong GlobalOpenTime;

	// Token: 0x04003449 RID: 13385
	[PublicizedFrom(EAccessModifier.Private)]
	public static ulong GlobalCloseTime;

	// Token: 0x0400344A RID: 13386
	[PublicizedFrom(EAccessModifier.Private)]
	public static ulong GlobalWarningTime;

	// Token: 0x0400344B RID: 13387
	public List<TraderInfo.TierItemGroup> TierItemGroups = new List<TraderInfo.TierItemGroup>();

	// Token: 0x0400344C RID: 13388
	public List<TraderInfo.TraderItemEntry> traderItems = new List<TraderInfo.TraderItemEntry>();

	// Token: 0x0400344D RID: 13389
	[PublicizedFrom(EAccessModifier.Private)]
	public static float lastTime = 0f;

	// Token: 0x0400344E RID: 13390
	[PublicizedFrom(EAccessModifier.Private)]
	public static TraderInfo.TraderDisplayInfo traderDisplayInfo = null;

	// Token: 0x020008BD RID: 2237
	public enum TraderHourPresets
	{
		// Token: 0x04003450 RID: 13392
		Default,
		// Token: 0x04003451 RID: 13393
		MorningOnly,
		// Token: 0x04003452 RID: 13394
		MidDayOnly,
		// Token: 0x04003453 RID: 13395
		EveningOnly,
		// Token: 0x04003454 RID: 13396
		NightOnly,
		// Token: 0x04003455 RID: 13397
		OnlyClosedOnBM,
		// Token: 0x04003456 RID: 13398
		AlwaysOpen
	}

	// Token: 0x020008BE RID: 2238
	public enum TraderDaysPresets
	{
		// Token: 0x04003458 RID: 13400
		Default,
		// Token: 0x04003459 RID: 13401
		Everyday,
		// Token: 0x0400345A RID: 13402
		EveryOtherDay,
		// Token: 0x0400345B RID: 13403
		EveryThreeDays,
		// Token: 0x0400345C RID: 13404
		EveryFourDays,
		// Token: 0x0400345D RID: 13405
		EveryFiveDays
	}

	// Token: 0x020008BF RID: 2239
	public class TraderItem
	{
		// Token: 0x0400345E RID: 13406
		public ItemValue itemValue;
	}

	// Token: 0x020008C0 RID: 2240
	public class TraderItemGroup
	{
		// Token: 0x0400345F RID: 13407
		public string name;

		// Token: 0x04003460 RID: 13408
		public int minCount;

		// Token: 0x04003461 RID: 13409
		public int maxCount;

		// Token: 0x04003462 RID: 13410
		public int minQuality = -1;

		// Token: 0x04003463 RID: 13411
		public int maxQuality = -1;

		// Token: 0x04003464 RID: 13412
		public string[] modsToInstall;

		// Token: 0x04003465 RID: 13413
		public float modChance = 1f;

		// Token: 0x04003466 RID: 13414
		public bool uniqueOnly;

		// Token: 0x04003467 RID: 13415
		public List<TraderInfo.TraderItemEntry> items = new List<TraderInfo.TraderItemEntry>();
	}

	// Token: 0x020008C1 RID: 2241
	public class TraderItemEntry
	{
		// Token: 0x04003468 RID: 13416
		public int minCount;

		// Token: 0x04003469 RID: 13417
		public int maxCount;

		// Token: 0x0400346A RID: 13418
		public int minQuality;

		// Token: 0x0400346B RID: 13419
		public int maxQuality;

		// Token: 0x0400346C RID: 13420
		public float prob;

		// Token: 0x0400346D RID: 13421
		public string[] modsToInstall;

		// Token: 0x0400346E RID: 13422
		public float modChance = 1f;

		// Token: 0x0400346F RID: 13423
		public bool uniqueOnly;

		// Token: 0x04003470 RID: 13424
		public TraderInfo.TraderItem item;

		// Token: 0x04003471 RID: 13425
		public TraderInfo.TraderItemGroup group;

		// Token: 0x04003472 RID: 13426
		public TraderInfo.TraderItemGroup parentGroup;
	}

	// Token: 0x020008C2 RID: 2242
	public class TierItemGroup
	{
		// Token: 0x04003473 RID: 13427
		public int minLevel;

		// Token: 0x04003474 RID: 13428
		public int maxLevel;

		// Token: 0x04003475 RID: 13429
		public int minCount;

		// Token: 0x04003476 RID: 13430
		public int maxCount;

		// Token: 0x04003477 RID: 13431
		public List<TraderInfo.TraderItemEntry> traderItems = new List<TraderInfo.TraderItemEntry>();
	}

	// Token: 0x020008C3 RID: 2243
	public class TraderDisplayInfo
	{
		// Token: 0x06004079 RID: 16505 RVA: 0x00194E30 File Offset: 0x00193030
		public void Refresh()
		{
			if (GameManager.Instance.World == null)
			{
				return;
			}
			if (this.info == null)
			{
				this.info = TraderInfo.traderInfoList[1];
				if (this.info == null)
				{
					return;
				}
				this.OpenTime = this.info.GetOpenTime();
				this.CloseTime = this.info.GetCloseTime();
				this.OpenTimeText = GameUtils.WorldTimeToHourMinutesString(this.OpenTime);
				this.CloseTimeText = GameUtils.WorldTimeToHourMinutesString(this.CloseTime);
			}
			if (Time.time - this.lastUpdate > 3f)
			{
				ulong num = GameManager.Instance.World.worldTime % 24000UL;
				if (this.OpenTime < this.CloseTime)
				{
					this.IsOpen = this.OpenTime < num && num < this.CloseTime;
				}
				else
				{
					this.IsOpen = num > this.OpenTime || num < this.CloseTime;
				}
				this.lastUpdate = Time.time;
			}
		}

		// Token: 0x0600407A RID: 16506 RVA: 0x00194F27 File Offset: 0x00193127
		public string GetTimeTitle()
		{
			if (!this.IsOpen)
			{
				return "Opens at";
			}
			return "Closes at";
		}

		// Token: 0x0600407B RID: 16507 RVA: 0x00194F3C File Offset: 0x0019313C
		public string GetTimeText()
		{
			if (!this.IsOpen)
			{
				return this.OpenTimeText;
			}
			return this.CloseTimeText;
		}

		// Token: 0x04003478 RID: 13432
		public ulong OpenTime;

		// Token: 0x04003479 RID: 13433
		public ulong CloseTime;

		// Token: 0x0400347A RID: 13434
		public string OpenTimeText;

		// Token: 0x0400347B RID: 13435
		public string CloseTimeText;

		// Token: 0x0400347C RID: 13436
		public bool IsOpen;

		// Token: 0x0400347D RID: 13437
		[PublicizedFrom(EAccessModifier.Private)]
		public float lastUpdate;

		// Token: 0x0400347E RID: 13438
		[PublicizedFrom(EAccessModifier.Private)]
		public TraderInfo info;
	}
}
