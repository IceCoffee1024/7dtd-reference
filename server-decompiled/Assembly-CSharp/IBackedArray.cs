using System;
using System.Runtime.CompilerServices;

// Token: 0x020013C9 RID: 5065
public interface IBackedArray<[IsUnmanaged] T> : IDisposable where T : struct, ValueType
{
	// Token: 0x17001307 RID: 4871
	// (get) Token: 0x06009F48 RID: 40776
	int Length { get; }

	// Token: 0x06009F49 RID: 40777
	IBackedArrayHandle GetMemory(int start, int length, out Memory<T> memory);

	// Token: 0x06009F4A RID: 40778
	IBackedArrayHandle GetReadOnlyMemory(int start, int length, out ReadOnlyMemory<T> memory);

	// Token: 0x06009F4B RID: 40779
	unsafe IBackedArrayHandle GetMemoryUnsafe(int start, int length, out T* arrayPtr);

	// Token: 0x06009F4C RID: 40780
	unsafe IBackedArrayHandle GetReadOnlyMemoryUnsafe(int start, int length, out T* arrayPtr);

	// Token: 0x06009F4D RID: 40781
	IBackedArrayHandle GetSpan(int start, int length, out Span<T> span);

	// Token: 0x06009F4E RID: 40782
	IBackedArrayHandle GetReadOnlySpan(int start, int length, out ReadOnlySpan<T> span);
}
