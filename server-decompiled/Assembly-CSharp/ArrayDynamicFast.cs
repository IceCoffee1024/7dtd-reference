using System;
using System.Collections.Generic;

// Token: 0x020013B8 RID: 5048
public class ArrayDynamicFast<T>
{
	// Token: 0x06009ECE RID: 40654 RVA: 0x003C21DF File Offset: 0x003C03DF
	public ArrayDynamicFast(int _size)
	{
		this.Size = _size;
		this.Data = new T[_size];
		this.DataAvail = new bool[_size];
		this.Count = 0;
	}

	// Token: 0x06009ECF RID: 40655 RVA: 0x003C2210 File Offset: 0x003C0410
	public int Contains(T _v)
	{
		if (this.Count == 0)
		{
			return -1;
		}
		if (_v == null)
		{
			for (int i = 0; i < this.Data.Length; i++)
			{
				if (this.DataAvail[i] && this.Data[i] == null)
				{
					return i;
				}
			}
		}
		else
		{
			EqualityComparer<T> @default = EqualityComparer<T>.Default;
			for (int j = 0; j < this.Data.Length; j++)
			{
				if (this.DataAvail[j] && @default.Equals(this.Data[j], _v))
				{
					return j;
				}
			}
		}
		return -1;
	}

	// Token: 0x06009ED0 RID: 40656 RVA: 0x003C22A0 File Offset: 0x003C04A0
	public void Clear()
	{
		for (int i = 0; i < this.Data.Length; i++)
		{
			this.DataAvail[i] = false;
		}
	}

	// Token: 0x06009ED1 RID: 40657 RVA: 0x003C22CC File Offset: 0x003C04CC
	public void Add(int _idx, T _texId)
	{
		if (_idx == -1)
		{
			for (int i = 0; i < this.Size; i++)
			{
				if (!this.DataAvail[i])
				{
					_idx = i;
					break;
				}
			}
		}
		if (_idx == -1)
		{
			return;
		}
		this.Data[_idx] = _texId;
		this.DataAvail[_idx] = true;
		this.Count++;
	}

	// Token: 0x04007886 RID: 30854
	public T[] Data;

	// Token: 0x04007887 RID: 30855
	public bool[] DataAvail;

	// Token: 0x04007888 RID: 30856
	public int Count;

	// Token: 0x04007889 RID: 30857
	public int Size;
}
