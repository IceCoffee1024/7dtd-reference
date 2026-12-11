using System;
using System.Runtime.CompilerServices;

// Token: 0x02000B86 RID: 2950
public abstract class PinnedBuffer : IDisposable
{
	// Token: 0x060058C5 RID: 22725 RVA: 0x002220BC File Offset: 0x002202BC
	public static PinnedBuffer<T> Create<[IsUnmanaged] T>(ArrayListMP<T> list, PinnedBuffer.Ownership ownership) where T : struct, ValueType
	{
		if (list == null || list.Count <= 0)
		{
			return new PinnedBuffer<T>();
		}
		switch (ownership)
		{
		case PinnedBuffer.Ownership.Pin:
			return new PinnedBuffer<T>(list.Items, list.Count);
		case PinnedBuffer.Ownership.Clone:
		{
			PinnedBuffer<T> pinnedBuffer = new PinnedBuffer<T>(list.pool, list.Count);
			list.Items.AsSpan<T>(0, list.Count).CopyTo(pinnedBuffer.AsSpan());
			return pinnedBuffer;
		}
		case PinnedBuffer.Ownership.Steal:
		{
			T[] items = list.Items;
			int count = list.Count;
			list.Items = null;
			list.Count = 0;
			return new PinnedBuffer<T>(list.pool, items, count);
		}
		default:
			throw new ArgumentOutOfRangeException("ownership", ownership, null);
		}
	}

	// Token: 0x060058C6 RID: 22726
	public abstract void Dispose();

	// Token: 0x060058C7 RID: 22727 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Protected)]
	public PinnedBuffer()
	{
	}

	// Token: 0x02000B87 RID: 2951
	public enum Ownership
	{
		// Token: 0x040044E6 RID: 17638
		Pin,
		// Token: 0x040044E7 RID: 17639
		Clone,
		// Token: 0x040044E8 RID: 17640
		Steal
	}
}
