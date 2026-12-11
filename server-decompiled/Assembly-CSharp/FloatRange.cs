using System;

// Token: 0x020014EC RID: 5356
public readonly struct FloatRange
{
	// Token: 0x0600A7B5 RID: 42933 RVA: 0x003E9075 File Offset: 0x003E7275
	public FloatRange(float _min, float _max)
	{
		this.min = _min;
		this.max = _max;
	}

	// Token: 0x0600A7B6 RID: 42934 RVA: 0x003E9085 File Offset: 0x003E7285
	public bool IsSet()
	{
		return this.min != 0f || this.max != 0f;
	}

	// Token: 0x0600A7B7 RID: 42935 RVA: 0x003E90A6 File Offset: 0x003E72A6
	public float Random(GameRandom _rnd)
	{
		return _rnd.RandomRange(this.min, this.max);
	}

	// Token: 0x0600A7B8 RID: 42936 RVA: 0x003E90BC File Offset: 0x003E72BC
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			"(",
			this.min.ToCultureInvariantString(),
			"-",
			this.max.ToCultureInvariantString(),
			")"
		});
	}

	// Token: 0x04007CA0 RID: 31904
	public readonly float min;

	// Token: 0x04007CA1 RID: 31905
	public readonly float max;
}
