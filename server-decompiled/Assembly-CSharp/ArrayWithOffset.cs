using System;

// Token: 0x020013BA RID: 5050
public class ArrayWithOffset<T>
{
	// Token: 0x06009EDD RID: 40669 RVA: 0x0000640C File Offset: 0x0000460C
	public ArrayWithOffset()
	{
	}

	// Token: 0x06009EDE RID: 40670 RVA: 0x003C25CA File Offset: 0x003C07CA
	public ArrayWithOffset(int _dimX, int _dimY)
		: this(_dimX, _dimY, 0, 0)
	{
	}

	// Token: 0x06009EDF RID: 40671 RVA: 0x003C25D8 File Offset: 0x003C07D8
	public ArrayWithOffset(int _dimX, int _dimY, int _addXOffs, int _addYOffs)
	{
		this.DimX = _dimX;
		this.DimY = _dimY;
		this.data = new T[_dimX, _dimY];
		this.sizeXHalf = _dimX / 2;
		this.sizeYHalf = _dimY / 2;
		this.MinPos = new Vector2i(-this.sizeXHalf - _addXOffs, -this.sizeYHalf - _addYOffs);
		this.MaxPos = new Vector2i(this.sizeXHalf - _addXOffs - 1, this.sizeYHalf - _addYOffs - 1);
		this.addXOffs = _addXOffs + this.sizeXHalf;
		this.addYOffs = _addYOffs + this.sizeXHalf;
	}

	// Token: 0x170012F5 RID: 4853
	public virtual T this[int _x, int _y]
	{
		get
		{
			return this.data[_x + this.addXOffs, _y + this.addYOffs];
		}
		set
		{
			this.data[_x + this.addXOffs, _y + this.addYOffs] = value;
		}
	}

	// Token: 0x06009EE2 RID: 40674 RVA: 0x003C26AE File Offset: 0x003C08AE
	public bool Contains(int _x, int _y)
	{
		return _x >= this.MinPos.x && _y >= this.MinPos.y && _x < this.MaxPos.x && _y < this.MaxPos.y;
	}

	// Token: 0x06009EE3 RID: 40675 RVA: 0x003C26EC File Offset: 0x003C08EC
	public void CopyInto(ArrayWithOffset<T> _other)
	{
		for (int i = 0; i < this.data.GetLength(0); i++)
		{
			for (int j = 0; j < this.data.GetLength(1); j++)
			{
				_other.data[i, j] = this.data[i, j];
			}
		}
	}

	// Token: 0x0400788D RID: 30861
	[PublicizedFrom(EAccessModifier.Private)]
	public T[,] data;

	// Token: 0x0400788E RID: 30862
	[PublicizedFrom(EAccessModifier.Private)]
	public int sizeXHalf;

	// Token: 0x0400788F RID: 30863
	[PublicizedFrom(EAccessModifier.Private)]
	public int sizeYHalf;

	// Token: 0x04007890 RID: 30864
	[PublicizedFrom(EAccessModifier.Private)]
	public int addXOffs;

	// Token: 0x04007891 RID: 30865
	[PublicizedFrom(EAccessModifier.Private)]
	public int addYOffs;

	// Token: 0x04007892 RID: 30866
	public int DimX;

	// Token: 0x04007893 RID: 30867
	public int DimY;

	// Token: 0x04007894 RID: 30868
	public Vector2i MinPos;

	// Token: 0x04007895 RID: 30869
	public Vector2i MaxPos;
}
