using System;
using System.Runtime.CompilerServices;

// Token: 0x020013B7 RID: 5047
public class Array3DWithOffset<T>
{
	// Token: 0x06009EC8 RID: 40648 RVA: 0x0000640C File Offset: 0x0000460C
	public Array3DWithOffset()
	{
	}

	// Token: 0x06009EC9 RID: 40649 RVA: 0x003C20DC File Offset: 0x003C02DC
	public Array3DWithOffset(int _dimX, int _dimY, int _dimZ)
	{
		this.DimX = _dimX;
		this.DimY = _dimY;
		this.DimZ = _dimZ;
		this.data = new T[_dimX * _dimY * _dimZ];
		this.addX = _dimX / 2;
		this.addY = _dimY / 2;
		this.addZ = _dimZ / 2;
	}

	// Token: 0x06009ECA RID: 40650 RVA: 0x003C212F File Offset: 0x003C032F
	[PublicizedFrom(EAccessModifier.Protected)]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int GetIndex(int _x, int _y, int _z)
	{
		return _x + this.addX + (_z + this.addZ) * this.DimX + (_y + this.addY) * this.DimZ * this.DimX;
	}

	// Token: 0x170012F3 RID: 4851
	public virtual T this[int _x, int _y, int _z]
	{
		get
		{
			return this.data[this.GetIndex(_x, _y, _z)];
		}
		set
		{
			this.data[this.GetIndex(_x, _y, _z)] = value;
		}
	}

	// Token: 0x06009ECD RID: 40653 RVA: 0x003C2190 File Offset: 0x003C0390
	public bool Contains(int _x, int _y, int _z)
	{
		return _x >= -this.addX && _y >= -this.addY && _x < this.addX - 1 && _y < this.addY - 1 && _z < this.addZ - 1 && _z < this.addZ - 1;
	}

	// Token: 0x0400787F RID: 30847
	[PublicizedFrom(EAccessModifier.Protected)]
	public T[] data;

	// Token: 0x04007880 RID: 30848
	[PublicizedFrom(EAccessModifier.Protected)]
	public int addX;

	// Token: 0x04007881 RID: 30849
	[PublicizedFrom(EAccessModifier.Protected)]
	public int addY;

	// Token: 0x04007882 RID: 30850
	[PublicizedFrom(EAccessModifier.Protected)]
	public int addZ;

	// Token: 0x04007883 RID: 30851
	public int DimX;

	// Token: 0x04007884 RID: 30852
	public int DimY;

	// Token: 0x04007885 RID: 30853
	public int DimZ;
}
