using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x020014C5 RID: 5317
public sealed class ReferenceEqualityComparer<T> : IEqualityComparer<T> where T : class
{
	// Token: 0x0600A667 RID: 42599 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Private)]
	public ReferenceEqualityComparer()
	{
	}

	// Token: 0x170013BF RID: 5055
	// (get) Token: 0x0600A668 RID: 42600 RVA: 0x003E061C File Offset: 0x003DE81C
	public static ReferenceEqualityComparer<T> Instance
	{
		get
		{
			if (ReferenceEqualityComparer<T>.instance == null)
			{
				ReferenceEqualityComparer<T> referenceEqualityComparer = new ReferenceEqualityComparer<T>();
				Interlocked.CompareExchange<ReferenceEqualityComparer<T>>(ref ReferenceEqualityComparer<T>.instance, referenceEqualityComparer, null);
			}
			return ReferenceEqualityComparer<T>.instance;
		}
	}

	// Token: 0x0600A669 RID: 42601 RVA: 0x003E0648 File Offset: 0x003DE848
	[PublicizedFrom(EAccessModifier.Private)]
	public bool System.Collections.Generic.IEqualityComparer<T>.Equals(T _x, T _y)
	{
		return _x == _y;
	}

	// Token: 0x0600A66A RID: 42602 RVA: 0x003E0658 File Offset: 0x003DE858
	[PublicizedFrom(EAccessModifier.Private)]
	public int System.Collections.Generic.IEqualityComparer<T>.GetHashCode(T _obj)
	{
		if (_obj == null)
		{
			return 0;
		}
		return _obj.GetHashCode();
	}

	// Token: 0x04007BF9 RID: 31737
	[PublicizedFrom(EAccessModifier.Private)]
	public static ReferenceEqualityComparer<T> instance;
}
