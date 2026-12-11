using System;
using System.Diagnostics;
using UnityEngine;

// Token: 0x02000A10 RID: 2576
public class GameRandomManager
{
	// Token: 0x17000847 RID: 2119
	// (get) Token: 0x06004C5D RID: 19549 RVA: 0x001DB6FD File Offset: 0x001D98FD
	public static GameRandomManager Instance
	{
		get
		{
			if (GameRandomManager.instance == null)
			{
				GameRandomManager.instance = new GameRandomManager();
				GameRandomManager.instance.SetBaseSeed((int)Stopwatch.GetTimestamp());
				GameRandomManager.instance.tempRandom = new GameRandom();
			}
			return GameRandomManager.instance;
		}
	}

	// Token: 0x06004C5E RID: 19550 RVA: 0x001DB734 File Offset: 0x001D9934
	public void SetBaseSeed(int _baseSeed)
	{
		this.baseSeed = _baseSeed;
	}

	// Token: 0x17000848 RID: 2120
	// (get) Token: 0x06004C5F RID: 19551 RVA: 0x001DB73D File Offset: 0x001D993D
	public int BaseSeed
	{
		get
		{
			return this.baseSeed;
		}
	}

	// Token: 0x06004C60 RID: 19552 RVA: 0x001DB745 File Offset: 0x001D9945
	public GameRandom CreateGameRandom()
	{
		return this.CreateGameRandom(this.baseSeed);
	}

	// Token: 0x06004C61 RID: 19553 RVA: 0x001DB753 File Offset: 0x001D9953
	public GameRandom CreateGameRandom(int _seed)
	{
		GameRandom gameRandom = this.pool.AllocSync(false);
		gameRandom.SetSeed(_seed);
		return gameRandom;
	}

	// Token: 0x06004C62 RID: 19554 RVA: 0x001DB768 File Offset: 0x001D9968
	public void FreeGameRandom(GameRandom _gameRandom)
	{
		if (_gameRandom == null)
		{
			return;
		}
		this.pool.FreeSync(_gameRandom);
	}

	// Token: 0x06004C63 RID: 19555 RVA: 0x001DB77A File Offset: 0x001D997A
	public GameRandom GetTempGameRandom(int _seed)
	{
		this.tempRandom.SetSeed(_seed);
		return this.tempRandom;
	}

	// Token: 0x06004C64 RID: 19556 RVA: 0x001DB790 File Offset: 0x001D9990
	[PublicizedFrom(EAccessModifier.Private)]
	public static void log(string _format, params object[] _values)
	{
		float num = -1f;
		if (ThreadManager.IsMainThread())
		{
			num = Time.time;
			if (num != GameRandomManager.logTime)
			{
				if (GameRandomManager.logCount > 10)
				{
					Log.Warning("GameRandomManager {0} more...", new object[] { GameRandomManager.logCount - 10 });
				}
				GameRandomManager.logTime = num;
				GameRandomManager.logCount = 0;
			}
			if (++GameRandomManager.logCount > 10)
			{
				return;
			}
		}
		Log.Warning(string.Format("{0} GameRandomManager ", num.ToCultureInvariantString()) + _format, _values);
	}

	// Token: 0x04003C18 RID: 15384
	[PublicizedFrom(EAccessModifier.Private)]
	public static GameRandomManager instance;

	// Token: 0x04003C19 RID: 15385
	[PublicizedFrom(EAccessModifier.Private)]
	public int baseSeed;

	// Token: 0x04003C1A RID: 15386
	[PublicizedFrom(EAccessModifier.Private)]
	public MemoryPooledObject<GameRandom> pool = new MemoryPooledObject<GameRandom>(30);

	// Token: 0x04003C1B RID: 15387
	[PublicizedFrom(EAccessModifier.Private)]
	public GameRandom tempRandom;

	// Token: 0x04003C1C RID: 15388
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cLogMax = 10;

	// Token: 0x04003C1D RID: 15389
	[PublicizedFrom(EAccessModifier.Private)]
	public static float logTime;

	// Token: 0x04003C1E RID: 15390
	[PublicizedFrom(EAccessModifier.Private)]
	public static int logCount;
}
