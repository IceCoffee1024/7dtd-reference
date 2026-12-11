using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B08 RID: 2824
public sealed class GameStageDefinition
{
	// Token: 0x060053B7 RID: 21431 RVA: 0x00202C7F File Offset: 0x00200E7F
	public GameStageDefinition(string _name)
	{
		this.name = _name;
	}

	// Token: 0x060053B8 RID: 21432 RVA: 0x00202C99 File Offset: 0x00200E99
	public static void AddGameStage(GameStageDefinition gameStage)
	{
		gameStage.SortStages();
		GameStageDefinition.gameStages.Add(gameStage.name, gameStage);
	}

	// Token: 0x060053B9 RID: 21433 RVA: 0x00202CB2 File Offset: 0x00200EB2
	public static GameStageDefinition GetGameStage(string name)
	{
		return GameStageDefinition.gameStages[name];
	}

	// Token: 0x060053BA RID: 21434 RVA: 0x00202CBF File Offset: 0x00200EBF
	public static bool TryGetGameStage(string name, out GameStageDefinition definition)
	{
		return GameStageDefinition.gameStages.TryGetValue(name, out definition);
	}

	// Token: 0x060053BB RID: 21435 RVA: 0x00202CCD File Offset: 0x00200ECD
	public static void Clear()
	{
		GameStageDefinition.gameStages.Clear();
	}

	// Token: 0x060053BC RID: 21436 RVA: 0x00202CD9 File Offset: 0x00200ED9
	public void AddStage(GameStageDefinition.Stage stage)
	{
		this.stages.Add(stage);
	}

	// Token: 0x060053BD RID: 21437 RVA: 0x00202CE7 File Offset: 0x00200EE7
	public void SortStages()
	{
		this.stages.Sort((GameStageDefinition.Stage x, GameStageDefinition.Stage y) => x.stageNum.CompareTo(y.stageNum));
	}

	// Token: 0x060053BE RID: 21438 RVA: 0x00202D14 File Offset: 0x00200F14
	public GameStageDefinition.Stage GetStage(int stage)
	{
		if (this.stages.Count < 1)
		{
			return null;
		}
		if (stage < this.stages[0].stageNum)
		{
			return null;
		}
		int num = GameStageDefinition.GetBoundIndex<GameStageDefinition.Stage>(this.stages, (GameStageDefinition.Stage s) => s.stageNum <= stage);
		num = Mathf.Clamp(num, 0, this.stages.Count - 1);
		return this.stages[num];
	}

	// Token: 0x060053BF RID: 21439 RVA: 0x00202D94 File Offset: 0x00200F94
	public static int GetBoundIndex<T>(IList<T> sortedList, Func<T, bool> f)
	{
		int num = 0;
		int num2 = sortedList.Count;
		while (num + 1 < num2)
		{
			int num3 = (num + num2) / 2;
			if (f(sortedList[num3]))
			{
				num = num3;
			}
			else
			{
				num2 = num3;
			}
		}
		if (num2 < sortedList.Count && f(sortedList[num2]))
		{
			num = num2;
		}
		return num;
	}

	// Token: 0x060053C0 RID: 21440 RVA: 0x00202DE8 File Offset: 0x00200FE8
	public static int CalcPartyLevel(List<int> playerGameStages)
	{
		float num = 0f;
		playerGameStages.Sort();
		float num2 = GameStageDefinition.StartingWeight;
		for (int i = playerGameStages.Count - 1; i >= 0; i--)
		{
			num += (float)playerGameStages[i] * num2;
			num2 *= GameStageDefinition.DiminishingReturns;
		}
		return Mathf.FloorToInt(num);
	}

	// Token: 0x060053C1 RID: 21441 RVA: 0x00202E38 File Offset: 0x00201038
	public static int CalcGameStageAround(EntityPlayer player)
	{
		List<EntityPlayer> list = new List<EntityPlayer>();
		player.world.GetPlayersAround(player.position, 100f, list);
		List<int> list2 = new List<int>();
		for (int i = 0; i < list.Count; i++)
		{
			EntityPlayer entityPlayer = list[i];
			if (entityPlayer.prefab == player.prefab)
			{
				list2.Add(entityPlayer.gameStage);
			}
		}
		return GameStageDefinition.CalcPartyLevel(list2);
	}

	// Token: 0x04004193 RID: 16787
	public static float DifficultyBonus = 1f;

	// Token: 0x04004194 RID: 16788
	public static float StartingWeight = 1f;

	// Token: 0x04004195 RID: 16789
	public static float DiminishingReturns = 0.5f;

	// Token: 0x04004196 RID: 16790
	public static long DaysAliveChangeWhenKilled = 2L;

	// Token: 0x04004197 RID: 16791
	public static int LootBonusEvery;

	// Token: 0x04004198 RID: 16792
	public static int LootBonusMaxCount;

	// Token: 0x04004199 RID: 16793
	public static float LootBonusScale;

	// Token: 0x0400419A RID: 16794
	public static int LootWanderingBonusEvery;

	// Token: 0x0400419B RID: 16795
	public static float LootWanderingBonusScale;

	// Token: 0x0400419C RID: 16796
	[PublicizedFrom(EAccessModifier.Private)]
	public static Dictionary<string, GameStageDefinition> gameStages = new Dictionary<string, GameStageDefinition>();

	// Token: 0x0400419D RID: 16797
	public string name;

	// Token: 0x0400419E RID: 16798
	[PublicizedFrom(EAccessModifier.Private)]
	public List<GameStageDefinition.Stage> stages = new List<GameStageDefinition.Stage>();

	// Token: 0x02000B09 RID: 2825
	public class Stage
	{
		// Token: 0x060053C3 RID: 21443 RVA: 0x00202ED2 File Offset: 0x002010D2
		public Stage(int _stageNum)
		{
			this.stageNum = _stageNum;
		}

		// Token: 0x060053C4 RID: 21444 RVA: 0x00202EEC File Offset: 0x002010EC
		public void AddSpawnGroup(GameStageDefinition.SpawnGroup spawn)
		{
			this.spawnGroups.Add(spawn);
		}

		// Token: 0x060053C5 RID: 21445 RVA: 0x00202EFA File Offset: 0x002010FA
		public GameStageDefinition.SpawnGroup GetSpawnGroup(int index)
		{
			if (index >= 0 && index < this.spawnGroups.Count)
			{
				return this.spawnGroups[index];
			}
			return null;
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x060053C6 RID: 21446 RVA: 0x00202F1C File Offset: 0x0020111C
		public int Count
		{
			get
			{
				return this.spawnGroups.Count;
			}
		}

		// Token: 0x0400419F RID: 16799
		public readonly int stageNum;

		// Token: 0x040041A0 RID: 16800
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly List<GameStageDefinition.SpawnGroup> spawnGroups = new List<GameStageDefinition.SpawnGroup>();
	}

	// Token: 0x02000B0A RID: 2826
	public class SpawnGroup
	{
		// Token: 0x060053C7 RID: 21447 RVA: 0x00202F29 File Offset: 0x00201129
		public SpawnGroup(string _groupName, int _spawnCount, int _maxAlive, int _interval, int _duration)
		{
			this.groupName = _groupName;
			this.spawnCount = (ushort)_spawnCount;
			this.maxAlive = (ushort)_maxAlive;
			this.interval = (ushort)_interval;
			this.duration = (ushort)_duration;
		}

		// Token: 0x040041A1 RID: 16801
		public readonly string groupName;

		// Token: 0x040041A2 RID: 16802
		public readonly ushort spawnCount;

		// Token: 0x040041A3 RID: 16803
		public readonly ushort maxAlive;

		// Token: 0x040041A4 RID: 16804
		public readonly ushort interval;

		// Token: 0x040041A5 RID: 16805
		public readonly ushort duration;
	}
}
