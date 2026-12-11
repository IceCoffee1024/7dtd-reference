using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

// Token: 0x02000B88 RID: 2952
public sealed class PinnedBuffer<[IsUnmanaged] T> : PinnedBuffer where T : struct, ValueType
{
	// Token: 0x060058C8 RID: 22728 RVA: 0x00222170 File Offset: 0x00220370
	public PinnedBuffer(MemoryPooledArray<T> pool, int length)
	{
		if (length <= 0)
		{
			this.InitBuffer(Array.Empty<T>(), 0);
			return;
		}
		this.m_pool = pool;
		this.m_poolArray = this.m_pool.Alloc(length);
		this.InitBuffer(this.m_poolArray, length);
	}

	// Token: 0x060058C9 RID: 22729 RVA: 0x002221AF File Offset: 0x002203AF
	public PinnedBuffer()
	{
		this.InitBuffer(Array.Empty<T>(), 0);
	}

	// Token: 0x060058CA RID: 22730 RVA: 0x002221C3 File Offset: 0x002203C3
	public PinnedBuffer(int length)
	{
		if (length <= 0)
		{
			this.InitBuffer(Array.Empty<T>(), 0);
			return;
		}
		this.InitBuffer(new T[length], length);
	}

	// Token: 0x060058CB RID: 22731 RVA: 0x002221E9 File Offset: 0x002203E9
	public PinnedBuffer(T[] buffer, int length)
	{
		if (length <= 0)
		{
			this.InitBuffer(Array.Empty<T>(), 0);
			return;
		}
		this.InitBuffer(buffer, length);
	}

	// Token: 0x060058CC RID: 22732 RVA: 0x0022220A File Offset: 0x0022040A
	public PinnedBuffer(MemoryPooledArray<T> pool, T[] poolArray, int length)
	{
		this.m_pool = pool;
		this.m_poolArray = poolArray;
		this.InitBuffer(poolArray, length);
	}

	// Token: 0x060058CD RID: 22733 RVA: 0x00222228 File Offset: 0x00220428
	[PublicizedFrom(EAccessModifier.Private)]
	public unsafe void InitBuffer(T[] buffer, int length)
	{
		this.m_ptr = (T*)UnsafeUtility.PinGCArrayAndGetDataAddress(buffer, out this.m_gcHandle);
		this.m_length = length;
	}

	// Token: 0x060058CE RID: 22734 RVA: 0x00222244 File Offset: 0x00220444
	public override void Dispose()
	{
		this.m_length = 0;
		this.m_ptr = null;
		if (this.m_gcHandle > 0UL)
		{
			UnsafeUtility.ReleaseGCObject(this.m_gcHandle);
			this.m_gcHandle = 0UL;
		}
		if (this.m_pool != null)
		{
			this.m_pool.Free(this.m_poolArray);
			this.m_pool = null;
		}
		this.m_poolArray = null;
	}

	// Token: 0x17000974 RID: 2420
	// (get) Token: 0x060058CF RID: 22735 RVA: 0x002222A4 File Offset: 0x002204A4
	public unsafe T* Ptr
	{
		get
		{
			return this.m_ptr;
		}
	}

	// Token: 0x17000975 RID: 2421
	// (get) Token: 0x060058D0 RID: 22736 RVA: 0x002222AC File Offset: 0x002204AC
	public int Length
	{
		get
		{
			return this.m_length;
		}
	}

	// Token: 0x060058D1 RID: 22737 RVA: 0x002222B4 File Offset: 0x002204B4
	public PinnedBufferRef<T> AsRef()
	{
		return new PinnedBufferRef<T>(this.m_ptr, this.m_length);
	}

	// Token: 0x060058D2 RID: 22738 RVA: 0x002222C7 File Offset: 0x002204C7
	public static implicit operator PinnedBufferRef<T>(PinnedBuffer<T> buffer)
	{
		return buffer.AsRef();
	}

	// Token: 0x060058D3 RID: 22739 RVA: 0x002222D0 File Offset: 0x002204D0
	public PinnedBufferRef<byte> AsBytes()
	{
		return this.AsRef().AsBytes();
	}

	// Token: 0x060058D4 RID: 22740 RVA: 0x002222EB File Offset: 0x002204EB
	public static implicit operator PinnedBufferRef<byte>(PinnedBuffer<T> buffer)
	{
		return buffer.AsBytes();
	}

	// Token: 0x060058D5 RID: 22741 RVA: 0x002222F3 File Offset: 0x002204F3
	public unsafe Span<T> AsSpan()
	{
		return new Span<T>((void*)this.m_ptr, this.m_length);
	}

	// Token: 0x060058D6 RID: 22742 RVA: 0x00222306 File Offset: 0x00220506
	public static implicit operator Span<T>(PinnedBuffer<T> buffer)
	{
		return buffer.AsSpan();
	}

	// Token: 0x060058D7 RID: 22743 RVA: 0x0022230E File Offset: 0x0022050E
	public unsafe ReadOnlySpan<T> AsReadOnlySpan()
	{
		return new ReadOnlySpan<T>((void*)this.m_ptr, this.m_length);
	}

	// Token: 0x060058D8 RID: 22744 RVA: 0x00222321 File Offset: 0x00220521
	public static implicit operator ReadOnlySpan<T>(PinnedBuffer<T> buffer)
	{
		return buffer.AsReadOnlySpan();
	}

	// Token: 0x060058D9 RID: 22745 RVA: 0x00222329 File Offset: 0x00220529
	public AtomicSafeHandleScope CreateNativeArray(out NativeArray<T> array)
	{
		return MeshDataUtils.CreateNativeArray<T>(this.m_ptr, this.m_length, out array);
	}

	// Token: 0x040044E9 RID: 17641
	[PublicizedFrom(EAccessModifier.Private)]
	public MemoryPooledArray<T> m_pool;

	// Token: 0x040044EA RID: 17642
	[PublicizedFrom(EAccessModifier.Private)]
	public T[] m_poolArray;

	// Token: 0x040044EB RID: 17643
	[PublicizedFrom(EAccessModifier.Private)]
	public unsafe T* m_ptr;

	// Token: 0x040044EC RID: 17644
	[PublicizedFrom(EAccessModifier.Private)]
	public int m_length;

	// Token: 0x040044ED RID: 17645
	[PublicizedFrom(EAccessModifier.Private)]
	public ulong m_gcHandle;
}
