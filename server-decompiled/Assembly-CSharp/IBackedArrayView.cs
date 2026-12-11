using System;
using System.Runtime.CompilerServices;

// Token: 0x020013CB RID: 5067
public interface IBackedArrayView<[IsUnmanaged] T> : IDisposable where T : struct, ValueType
{
	// Token: 0x17001309 RID: 4873
	// (get) Token: 0x06009F51 RID: 40785
	int Length { get; }

	// Token: 0x1700130A RID: 4874
	// (get) Token: 0x06009F52 RID: 40786
	BackedArrayHandleMode Mode { get; }

	// Token: 0x1700130B RID: 4875
	T this[int i] { get; set; }

	// Token: 0x06009F55 RID: 40789
	void Flush();
}
