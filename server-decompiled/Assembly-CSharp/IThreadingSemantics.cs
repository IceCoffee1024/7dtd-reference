using System;

// Token: 0x02000BE5 RID: 3045
public interface IThreadingSemantics
{
	// Token: 0x06005B5B RID: 23387
	void Synchronize(AtomicActionDelegate _delegate);

	// Token: 0x06005B5C RID: 23388
	T Synchronize<T>(Func<T> _delegate);

	// Token: 0x06005B5D RID: 23389
	int InterlockedAdd(ref int _number, int _add);
}
