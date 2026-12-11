using System;

// Token: 0x02000C1D RID: 3101
public class BiomeBluffDecoration
{
	// Token: 0x06005E0E RID: 24078 RVA: 0x0024B707 File Offset: 0x00249907
	public BiomeBluffDecoration(string _name, float _prob, float _minScale, float _maxScale)
	{
		this.m_sName = _name;
		this.m_Prob = _prob;
		this.m_MinScale = _minScale;
		this.m_MaxScale = _maxScale;
	}

	// Token: 0x040048FA RID: 18682
	public string m_sName;

	// Token: 0x040048FB RID: 18683
	public float m_Prob;

	// Token: 0x040048FC RID: 18684
	public float m_MinScale;

	// Token: 0x040048FD RID: 18685
	public float m_MaxScale;
}
