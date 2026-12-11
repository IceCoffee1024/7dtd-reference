using System;
using UnityEngine;

// Token: 0x02001428 RID: 5160
[Serializable]
public class CachedMeshData
{
	// Token: 0x0600A192 RID: 41362 RVA: 0x003CD87C File Offset: 0x003CBA7C
	public bool ApproximatelyEquals(CachedMeshData other)
	{
		return this.name.Equals(other.name) && Mathf.Abs(this.vertexCount - other.vertexCount) < 10 && Mathf.Abs(this.triCount - other.triCount) < 10;
	}

	// Token: 0x040079F0 RID: 31216
	public string name;

	// Token: 0x040079F1 RID: 31217
	public int vertexCount;

	// Token: 0x040079F2 RID: 31218
	public int triCount;
}
