using System;
using System.Collections.Generic;

// Token: 0x020013E4 RID: 5092
public class BucketHashSetList
{
	// Token: 0x06009FFF RID: 40959 RVA: 0x003C7AAF File Offset: 0x003C5CAF
	public BucketHashSetList()
	{
		this.buckets = new OptimizedList<HashSetLong>(4);
	}

	// Token: 0x0600A000 RID: 40960 RVA: 0x003C7ADC File Offset: 0x003C5CDC
	public BucketHashSetList(int _noBuckets)
	{
		this.buckets = new OptimizedList<HashSetLong>(_noBuckets);
		for (int i = 0; i < _noBuckets; i++)
		{
			this.buckets.Add(new HashSetLong());
		}
	}

	// Token: 0x0600A001 RID: 40961 RVA: 0x003C7B2D File Offset: 0x003C5D2D
	public void Add(int _bucketIdx, long _value)
	{
		this.buckets.array[_bucketIdx].Add(_value);
	}

	// Token: 0x0600A002 RID: 40962 RVA: 0x003C7B43 File Offset: 0x003C5D43
	public void Add(int _bucketIdx, HashSetLong _otherBucket)
	{
		this.buckets.array[_bucketIdx].UnionWithHashSetLong(_otherBucket);
	}

	// Token: 0x0600A003 RID: 40963 RVA: 0x003C7B58 File Offset: 0x003C5D58
	public bool Contains(long _value)
	{
		if (!this.IsRecalc)
		{
			return false;
		}
		for (int i = 0; i < this.buckets.Count; i++)
		{
			if (this.buckets.array[i].Contains(_value))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600A004 RID: 40964 RVA: 0x003C7BA0 File Offset: 0x003C5DA0
	public void Remove(long _value)
	{
		this.list.Remove(_value);
		for (int i = 0; i < this.buckets.Count; i++)
		{
			if (this.buckets.array[i].Contains(_value))
			{
				this.buckets.array[i].Remove(_value);
				return;
			}
		}
	}

	// Token: 0x0600A005 RID: 40965 RVA: 0x003C7BFC File Offset: 0x003C5DFC
	public void Clear()
	{
		for (int i = 0; i < this.buckets.Count; i++)
		{
			this.buckets.array[i].Clear();
		}
		this.list.Clear();
		this.IsRecalc = false;
	}

	// Token: 0x0600A006 RID: 40966 RVA: 0x003C7C44 File Offset: 0x003C5E44
	public void ExceptTarget(HashSetLong hash)
	{
		if (!this.IsRecalc)
		{
			return;
		}
		for (int i = 0; i < this.buckets.Count; i++)
		{
			hash.ExceptWithHashSetLong(this.buckets.array[i]);
		}
	}

	// Token: 0x0600A007 RID: 40967 RVA: 0x003C7C84 File Offset: 0x003C5E84
	public void RecalcHashSetList()
	{
		this.list.Clear();
		this.elementsInList.Clear();
		this.IsRecalc = true;
		for (int i = 0; i < this.buckets.Count; i++)
		{
			foreach (long num in this.buckets.array[i])
			{
				if (this.elementsInList.Add(num))
				{
					this.list.Add(num);
				}
			}
		}
	}

	// Token: 0x0600A008 RID: 40968 RVA: 0x003C7D24 File Offset: 0x003C5F24
	public BucketHashSetList Clone()
	{
		BucketHashSetList bucketHashSetList = new BucketHashSetList(this.buckets.Count);
		for (int i = 0; i < this.buckets.Count; i++)
		{
			bucketHashSetList.buckets.array[i].UnionWithHashSetLong(this.buckets.array[i]);
		}
		return bucketHashSetList;
	}

	// Token: 0x04007928 RID: 31016
	public List<long> list = new List<long>();

	// Token: 0x04007929 RID: 31017
	[PublicizedFrom(EAccessModifier.Private)]
	public HashSet<long> elementsInList = new HashSet<long>();

	// Token: 0x0400792A RID: 31018
	public OptimizedList<HashSetLong> buckets;

	// Token: 0x0400792B RID: 31019
	public bool IsRecalc;
}
