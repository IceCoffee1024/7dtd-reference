using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000A0F RID: 2575
public class GameRandom : IMemoryPoolableObject
{
	// Token: 0x06004C41 RID: 19521 RVA: 0x001DB1F4 File Offset: 0x001D93F4
	public void SetSeed(int _seed)
	{
		this.InternalSetSeed(_seed);
	}

	// Token: 0x06004C42 RID: 19522 RVA: 0x000027FC File Offset: 0x000009FC
	public void SetLock()
	{
	}

	// Token: 0x06004C43 RID: 19523 RVA: 0x000027FC File Offset: 0x000009FC
	public void Cleanup()
	{
	}

	// Token: 0x06004C44 RID: 19524 RVA: 0x000027FC File Offset: 0x000009FC
	public void Reset()
	{
	}

	// Token: 0x1700083E RID: 2110
	// (get) Token: 0x06004C45 RID: 19525 RVA: 0x001DB1FD File Offset: 0x001D93FD
	public double RandomDouble
	{
		get
		{
			return this.NextDouble();
		}
	}

	// Token: 0x1700083F RID: 2111
	// (get) Token: 0x06004C46 RID: 19526 RVA: 0x001DB205 File Offset: 0x001D9405
	public float RandomFloat
	{
		get
		{
			return (float)this.NextDouble();
		}
	}

	// Token: 0x17000840 RID: 2112
	// (get) Token: 0x06004C47 RID: 19527 RVA: 0x001DB20E File Offset: 0x001D940E
	public int RandomInt
	{
		get
		{
			return this.Next();
		}
	}

	// Token: 0x17000841 RID: 2113
	// (get) Token: 0x06004C48 RID: 19528 RVA: 0x001DB218 File Offset: 0x001D9418
	public Vector2 RandomInsideUnitCircle
	{
		get
		{
			float num = (float)this.NextDouble() * 6.2831855f;
			return new Vector2(Mathf.Cos(num), Mathf.Sin(num)) * (float)Math.Sqrt(this.NextDouble());
		}
	}

	// Token: 0x17000842 RID: 2114
	// (get) Token: 0x06004C49 RID: 19529 RVA: 0x001DB258 File Offset: 0x001D9458
	public Vector2 RandomOnUnitCircle
	{
		get
		{
			float num = (float)this.NextDouble() * 6.2831855f;
			return new Vector2(Mathf.Cos(num), Mathf.Sin(num));
		}
	}

	// Token: 0x17000843 RID: 2115
	// (get) Token: 0x06004C4A RID: 19530 RVA: 0x001DB284 File Offset: 0x001D9484
	public Vector3 RandomOnUnitCircleXZ
	{
		get
		{
			float num = (float)this.NextDouble() * 6.2831855f;
			return new Vector3(Mathf.Cos(num), 0f, Mathf.Sin(num));
		}
	}

	// Token: 0x17000844 RID: 2116
	// (get) Token: 0x06004C4B RID: 19531 RVA: 0x001DB2B8 File Offset: 0x001D94B8
	public Vector3 RandomInsideUnitSphere
	{
		get
		{
			return new Vector3((float)(this.NextDouble() - 0.5), (float)(this.NextDouble() - 0.5), (float)(this.NextDouble() - 0.5)).normalized * (float)Math.Sqrt(this.NextDouble());
		}
	}

	// Token: 0x17000845 RID: 2117
	// (get) Token: 0x06004C4C RID: 19532 RVA: 0x001DB318 File Offset: 0x001D9518
	public Vector3 RandomOnUnitSphere
	{
		get
		{
			return new Vector3((float)(this.NextDouble() - 0.5), (float)(this.NextDouble() - 0.5), (float)(this.NextDouble() - 0.5)).normalized;
		}
	}

	// Token: 0x17000846 RID: 2118
	// (get) Token: 0x06004C4D RID: 19533 RVA: 0x001DB368 File Offset: 0x001D9568
	public float RandomGaussian
	{
		get
		{
			float num;
			float num3;
			do
			{
				num = 2f * this.RandomRange(0f, 1f) - 1f;
				float num2 = 2f * this.RandomRange(0f, 1f) - 1f;
				num3 = num * num + num2 * num2;
			}
			while (num3 >= 1f || num3 == 0f);
			num3 = Mathf.Sqrt(-2f * Mathf.Log(num3) / num3);
			return num3 * num;
		}
	}

	// Token: 0x06004C4E RID: 19534 RVA: 0x001DB3E0 File Offset: 0x001D95E0
	public float RandomRange(float _maxExclusive)
	{
		return (float)(this.NextDouble() * (double)_maxExclusive);
	}

	// Token: 0x06004C4F RID: 19535 RVA: 0x001DB3EC File Offset: 0x001D95EC
	public float RandomRange(float _min, float _maxExclusive)
	{
		return (float)(this.NextDouble() * (double)(_maxExclusive - _min) + (double)_min);
	}

	// Token: 0x06004C50 RID: 19536 RVA: 0x001DB3FD File Offset: 0x001D95FD
	public int RandomRange(int _maxExclusive)
	{
		return this.Next(_maxExclusive);
	}

	// Token: 0x06004C51 RID: 19537 RVA: 0x001DB406 File Offset: 0x001D9606
	public int RandomRange(int _min, int _maxExclusive)
	{
		return this.Next(_maxExclusive - _min) + _min;
	}

	// Token: 0x06004C52 RID: 19538 RVA: 0x001DB413 File Offset: 0x001D9613
	[PublicizedFrom(EAccessModifier.Private)]
	public static void log(string _format, params object[] _values)
	{
		Log.Warning(string.Format("{0} GameRandom ", Time.time.ToCultureInvariantString()) + _format, _values);
	}

	// Token: 0x06004C53 RID: 19539 RVA: 0x001DB438 File Offset: 0x001D9638
	[PublicizedFrom(EAccessModifier.Private)]
	public void InternalSetSeed(int Seed)
	{
		int num = ((Seed == int.MinValue) ? int.MaxValue : Math.Abs(Seed));
		int num2 = 161803398 - num;
		this.SeedArray[55] = num2;
		int num3 = 1;
		for (int i = 1; i < 55; i++)
		{
			int num4 = 21 * i % 55;
			this.SeedArray[num4] = num3;
			num3 = num2 - num3;
			if (num3 < 0)
			{
				num3 += int.MaxValue;
			}
			num2 = this.SeedArray[num4];
		}
		for (int j = 1; j < 5; j++)
		{
			for (int k = 1; k < 56; k++)
			{
				this.SeedArray[k] -= this.SeedArray[1 + (k + 30) % 55];
				if (this.SeedArray[k] < 0)
				{
					this.SeedArray[k] += int.MaxValue;
				}
			}
		}
		this.inext = 0;
		this.inextp = 21;
		Seed = 1;
	}

	// Token: 0x06004C54 RID: 19540 RVA: 0x001DB522 File Offset: 0x001D9722
	[PublicizedFrom(EAccessModifier.Private)]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double Sample()
	{
		return (double)this.InternalSample() * 4.656612875245797E-10;
	}

	// Token: 0x06004C55 RID: 19541 RVA: 0x001DB538 File Offset: 0x001D9738
	[PublicizedFrom(EAccessModifier.Private)]
	public int InternalSample()
	{
		int num = this.inext;
		int num2 = this.inextp;
		if (++num >= 56)
		{
			num = 1;
		}
		if (++num2 >= 56)
		{
			num2 = 1;
		}
		int num3 = this.SeedArray[num] - this.SeedArray[num2];
		if (num3 == 2147483647)
		{
			num3--;
		}
		if (num3 < 0)
		{
			num3 += int.MaxValue;
		}
		this.SeedArray[num] = num3;
		this.inext = num;
		this.inextp = num2;
		return num3;
	}

	// Token: 0x06004C56 RID: 19542 RVA: 0x001DB5AC File Offset: 0x001D97AC
	public int PeekSample()
	{
		int num = this.inext;
		int num2 = this.inextp;
		if (++num >= 56)
		{
			num = 1;
		}
		if (++num2 >= 56)
		{
			num2 = 1;
		}
		int num3 = this.SeedArray[num] - this.SeedArray[num2];
		if (num3 == 2147483647)
		{
			num3--;
		}
		if (num3 < 0)
		{
			num3 += int.MaxValue;
		}
		return num3;
	}

	// Token: 0x06004C57 RID: 19543 RVA: 0x001DB608 File Offset: 0x001D9808
	[PublicizedFrom(EAccessModifier.Private)]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int Next()
	{
		return this.InternalSample();
	}

	// Token: 0x06004C58 RID: 19544 RVA: 0x001DB610 File Offset: 0x001D9810
	[PublicizedFrom(EAccessModifier.Private)]
	public double GetSampleForLargeRange()
	{
		int num = this.InternalSample();
		if (this.InternalSample() % 2 == 0)
		{
			num = -num;
		}
		return ((double)num + 2147483646.0) / 4294967293.0;
	}

	// Token: 0x06004C59 RID: 19545 RVA: 0x001DB650 File Offset: 0x001D9850
	[PublicizedFrom(EAccessModifier.Private)]
	public int Next(int minValue, int maxValue)
	{
		if (minValue > maxValue)
		{
			throw new ArgumentOutOfRangeException("minValue", "Argument_MinMaxValue");
		}
		long num = (long)maxValue - (long)minValue;
		if (num <= 2147483647L)
		{
			return (int)(this.Sample() * (double)num) + minValue;
		}
		return (int)((long)(this.GetSampleForLargeRange() * (double)num) + (long)minValue);
	}

	// Token: 0x06004C5A RID: 19546 RVA: 0x001DB69B File Offset: 0x001D989B
	[PublicizedFrom(EAccessModifier.Private)]
	public int Next(int maxValue)
	{
		if (maxValue < 0)
		{
			throw new ArgumentOutOfRangeException("maxValue", "ArgumentOutOfRange_MustBePositive");
		}
		return (int)(this.Sample() * (double)maxValue);
	}

	// Token: 0x06004C5B RID: 19547 RVA: 0x001DB6BB File Offset: 0x001D98BB
	[PublicizedFrom(EAccessModifier.Private)]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public double NextDouble()
	{
		return this.Sample();
	}

	// Token: 0x06004C5C RID: 19548 RVA: 0x001DB6C4 File Offset: 0x001D98C4
	[PublicizedFrom(EAccessModifier.Private)]
	public void NextBytes(byte[] buffer)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		for (int i = 0; i < buffer.Length; i++)
		{
			buffer[i] = (byte)(this.InternalSample() % 256);
		}
	}

	// Token: 0x04003C12 RID: 15378
	[PublicizedFrom(EAccessModifier.Private)]
	public const int MBIG = 2147483647;

	// Token: 0x04003C13 RID: 15379
	[PublicizedFrom(EAccessModifier.Private)]
	public const int MSEED = 161803398;

	// Token: 0x04003C14 RID: 15380
	[PublicizedFrom(EAccessModifier.Private)]
	public const int MZ = 0;

	// Token: 0x04003C15 RID: 15381
	[PublicizedFrom(EAccessModifier.Private)]
	public int inext;

	// Token: 0x04003C16 RID: 15382
	[PublicizedFrom(EAccessModifier.Private)]
	public int inextp;

	// Token: 0x04003C17 RID: 15383
	[PublicizedFrom(EAccessModifier.Private)]
	public int[] SeedArray = new int[56];
}
