using System;

// Token: 0x020014ED RID: 5357
public readonly struct IntRange
{
	// Token: 0x0600A7B9 RID: 42937 RVA: 0x003E9108 File Offset: 0x003E7308
	public IntRange(int _min, int _max)
	{
		this.min = _min;
		this.max = _max;
	}

	// Token: 0x0600A7BA RID: 42938 RVA: 0x003E9118 File Offset: 0x003E7318
	public bool IsSet()
	{
		return this.min != 0 || this.max != 0;
	}

	// Token: 0x0600A7BB RID: 42939 RVA: 0x003E912D File Offset: 0x003E732D
	public int Random(GameRandom _rnd)
	{
		return _rnd.RandomRange(this.min, this.max);
	}

	// Token: 0x0600A7BC RID: 42940 RVA: 0x003E9141 File Offset: 0x003E7341
	public int RandomInclusive(GameRandom _rnd)
	{
		return _rnd.RandomRange(this.min, this.max + 1);
	}

	// Token: 0x0600A7BD RID: 42941 RVA: 0x003E9158 File Offset: 0x003E7358
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			"(",
			this.min.ToString(),
			"-",
			this.max.ToString(),
			")"
		});
	}

	// Token: 0x04007CA2 RID: 31906
	public readonly int min;

	// Token: 0x04007CA3 RID: 31907
	public readonly int max;
}
