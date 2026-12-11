using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

// Token: 0x02000CE0 RID: 3296
public struct UnsafeFixedBuffer<[IsUnmanaged] T> : IDisposable where T : struct, ValueType
{
	// Token: 0x17000A99 RID: 2713
	// (get) Token: 0x060064A9 RID: 25769 RVA: 0x0027A76C File Offset: 0x0027896C
	public unsafe int Count
	{
		get
		{
			return this.data->count;
		}
	}

	// Token: 0x17000A9A RID: 2714
	// (get) Token: 0x060064AA RID: 25770 RVA: 0x0027A779 File Offset: 0x00278979
	public bool IsCreated
	{
		get
		{
			return this.data != null;
		}
	}

	// Token: 0x060064AB RID: 25771 RVA: 0x0027A788 File Offset: 0x00278988
	public unsafe UnsafeFixedBuffer(int _capacity, AllocatorManager.AllocatorHandle _allocator)
	{
		this.data = AllocatorManager.Allocate<UnsafeFixedBuffer<T>.Data>(_allocator, 1);
		this.data->buffer = AllocatorManager.Allocate<T>(_allocator, _capacity);
		this.data->count = 0;
		this.capacity = _capacity;
		this.allocator = _allocator;
	}

	// Token: 0x060064AC RID: 25772 RVA: 0x0027A7C4 File Offset: 0x002789C4
	public unsafe void AddThreadSafe(T item)
	{
		int count;
		for (;;)
		{
			count = this.data->count;
			int num = this.data->count + 1;
			if (num > this.capacity)
			{
				break;
			}
			if (Interlocked.CompareExchange(ref this.data->count, num, count) == count)
			{
				goto Block_1;
			}
		}
		throw new IndexOutOfRangeException(string.Format("Index {0} is outside the UnsafeFixedBuffer capacity {1}", count, this.capacity));
		Block_1:
		UnsafeUtility.WriteArrayElement<T>((void*)this.data->buffer, count, item);
	}

	// Token: 0x060064AD RID: 25773 RVA: 0x0027A83C File Offset: 0x00278A3C
	public unsafe void Clear()
	{
		this.data->count = 0;
	}

	// Token: 0x060064AE RID: 25774 RVA: 0x0027A84A File Offset: 0x00278A4A
	public unsafe NativeArray<T> AsNativeArray()
	{
		return NativeArrayUnsafeUtility.ConvertExistingDataToNativeArray<T>((void*)this.data->buffer, this.data->count, Allocator.Invalid);
	}

	// Token: 0x060064AF RID: 25775 RVA: 0x0027A868 File Offset: 0x00278A68
	public unsafe void Dispose()
	{
		if (this.data != null)
		{
			AllocatorManager.Free<T>(this.allocator, this.data->buffer, this.capacity);
			AllocatorManager.Free<UnsafeFixedBuffer<T>.Data>(this.allocator, this.data, 1);
			this.data = null;
		}
	}

	// Token: 0x060064B0 RID: 25776 RVA: 0x0027A8B5 File Offset: 0x00278AB5
	public int CalculateOwnedBytes()
	{
		return UnsafeUtility.SizeOf<UnsafeFixedBuffer<T>>() + CollectionHelper.Align(this.capacity * UnsafeUtility.SizeOf<T>(), UnsafeUtility.AlignOf<T>());
	}

	// Token: 0x04004E94 RID: 20116
	[NativeDisableUnsafePtrRestriction]
	[PublicizedFrom(EAccessModifier.Private)]
	public unsafe UnsafeFixedBuffer<T>.Data* data;

	// Token: 0x04004E95 RID: 20117
	[PublicizedFrom(EAccessModifier.Private)]
	public int capacity;

	// Token: 0x04004E96 RID: 20118
	[PublicizedFrom(EAccessModifier.Private)]
	public AllocatorManager.AllocatorHandle allocator;

	// Token: 0x02000CE1 RID: 3297
	[PublicizedFrom(EAccessModifier.Private)]
	public struct Data
	{
		// Token: 0x04004E97 RID: 20119
		public unsafe T* buffer;

		// Token: 0x04004E98 RID: 20120
		public int count;
	}
}
