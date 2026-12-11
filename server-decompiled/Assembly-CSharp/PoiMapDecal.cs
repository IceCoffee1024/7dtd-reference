using System;

// Token: 0x02000C1E RID: 3102
public class PoiMapDecal
{
	// Token: 0x06005E0F RID: 24079 RVA: 0x0024B72C File Offset: 0x0024992C
	public PoiMapDecal(int _texIndex, BlockFace _face, float _prob)
	{
		this.textureIndex = _texIndex;
		this.face = _face;
		this.m_Prob = _prob;
	}

	// Token: 0x040048FE RID: 18686
	public int textureIndex;

	// Token: 0x040048FF RID: 18687
	public BlockFace face;

	// Token: 0x04004900 RID: 18688
	public float m_Prob;
}
