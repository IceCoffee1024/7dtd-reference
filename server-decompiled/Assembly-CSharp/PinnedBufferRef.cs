using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

// Token: 0x02000B89 RID: 2953
public readonly struct PinnedBufferRef<[IsUnmanaged] T> where T : struct, ValueType
{
	// Token: 0x060058DA RID: 22746 RVA: 0x0022233D File Offset: 0x0022053D
	public unsafe PinnedBufferRef(T* ptr, int length)
	{
		this.Ptr = ptr;
		this.Length = length;
	}

	// Token: 0x060058DB RID: 22747 RVA: 0x0022234D File Offset: 0x0022054D
	public unsafe Span<T> AsSpan()
	{
		return new Span<T>((void*)this.Ptr, this.Length);
	}

	// Token: 0x060058DC RID: 22748 RVA: 0x00222360 File Offset: 0x00220560
	public static implicit operator Span<T>(PinnedBufferRef<T> buffer)
	{
		return buffer.AsSpan();
	}

	// Token: 0x060058DD RID: 22749 RVA: 0x00222369 File Offset: 0x00220569
	public unsafe ReadOnlySpan<T> AsReadOnlySpan()
	{
		return new ReadOnlySpan<T>((void*)this.Ptr, this.Length);
	}

	// Token: 0x060058DE RID: 22750 RVA: 0x0022237C File Offset: 0x0022057C
	public static implicit operator ReadOnlySpan<T>(PinnedBufferRef<T> buffer)
	{
		return buffer.AsReadOnlySpan();
	}

	// Token: 0x060058DF RID: 22751 RVA: 0x00222385 File Offset: 0x00220585
	public unsafe PinnedBufferRef<byte> AsBytes()
	{
		return new PinnedBufferRef<byte>((byte*)this.Ptr, this.Length * sizeof(T));
	}

	// Token: 0x060058E0 RID: 22752 RVA: 0x0022239F File Offset: 0x0022059F
	public static implicit operator PinnedBufferRef<byte>(PinnedBufferRef<T> buffer)
	{
		return buffer.AsBytes();
	}

	// Token: 0x060058E1 RID: 22753 RVA: 0x002223A8 File Offset: 0x002205A8
	public AtomicSafeHandleScope CreateNativeArray(out NativeArray<T> array)
	{
		return MeshDataUtils.CreateNativeArray<T>(this.Ptr, this.Length, out array);
	}

	// Token: 0x040044EE RID: 17646
	[NativeDisableUnsafePtrRestriction]
	public unsafe readonly T* Ptr;

	// Token: 0x040044EF RID: 17647
	public readonly int Length;
}
