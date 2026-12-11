using System;

// Token: 0x02000C1C RID: 3100
public class BiomePrefabDecoration
{
	// Token: 0x06005E0D RID: 24077 RVA: 0x0024B6E2 File Offset: 0x002498E2
	public BiomePrefabDecoration(string _prefabName, float _prob, bool _isDecorateOnSlopes, int _checkResource = 2147483647)
	{
		this.prefabName = _prefabName;
		this.prob = _prob;
		this.checkResourceOffsetY = _checkResource;
		this.isDecorateOnSlopes = _isDecorateOnSlopes;
	}

	// Token: 0x040048F6 RID: 18678
	public string prefabName;

	// Token: 0x040048F7 RID: 18679
	public float prob;

	// Token: 0x040048F8 RID: 18680
	public int checkResourceOffsetY;

	// Token: 0x040048F9 RID: 18681
	public bool isDecorateOnSlopes;
}
