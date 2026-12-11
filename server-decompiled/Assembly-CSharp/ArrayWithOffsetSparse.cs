using System;
using System.Collections.Generic;

// Token: 0x020013BB RID: 5051
public class ArrayWithOffsetSparse<T>
{
	// Token: 0x06009EE4 RID: 40676 RVA: 0x003C2741 File Offset: 0x003C0941
	public ArrayWithOffsetSparse(int _dimX, int _dimY, T _emptyValue)
	{
		this.DimX = _dimX;
		this.DimY = _dimY;
		this.EmptyValue = _emptyValue;
		this.myData = new Dictionary<long, T>();
		this.addX = _dimX / 2;
		this.addY = _dimY / 2;
	}

	// Token: 0x06009EE5 RID: 40677 RVA: 0x003C277B File Offset: 0x003C097B
	[PublicizedFrom(EAccessModifier.Private)]
	public long makeKey(int _x, int _y)
	{
		return (((long)(_y + this.addY) & (long)((ulong)(-1))) << 32) | ((long)(_x + this.addX) & (long)((ulong)(-1)));
	}

	// Token: 0x06009EE6 RID: 40678 RVA: 0x003C2799 File Offset: 0x003C0999
	public bool Contains(int _x, int _y)
	{
		return _x >= -this.addX && _y >= -this.addY && _x < this.addX - 1 && _y < this.addY - 1;
	}

	// Token: 0x170012F6 RID: 4854
	public virtual T this[int _x, int _y]
	{
		get
		{
			if (!this.myData.ContainsKey(this.makeKey(_x, _y)))
			{
				return this.EmptyValue;
			}
			return this.myData[this.makeKey(_x, _y)];
		}
		set
		{
			this.myData[this.makeKey(_x, _y)] = value;
		}
	}

	// Token: 0x04007896 RID: 30870
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<long, T> myData;

	// Token: 0x04007897 RID: 30871
	public T EmptyValue;

	// Token: 0x04007898 RID: 30872
	[PublicizedFrom(EAccessModifier.Private)]
	public int addX;

	// Token: 0x04007899 RID: 30873
	[PublicizedFrom(EAccessModifier.Private)]
	public int addY;

	// Token: 0x0400789A RID: 30874
	public int DimX;

	// Token: 0x0400789B RID: 30875
	public int DimY;
}
