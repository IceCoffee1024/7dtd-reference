using System;
using UnityEngine;

namespace WorldGenerationEngineFinal
{
	// Token: 0x02001791 RID: 6033
	public class Rand
	{
		// Token: 0x17001767 RID: 5991
		// (get) Token: 0x0600BB1B RID: 47899 RVA: 0x004513DF File Offset: 0x0044F5DF
		public static Rand Instance
		{
			get
			{
				if (Rand.instance == null)
				{
					Rand.instance = new Rand();
				}
				return Rand.instance;
			}
		}

		// Token: 0x0600BB1C RID: 47900 RVA: 0x004513F7 File Offset: 0x0044F5F7
		public Rand()
		{
			this.gameRandom = GameRandomManager.Instance.CreateGameRandom();
		}

		// Token: 0x0600BB1D RID: 47901 RVA: 0x0045140F File Offset: 0x0044F60F
		public Rand(int seed)
		{
			this.gameRandom = GameRandomManager.Instance.CreateGameRandom();
			this.SetSeed(seed);
		}

		// Token: 0x0600BB1E RID: 47902 RVA: 0x0045142E File Offset: 0x0044F62E
		public void Cleanup()
		{
			GameRandomManager.Instance.FreeGameRandom(this.gameRandom);
			Rand.instance = null;
		}

		// Token: 0x0600BB1F RID: 47903 RVA: 0x00451446 File Offset: 0x0044F646
		public void Free()
		{
			GameRandomManager.Instance.FreeGameRandom(this.gameRandom);
		}

		// Token: 0x0600BB20 RID: 47904 RVA: 0x00451458 File Offset: 0x0044F658
		public void SetSeed(int seed)
		{
			this.gameRandom.SetSeed(seed);
		}

		// Token: 0x0600BB21 RID: 47905 RVA: 0x00451466 File Offset: 0x0044F666
		public float Float()
		{
			return this.gameRandom.RandomFloat;
		}

		// Token: 0x0600BB22 RID: 47906 RVA: 0x00451473 File Offset: 0x0044F673
		public int Int()
		{
			return this.gameRandom.RandomInt;
		}

		// Token: 0x0600BB23 RID: 47907 RVA: 0x00451480 File Offset: 0x0044F680
		public int Range(int min, int max)
		{
			return this.gameRandom.RandomRange(min, max);
		}

		// Token: 0x0600BB24 RID: 47908 RVA: 0x0045148F File Offset: 0x0044F68F
		public int Range(int max)
		{
			return this.gameRandom.RandomRange(max);
		}

		// Token: 0x0600BB25 RID: 47909 RVA: 0x0045149D File Offset: 0x0044F69D
		public float Range(float min, float max)
		{
			return this.gameRandom.RandomRange(min, max);
		}

		// Token: 0x0600BB26 RID: 47910 RVA: 0x004514AC File Offset: 0x0044F6AC
		public int Angle()
		{
			return this.gameRandom.RandomRange(360);
		}

		// Token: 0x0600BB27 RID: 47911 RVA: 0x004514BE File Offset: 0x0044F6BE
		public Vector2 RandomOnUnitCircle()
		{
			return this.gameRandom.RandomOnUnitCircle;
		}

		// Token: 0x0600BB28 RID: 47912 RVA: 0x004514CB File Offset: 0x0044F6CB
		public int PeekSample()
		{
			return this.gameRandom.PeekSample();
		}

		// Token: 0x04008BC8 RID: 35784
		[PublicizedFrom(EAccessModifier.Private)]
		public static Rand instance;

		// Token: 0x04008BC9 RID: 35785
		public GameRandom gameRandom;
	}
}
