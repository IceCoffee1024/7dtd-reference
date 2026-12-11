using System;
using System.Threading;

// Token: 0x02000BE6 RID: 3046
public class ThreadSafeSemantics : IThreadingSemantics
{
	// Token: 0x06005B5E RID: 23390 RVA: 0x00235B8F File Offset: 0x00233D8F
	public ThreadSafeSemantics()
	{
		this.monitor = this;
	}

	// Token: 0x06005B5F RID: 23391 RVA: 0x00235B9E File Offset: 0x00233D9E
	public ThreadSafeSemantics(object _monitor)
	{
		this.monitor = _monitor;
	}

	// Token: 0x06005B60 RID: 23392 RVA: 0x00235BB0 File Offset: 0x00233DB0
	public void Synchronize(AtomicActionDelegate _delegate)
	{
		object obj = this.monitor;
		lock (obj)
		{
			_delegate();
		}
	}

	// Token: 0x06005B61 RID: 23393 RVA: 0x00235BF0 File Offset: 0x00233DF0
	public int InterlockedAdd(ref int _number, int _add)
	{
		return Interlocked.Add(ref _number, _add);
	}

	// Token: 0x06005B62 RID: 23394 RVA: 0x00235BFC File Offset: 0x00233DFC
	public T Synchronize<T>(Func<T> _delegate)
	{
		object obj = this.monitor;
		T t;
		lock (obj)
		{
			t = _delegate();
		}
		return t;
	}

	// Token: 0x04004725 RID: 18213
	[PublicizedFrom(EAccessModifier.Private)]
	public object monitor;
}
