using System;
using System.Collections;
using System.Threading;

// Token: 0x020014C4 RID: 5316
public class ReferenceEqualityComparer : IEqualityComparer
{
	// Token: 0x0600A663 RID: 42595 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Protected)]
	public ReferenceEqualityComparer()
	{
	}

	// Token: 0x170013BE RID: 5054
	// (get) Token: 0x0600A664 RID: 42596 RVA: 0x003E05DC File Offset: 0x003DE7DC
	public static ReferenceEqualityComparer Instance
	{
		get
		{
			if (ReferenceEqualityComparer.instance == null)
			{
				ReferenceEqualityComparer referenceEqualityComparer = new ReferenceEqualityComparer();
				Interlocked.CompareExchange<ReferenceEqualityComparer>(ref ReferenceEqualityComparer.instance, referenceEqualityComparer, null);
			}
			return ReferenceEqualityComparer.instance;
		}
	}

	// Token: 0x0600A665 RID: 42597 RVA: 0x003E0608 File Offset: 0x003DE808
	[PublicizedFrom(EAccessModifier.Private)]
	public bool System.Collections.IEqualityComparer.Equals(object _x, object _y)
	{
		return _x == _y;
	}

	// Token: 0x0600A666 RID: 42598 RVA: 0x003E060E File Offset: 0x003DE80E
	[PublicizedFrom(EAccessModifier.Private)]
	public int System.Collections.IEqualityComparer.GetHashCode(object _obj)
	{
		if (_obj != null)
		{
			return _obj.GetHashCode();
		}
		return 0;
	}

	// Token: 0x04007BF8 RID: 31736
	[PublicizedFrom(EAccessModifier.Private)]
	public static ReferenceEqualityComparer instance;
}
