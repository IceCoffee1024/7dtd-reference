using System;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

// Token: 0x02000CDF RID: 3295
public struct UnsafeChunkXZMap<[IsUnmanaged] T> : IDisposable where T : struct, ValueType
{
	// Token: 0x17000A98 RID: 2712
	// (get) Token: 0x060064A0 RID: 25760 RVA: 0x0027A674 File Offset: 0x00278874
	public bool IsCreated
	{
		get
		{
			return this.map != null;
		}
	}

	// Token: 0x060064A1 RID: 25761 RVA: 0x0027A683 File Offset: 0x00278883
	public UnsafeChunkXZMap(AllocatorManager.AllocatorHandle _allocator)
	{
		this.allocator = _allocator;
		this.map = AllocatorManager.Allocate<T>(_allocator, 256);
	}

	// Token: 0x060064A2 RID: 25762 RVA: 0x0027A69D File Offset: 0x0027889D
	public unsafe T Get(int _x, int _z)
	{
		return this.map[(IntPtr)UnsafeChunkXZMap<T>.GetMapIndex(_x, _z) * (IntPtr)sizeof(T) / (IntPtr)sizeof(T)];
	}

	// Token: 0x060064A3 RID: 25763 RVA: 0x0027A6BA File Offset: 0x002788BA
	public unsafe void Set(int _x, int _z, T value)
	{
		this.map[(IntPtr)UnsafeChunkXZMap<T>.GetMapIndex(_x, _z) * (IntPtr)sizeof(T) / (IntPtr)sizeof(T)] = value;
	}

	// Token: 0x060064A4 RID: 25764 RVA: 0x0027A6D8 File Offset: 0x002788D8
	public unsafe void Clear()
	{
		if (this.map != null)
		{
			UnsafeUtility.MemClear((void*)this.map, (long)(256 * UnsafeUtility.SizeOf<T>()));
		}
	}

	// Token: 0x060064A5 RID: 25765 RVA: 0x0027A6FB File Offset: 0x002788FB
	public void Dispose()
	{
		if (this.map != null)
		{
			AllocatorManager.Free<T>(this.allocator, this.map, 256);
		}
	}

	// Token: 0x060064A6 RID: 25766 RVA: 0x0027A720 File Offset: 0x00278920
	public int CalculateOwnedBytes()
	{
		int num = UnsafeUtility.SizeOf<UnsafeChunkXZMap<T>>();
		if (this.map != null)
		{
			num += CollectionHelper.Align(256 * UnsafeUtility.SizeOf<T>(), UnsafeUtility.AlignOf<T>());
		}
		return num;
	}

	// Token: 0x060064A7 RID: 25767 RVA: 0x0027A756 File Offset: 0x00278956
	public static int GetMapIndex(int _x, int _z)
	{
		return _x + 16 * _z;
	}

	// Token: 0x060064A8 RID: 25768 RVA: 0x0027A75E File Offset: 0x0027895E
	public static void GetMapCoords(int _index, out int _x, out int _z)
	{
		_z = _index / 16;
		_x = _index % 16;
	}

	// Token: 0x04004E91 RID: 20113
	public const int MAP_SIZE = 256;

	// Token: 0x04004E92 RID: 20114
	[NativeDisableUnsafePtrRestriction]
	[PublicizedFrom(EAccessModifier.Private)]
	public unsafe T* map;

	// Token: 0x04004E93 RID: 20115
	[PublicizedFrom(EAccessModifier.Private)]
	public AllocatorManager.AllocatorHandle allocator;
}
