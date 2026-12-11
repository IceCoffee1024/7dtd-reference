using System;
using UnityEngine;

// Token: 0x02001300 RID: 4864
[PublicizedFrom(EAccessModifier.Internal)]
public class CVertexWeight
{
	// Token: 0x060099B5 RID: 39349 RVA: 0x003A75FB File Offset: 0x003A57FB
	public CVertexWeight(int i, Vector3 p, float w)
	{
		this.index = i;
		this.localPosition = p;
		this.weight = w;
	}

	// Token: 0x0400738B RID: 29579
	public int index;

	// Token: 0x0400738C RID: 29580
	public Vector3 localPosition;

	// Token: 0x0400738D RID: 29581
	public float weight;
}
