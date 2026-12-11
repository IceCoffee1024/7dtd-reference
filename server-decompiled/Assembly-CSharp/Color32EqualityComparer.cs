using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001430 RID: 5168
public class Color32EqualityComparer : IEqualityComparer<Color32>
{
	// Token: 0x0600A1B8 RID: 41400 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Private)]
	public Color32EqualityComparer()
	{
	}

	// Token: 0x0600A1B9 RID: 41401 RVA: 0x003CE1CE File Offset: 0x003CC3CE
	public bool Equals(Color32 _a, Color32 _b)
	{
		return _a.r == _b.r && _a.g == _b.g && _a.b == _b.b && _a.a == _b.a;
	}

	// Token: 0x0600A1BA RID: 41402 RVA: 0x003CE20C File Offset: 0x003CC40C
	public int GetHashCode(Color32 _a)
	{
		return (((((_a.r.GetHashCode() * 397) ^ _a.g.GetHashCode()) * 397) ^ _a.b.GetHashCode()) * 397) ^ _a.a.GetHashCode();
	}

	// Token: 0x04007A00 RID: 31232
	public static readonly Color32EqualityComparer Instance = new Color32EqualityComparer();
}
