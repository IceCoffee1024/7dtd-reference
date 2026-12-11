using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// Token: 0x02000B1E RID: 2846
public struct TextureFullArray : IEquatable<TextureFullArray>
{
	// Token: 0x1700093B RID: 2363
	public unsafe long this[int index]
	{
		get
		{
			if (index < 0 || index >= 1)
			{
				throw new IndexOutOfRangeException(string.Format("Index {0} is outside of the valid range of min: 0, max: {1}.", index, 1));
			}
			return *((ref this.values.FixedElementField) + (IntPtr)index * 8);
		}
		set
		{
			if (index < 0 || index >= 1)
			{
				throw new IndexOutOfRangeException(string.Format("Index {0} is outside of the valid range of min: 0, max: {1}.", index, 1));
			}
			*((ref this.values.FixedElementField) + (IntPtr)index * 8) = value;
		}
	}

	// Token: 0x06005455 RID: 21589 RVA: 0x002061BF File Offset: 0x002043BF
	public TextureFullArray(long _fillValue)
	{
		this.Fill(_fillValue);
	}

	// Token: 0x1700093C RID: 2364
	// (get) Token: 0x06005456 RID: 21590 RVA: 0x002061C8 File Offset: 0x002043C8
	public static TextureFullArray Default
	{
		get
		{
			return TextureFullArray._default;
		}
	}

	// Token: 0x06005457 RID: 21591 RVA: 0x002061D0 File Offset: 0x002043D0
	public unsafe void Fill(long _fillValue)
	{
		for (int i = 0; i < 1; i++)
		{
			*((ref this.values.FixedElementField) + (IntPtr)i * 8) = _fillValue;
		}
	}

	// Token: 0x1700093D RID: 2365
	// (get) Token: 0x06005458 RID: 21592 RVA: 0x002061FB File Offset: 0x002043FB
	public bool IsDefault
	{
		get
		{
			return this.Equals(TextureFullArray._default);
		}
	}

	// Token: 0x06005459 RID: 21593 RVA: 0x00206208 File Offset: 0x00204408
	public unsafe void Read(PooledBinaryReader _br, int count = 1)
	{
		int i;
		for (i = 0; i < count; i++)
		{
			long num = _br.ReadInt64();
			if (i < 1)
			{
				*((ref this.values.FixedElementField) + (IntPtr)i * 8) = num;
			}
		}
		while (i < 1)
		{
			*((ref this.values.FixedElementField) + (IntPtr)i * 8) = this.values.FixedElementField;
			i++;
		}
	}

	// Token: 0x0600545A RID: 21594 RVA: 0x00206268 File Offset: 0x00204468
	public unsafe void Write(PooledBinaryWriter _bw)
	{
		for (int i = 0; i < 1; i++)
		{
			_bw.Write(*((ref this.values.FixedElementField) + (IntPtr)i * 8));
		}
	}

	// Token: 0x0600545B RID: 21595 RVA: 0x00206298 File Offset: 0x00204498
	public unsafe bool Equals(TextureFullArray other)
	{
		for (int i = 0; i < 1; i++)
		{
			if (*((ref this.values.FixedElementField) + (IntPtr)i * 8) != *((ref other.values.FixedElementField) + (IntPtr)i * 8))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600545C RID: 21596 RVA: 0x002062DC File Offset: 0x002044DC
	public override bool Equals(object obj)
	{
		if (obj is TextureFullArray)
		{
			TextureFullArray textureFullArray = (TextureFullArray)obj;
			return this.Equals(textureFullArray);
		}
		return false;
	}

	// Token: 0x0600545D RID: 21597 RVA: 0x00206304 File Offset: 0x00204504
	public override int GetHashCode()
	{
		int num = 17;
		for (int i = 0; i < 1; i++)
		{
			num = num * 31 + ((ref this.values.FixedElementField) + (IntPtr)i * 8).GetHashCode();
		}
		return num;
	}

	// Token: 0x0600545E RID: 21598 RVA: 0x0020633C File Offset: 0x0020453C
	public static bool operator ==(TextureFullArray left, TextureFullArray right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600545F RID: 21599 RVA: 0x00206346 File Offset: 0x00204546
	public static bool operator !=(TextureFullArray left, TextureFullArray right)
	{
		return !left.Equals(right);
	}

	// Token: 0x04004206 RID: 16902
	[FixedBuffer(typeof(long), 1)]
	[PublicizedFrom(EAccessModifier.Private)]
	public TextureFullArray.<values>e__FixedBuffer values;

	// Token: 0x04004207 RID: 16903
	public static readonly TextureFullArray _default = new TextureFullArray(0L);

	// Token: 0x02000B1F RID: 2847
	[CompilerGenerated]
	[UnsafeValueType]
	[StructLayout(LayoutKind.Sequential, Size = 8)]
	public struct <values>e__FixedBuffer
	{
		// Token: 0x04004208 RID: 16904
		public long FixedElementField;
	}
}
