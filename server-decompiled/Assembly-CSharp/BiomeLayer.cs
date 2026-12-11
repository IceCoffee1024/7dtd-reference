using System;
using System.Collections.Generic;

// Token: 0x02000C1A RID: 3098
public class BiomeLayer
{
	// Token: 0x06005E08 RID: 24072 RVA: 0x0024B51C File Offset: 0x0024971C
	public BiomeLayer(int _depth, BiomeBlockDecoration _bb)
	{
		this.m_Block = _bb;
		this.m_Depth = _depth;
		this.m_Resources = new List<BiomeBlockDecoration>();
		this.SumResourceProbs = new List<float>();
		this.MaxResourceProb = 0f;
	}

	// Token: 0x06005E09 RID: 24073 RVA: 0x0024B554 File Offset: 0x00249754
	[PublicizedFrom(EAccessModifier.Protected)]
	public ~BiomeLayer()
	{
	}

	// Token: 0x06005E0A RID: 24074 RVA: 0x0024B57C File Offset: 0x0024977C
	public void AddResource(BiomeBlockDecoration _res)
	{
		this.m_Resources.Add(_res);
		this.MaxResourceProb = Utils.FastMax(_res.prob, this.MaxResourceProb);
		int count = this.SumResourceProbs.Count;
		this.SumResourceProbs.Add((count > 0) ? (this.SumResourceProbs[count - 1] + _res.prob) : _res.prob);
	}

	// Token: 0x040048EC RID: 18668
	public BiomeBlockDecoration m_Block;

	// Token: 0x040048ED RID: 18669
	public int m_Depth;

	// Token: 0x040048EE RID: 18670
	public List<BiomeBlockDecoration> m_Resources;

	// Token: 0x040048EF RID: 18671
	public List<float> SumResourceProbs;

	// Token: 0x040048F0 RID: 18672
	public float MaxResourceProb;
}
