using System;

// Token: 0x02000BE7 RID: 3047
public class NoThreadingSemantics : IThreadingSemantics
{
	// Token: 0x06005B63 RID: 23395 RVA: 0x00235C40 File Offset: 0x00233E40
	public void Synchronize(AtomicActionDelegate _delegate)
	{
		_delegate();
	}

	// Token: 0x06005B64 RID: 23396 RVA: 0x00235C48 File Offset: 0x00233E48
	public T Synchronize<T>(Func<T> _delegate)
	{
		return _delegate();
	}

	// Token: 0x06005B65 RID: 23397 RVA: 0x00235C50 File Offset: 0x00233E50
	public int InterlockedAdd(ref int _number, int _add)
	{
		_number += _add;
		return _number;
	}
}
