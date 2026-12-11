using System;
using System.Collections.Generic;

// Token: 0x02000C5A RID: 3162
public class UtilList<T> where T : class
{
	// Token: 0x170009DD RID: 2525
	// (get) Token: 0x06005FBA RID: 24506 RVA: 0x002612DA File Offset: 0x0025F4DA
	public int Capacity
	{
		get
		{
			return this.capacity;
		}
	}

	// Token: 0x170009DE RID: 2526
	// (get) Token: 0x06005FBB RID: 24507 RVA: 0x002612E2 File Offset: 0x0025F4E2
	public int Count
	{
		get
		{
			return this.count;
		}
	}

	// Token: 0x06005FBC RID: 24508 RVA: 0x002612EC File Offset: 0x0025F4EC
	public UtilList(int _capacity, T _NullValue)
	{
		this.capacity = _capacity;
		this.StartId = 0;
		this.EndId = 0;
		this.count = 0;
		this.IsStandardState = true;
		this.IsFull = false;
		this.InternArray = new T[_capacity];
		this.NullValue = _NullValue;
	}

	// Token: 0x06005FBD RID: 24509 RVA: 0x0026133C File Offset: 0x0025F53C
	public void Clear()
	{
		this.StartId = 0;
		this.EndId = 0;
		this.count = 0;
		this.IsFull = false;
		this.IsStandardState = true;
	}

	// Token: 0x06005FBE RID: 24510 RVA: 0x00261364 File Offset: 0x0025F564
	public void Add(T NewItem)
	{
		if (this.IsFull)
		{
			throw new ArgumentException("Overflow : UtilList is full");
		}
		this.InternArray[this.EndId] = NewItem;
		int num = this.EndId + 1;
		this.EndId = num;
		if (num == this.capacity)
		{
			this.EndId = 0;
			this.IsStandardState = false;
		}
		if (this.EndId == this.StartId)
		{
			this.IsFull = true;
		}
		this.count++;
	}

	// Token: 0x06005FBF RID: 24511 RVA: 0x002613E0 File Offset: 0x0025F5E0
	public T Peek()
	{
		return this.InternArray[this.StartId];
	}

	// Token: 0x06005FC0 RID: 24512 RVA: 0x002613F4 File Offset: 0x0025F5F4
	public T Dequeue()
	{
		if (this.StartId == this.EndId && !this.IsFull)
		{
			throw new ArgumentException("UtilList is EMPTY");
		}
		int startId = this.StartId;
		this.StartId++;
		if (this.StartId == this.capacity)
		{
			this.StartId = 0;
			this.IsStandardState = true;
		}
		this.IsFull = false;
		this.count--;
		return this.InternArray[startId];
	}

	// Token: 0x06005FC1 RID: 24513 RVA: 0x00261474 File Offset: 0x0025F674
	public void RemoveNFirst(int N)
	{
		if (this.count < N)
		{
			throw new ArgumentException("UtilList Out of range");
		}
		this.StartId += N;
		if (this.StartId >= this.capacity)
		{
			this.StartId -= this.capacity;
			this.IsStandardState = true;
		}
		this.count -= N;
		this.IsFull = this.count == this.capacity;
	}

	// Token: 0x06005FC2 RID: 24514 RVA: 0x002614F0 File Offset: 0x0025F6F0
	public void RemoveAt(List<int> IdList)
	{
		int num = IdList.Count;
		for (int i = 0; i < num; i++)
		{
			this[IdList[i]] = this.NullValue;
		}
		num = 0;
		for (int j = 0; j < this.Count; j++)
		{
			if (this[j] != null)
			{
				this[num++] = this[j];
			}
		}
		this.count = num;
		this.EndId = this.StartId + this.count;
		if (this.EndId >= this.capacity)
		{
			this.EndId -= this.capacity;
			this.IsStandardState = false;
		}
		else
		{
			this.IsStandardState = true;
		}
		this.IsFull = this.count == this.capacity;
	}

	// Token: 0x170009DF RID: 2527
	public T this[int Id]
	{
		get
		{
			if (this.Count == 0)
			{
				throw new ArgumentException("UtilList is EMPTY");
			}
			int num = this.StartId + Id;
			if (this.IsStandardState)
			{
				if (num >= this.EndId)
				{
					throw new ArgumentException("UtilList index is out of range");
				}
			}
			else if (num >= this.capacity)
			{
				num -= this.capacity;
				if (num >= this.EndId)
				{
					throw new ArgumentException("UtilList Index is out of range");
				}
			}
			return this.InternArray[num];
		}
		set
		{
			if (this.Count == 0)
			{
				throw new ArgumentException("UtilList is EMPTY");
			}
			int num = this.StartId + Id;
			if (this.IsStandardState)
			{
				if (num >= this.EndId)
				{
					throw new ArgumentException("UtilList : Index is out of range");
				}
			}
			else if (num >= this.capacity)
			{
				num -= this.capacity;
				if (num >= this.EndId)
				{
					throw new ArgumentException("UtilList : Index is out of range");
				}
			}
			this.InternArray[num] = value;
		}
	}

	// Token: 0x04004B41 RID: 19265
	[PublicizedFrom(EAccessModifier.Private)]
	public int capacity;

	// Token: 0x04004B42 RID: 19266
	[PublicizedFrom(EAccessModifier.Private)]
	public int StartId;

	// Token: 0x04004B43 RID: 19267
	[PublicizedFrom(EAccessModifier.Private)]
	public int EndId;

	// Token: 0x04004B44 RID: 19268
	[PublicizedFrom(EAccessModifier.Private)]
	public int count;

	// Token: 0x04004B45 RID: 19269
	[PublicizedFrom(EAccessModifier.Private)]
	public bool IsStandardState;

	// Token: 0x04004B46 RID: 19270
	[PublicizedFrom(EAccessModifier.Private)]
	public bool IsFull;

	// Token: 0x04004B47 RID: 19271
	[PublicizedFrom(EAccessModifier.Private)]
	public T[] InternArray;

	// Token: 0x04004B48 RID: 19272
	[PublicizedFrom(EAccessModifier.Private)]
	public T NullValue;
}
