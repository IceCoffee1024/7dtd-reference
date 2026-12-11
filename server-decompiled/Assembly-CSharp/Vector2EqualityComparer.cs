using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001433 RID: 5171
public class Vector2EqualityComparer : IEqualityComparer<Vector2>
{
	// Token: 0x0600A1C5 RID: 41413 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2EqualityComparer()
	{
	}

	// Token: 0x0600A1C6 RID: 41414 RVA: 0x003CE30F File Offset: 0x003CC50F
	public bool Equals(Vector2 _a, Vector2 _b)
	{
		return _a == _b;
	}

	// Token: 0x0600A1C7 RID: 41415 RVA: 0x003CE318 File Offset: 0x003CC518
	public int GetHashCode(Vector2 _a)
	{
		return _a.GetHashCode();
	}

	// Token: 0x04007A04 RID: 31236
	public static readonly Vector2EqualityComparer Instance = new Vector2EqualityComparer();
}
