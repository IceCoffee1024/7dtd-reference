using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001431 RID: 5169
public class Vector3EqualityComparer : IEqualityComparer<Vector3>
{
	// Token: 0x0600A1BC RID: 41404 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3EqualityComparer()
	{
	}

	// Token: 0x0600A1BD RID: 41405 RVA: 0x003CE26A File Offset: 0x003CC46A
	public bool Equals(Vector3 _a, Vector3 _b)
	{
		return _a == _b;
	}

	// Token: 0x0600A1BE RID: 41406 RVA: 0x003CE273 File Offset: 0x003CC473
	public int GetHashCode(Vector3 _a)
	{
		return _a.GetHashCode();
	}

	// Token: 0x04007A01 RID: 31233
	public static readonly Vector3EqualityComparer Instance = new Vector3EqualityComparer();
}
