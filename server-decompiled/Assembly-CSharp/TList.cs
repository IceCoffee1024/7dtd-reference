using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;

// Token: 0x02001509 RID: 5385
public class TList<T> : ICollection<T>, IEnumerable<T>, IEnumerable
{
	// Token: 0x170013EF RID: 5103
	// (get) Token: 0x0600A882 RID: 43138 RVA: 0x003ED6D4 File Offset: 0x003EB8D4
	// (set) Token: 0x0600A883 RID: 43139 RVA: 0x003ED6E4 File Offset: 0x003EB8E4
	public bool Disposed
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return Thread.VolatileRead(ref this.m_Disposed) == 1;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			Thread.VolatileWrite(ref this.m_Disposed, value ? 1 : 0);
		}
	}

	// Token: 0x0600A884 RID: 43140 RVA: 0x003ED6F8 File Offset: 0x003EB8F8
	public TList()
	{
		this.m_TList = new List<T>();
	}

	// Token: 0x0600A885 RID: 43141 RVA: 0x003ED716 File Offset: 0x003EB916
	public TList(int capacity)
	{
		this.m_TList = new List<T>(capacity);
	}

	// Token: 0x0600A886 RID: 43142 RVA: 0x003ED735 File Offset: 0x003EB935
	public TList(IEnumerable<T> collection)
	{
		this.m_TList = new List<T>(collection);
	}

	// Token: 0x0600A887 RID: 43143 RVA: 0x003ED754 File Offset: 0x003EB954
	public IEnumerator GetEnumerator()
	{
		this.LockList.EnterReadLock();
		List<T> list;
		try
		{
			list = new List<T>(this.m_TList);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		foreach (T t in list)
		{
			yield return t;
		}
		List<T>.Enumerator enumerator = default(List<T>.Enumerator);
		yield break;
		yield break;
	}

	// Token: 0x0600A888 RID: 43144 RVA: 0x003ED763 File Offset: 0x003EB963
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator()
	{
		this.LockList.EnterReadLock();
		List<T> list;
		try
		{
			list = new List<T>(this.m_TList);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		foreach (T t in list)
		{
			yield return t;
		}
		List<T>.Enumerator enumerator = default(List<T>.Enumerator);
		yield break;
		yield break;
	}

	// Token: 0x0600A889 RID: 43145 RVA: 0x003ED772 File Offset: 0x003EB972
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600A88A RID: 43146 RVA: 0x003ED781 File Offset: 0x003EB981
	[PublicizedFrom(EAccessModifier.Private)]
	public void Dispose(bool disposing)
	{
		if (this.Disposed)
		{
			return;
		}
		this.Disposed = true;
	}

	// Token: 0x0600A88B RID: 43147 RVA: 0x003ED798 File Offset: 0x003EB998
	[PublicizedFrom(EAccessModifier.Protected)]
	public ~TList()
	{
		this.Dispose(false);
	}

	// Token: 0x0600A88C RID: 43148 RVA: 0x003ED7C8 File Offset: 0x003EB9C8
	public void Add(T item)
	{
		this.LockList.EnterWriteLock();
		try
		{
			this.m_TList.Add(item);
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
	}

	// Token: 0x0600A88D RID: 43149 RVA: 0x003ED80C File Offset: 0x003EBA0C
	public void AddRange(IEnumerable<T> collection)
	{
		this.LockList.EnterWriteLock();
		try
		{
			this.m_TList.AddRange(collection);
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
	}

	// Token: 0x0600A88E RID: 43150 RVA: 0x003ED850 File Offset: 0x003EBA50
	public bool AddIfNotExist(T item)
	{
		this.LockList.EnterWriteLock();
		bool flag;
		try
		{
			if (this.m_TList.Contains(item))
			{
				flag = false;
			}
			else
			{
				this.m_TList.Add(item);
				flag = true;
			}
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
		return flag;
	}

	// Token: 0x0600A88F RID: 43151 RVA: 0x003ED8A8 File Offset: 0x003EBAA8
	public ReadOnlyCollection<T> AsReadOnly()
	{
		this.LockList.EnterReadLock();
		ReadOnlyCollection<T> readOnlyCollection;
		try
		{
			readOnlyCollection = this.m_TList.AsReadOnly();
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return readOnlyCollection;
	}

	// Token: 0x0600A890 RID: 43152 RVA: 0x003ED8EC File Offset: 0x003EBAEC
	public int BinarySearch(T item)
	{
		this.LockList.EnterReadLock();
		int num;
		try
		{
			num = this.m_TList.BinarySearch(item);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return num;
	}

	// Token: 0x0600A891 RID: 43153 RVA: 0x003ED930 File Offset: 0x003EBB30
	public int BinarySearch(T item, IComparer<T> comparer)
	{
		this.LockList.EnterReadLock();
		int num;
		try
		{
			num = this.m_TList.BinarySearch(item, comparer);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return num;
	}

	// Token: 0x0600A892 RID: 43154 RVA: 0x003ED978 File Offset: 0x003EBB78
	public int BinarySearch(int index, int count, T item, IComparer<T> comparer)
	{
		this.LockList.EnterReadLock();
		int num;
		try
		{
			num = this.m_TList.BinarySearch(index, count, item, comparer);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return num;
	}

	// Token: 0x170013F0 RID: 5104
	// (get) Token: 0x0600A893 RID: 43155 RVA: 0x003ED9C0 File Offset: 0x003EBBC0
	// (set) Token: 0x0600A894 RID: 43156 RVA: 0x003EDA04 File Offset: 0x003EBC04
	public int Capacity
	{
		get
		{
			this.LockList.EnterReadLock();
			int capacity;
			try
			{
				capacity = this.m_TList.Capacity;
			}
			finally
			{
				this.LockList.ExitReadLock();
			}
			return capacity;
		}
		set
		{
			this.LockList.EnterWriteLock();
			try
			{
				this.m_TList.Capacity = value;
			}
			finally
			{
				this.LockList.ExitWriteLock();
			}
		}
	}

	// Token: 0x0600A895 RID: 43157 RVA: 0x003EDA48 File Offset: 0x003EBC48
	public void Clear()
	{
		this.LockList.EnterReadLock();
		try
		{
			this.m_TList.Clear();
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
	}

	// Token: 0x0600A896 RID: 43158 RVA: 0x003EDA8C File Offset: 0x003EBC8C
	public bool Contains(T item)
	{
		this.LockList.EnterReadLock();
		bool flag;
		try
		{
			flag = this.m_TList.Contains(item);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return flag;
	}

	// Token: 0x0600A897 RID: 43159 RVA: 0x003EDAD0 File Offset: 0x003EBCD0
	public List<TOutput> ConvertAll<TOutput>(Converter<T, TOutput> converter)
	{
		this.LockList.EnterReadLock();
		List<TOutput> list;
		try
		{
			list = this.m_TList.ConvertAll<TOutput>(converter);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return list;
	}

	// Token: 0x0600A898 RID: 43160 RVA: 0x003EDB14 File Offset: 0x003EBD14
	public void CopyTo(T[] array, int arrayIndex)
	{
		this.LockList.EnterReadLock();
		try
		{
			this.m_TList.CopyTo(array, arrayIndex);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
	}

	// Token: 0x170013F1 RID: 5105
	// (get) Token: 0x0600A899 RID: 43161 RVA: 0x003EDB58 File Offset: 0x003EBD58
	public int Count
	{
		get
		{
			this.LockList.EnterReadLock();
			int count;
			try
			{
				count = this.m_TList.Count;
			}
			finally
			{
				this.LockList.ExitReadLock();
			}
			return count;
		}
	}

	// Token: 0x0600A89A RID: 43162 RVA: 0x003EDB9C File Offset: 0x003EBD9C
	public bool Exists(Predicate<T> match)
	{
		this.LockList.EnterReadLock();
		bool flag;
		try
		{
			flag = this.m_TList.Exists(match);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return flag;
	}

	// Token: 0x0600A89B RID: 43163 RVA: 0x003EDBE0 File Offset: 0x003EBDE0
	public T Find(Predicate<T> match)
	{
		this.LockList.EnterReadLock();
		T t;
		try
		{
			t = this.m_TList.Find(match);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return t;
	}

	// Token: 0x0600A89C RID: 43164 RVA: 0x003EDC24 File Offset: 0x003EBE24
	public List<T> FindAll(Predicate<T> match)
	{
		this.LockList.EnterReadLock();
		List<T> list;
		try
		{
			list = this.m_TList.FindAll(match);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return list;
	}

	// Token: 0x0600A89D RID: 43165 RVA: 0x003EDC68 File Offset: 0x003EBE68
	public int FindIndex(Predicate<T> match)
	{
		this.LockList.EnterReadLock();
		int num;
		try
		{
			num = this.m_TList.FindIndex(match);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return num;
	}

	// Token: 0x0600A89E RID: 43166 RVA: 0x003EDCAC File Offset: 0x003EBEAC
	public int FindIndex(int startIndex, Predicate<T> match)
	{
		this.LockList.EnterReadLock();
		int num;
		try
		{
			num = this.m_TList.FindIndex(startIndex, match);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return num;
	}

	// Token: 0x0600A89F RID: 43167 RVA: 0x003EDCF4 File Offset: 0x003EBEF4
	public int FindIndex(int startIndex, int count, Predicate<T> match)
	{
		this.LockList.EnterReadLock();
		int num;
		try
		{
			num = this.m_TList.FindIndex(startIndex, count, match);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return num;
	}

	// Token: 0x0600A8A0 RID: 43168 RVA: 0x003EDD3C File Offset: 0x003EBF3C
	public T FindLast(Predicate<T> match)
	{
		this.LockList.EnterReadLock();
		T t;
		try
		{
			t = this.m_TList.FindLast(match);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return t;
	}

	// Token: 0x0600A8A1 RID: 43169 RVA: 0x003EDD80 File Offset: 0x003EBF80
	public int FindLastIndex(Predicate<T> match)
	{
		this.LockList.EnterReadLock();
		int num;
		try
		{
			num = this.m_TList.FindLastIndex(match);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return num;
	}

	// Token: 0x0600A8A2 RID: 43170 RVA: 0x003EDDC4 File Offset: 0x003EBFC4
	public int FindLastIndex(int startIndex, Predicate<T> match)
	{
		this.LockList.EnterReadLock();
		int num;
		try
		{
			num = this.m_TList.FindLastIndex(startIndex, match);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return num;
	}

	// Token: 0x0600A8A3 RID: 43171 RVA: 0x003EDE0C File Offset: 0x003EC00C
	public int FindLastIndex(int startIndex, int count, Predicate<T> match)
	{
		this.LockList.EnterReadLock();
		int num;
		try
		{
			num = this.m_TList.FindLastIndex(startIndex, count, match);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return num;
	}

	// Token: 0x0600A8A4 RID: 43172 RVA: 0x003EDE54 File Offset: 0x003EC054
	public void ForEach(Action<T> action)
	{
		this.LockList.EnterWriteLock();
		try
		{
			this.m_TList.ForEach(action);
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
	}

	// Token: 0x0600A8A5 RID: 43173 RVA: 0x003EDE98 File Offset: 0x003EC098
	public List<T> GetRange(int index, int count)
	{
		this.LockList.EnterReadLock();
		List<T> range;
		try
		{
			range = this.m_TList.GetRange(index, count);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return range;
	}

	// Token: 0x0600A8A6 RID: 43174 RVA: 0x003EDEE0 File Offset: 0x003EC0E0
	public int IndexOf(T item)
	{
		this.LockList.EnterReadLock();
		int num;
		try
		{
			num = this.m_TList.IndexOf(item);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return num;
	}

	// Token: 0x0600A8A7 RID: 43175 RVA: 0x003EDF24 File Offset: 0x003EC124
	public int IndexOf(T item, int index)
	{
		this.LockList.EnterReadLock();
		int num;
		try
		{
			num = this.m_TList.IndexOf(item, index);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return num;
	}

	// Token: 0x0600A8A8 RID: 43176 RVA: 0x003EDF6C File Offset: 0x003EC16C
	public int IndexOf(T item, int index, int count)
	{
		this.LockList.EnterReadLock();
		int num;
		try
		{
			num = this.m_TList.IndexOf(item, index, count);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return num;
	}

	// Token: 0x0600A8A9 RID: 43177 RVA: 0x003EDFB4 File Offset: 0x003EC1B4
	public void Insert(int index, T item)
	{
		this.LockList.ExitWriteLock();
		try
		{
			this.m_TList.Insert(index, item);
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
	}

	// Token: 0x0600A8AA RID: 43178 RVA: 0x003EDFF8 File Offset: 0x003EC1F8
	public void InsertRange(int index, IEnumerable<T> range)
	{
		this.LockList.EnterWriteLock();
		try
		{
			this.m_TList.InsertRange(index, range);
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
	}

	// Token: 0x170013F2 RID: 5106
	// (get) Token: 0x0600A8AB RID: 43179 RVA: 0x00010C96 File Offset: 0x0000EE96
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600A8AC RID: 43180 RVA: 0x003EE03C File Offset: 0x003EC23C
	public int LastIndexOf(T item)
	{
		this.LockList.EnterReadLock();
		int num;
		try
		{
			num = this.m_TList.LastIndexOf(item);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return num;
	}

	// Token: 0x0600A8AD RID: 43181 RVA: 0x003EE080 File Offset: 0x003EC280
	public int LastIndexOf(T item, int index)
	{
		this.LockList.EnterReadLock();
		int num;
		try
		{
			num = this.m_TList.LastIndexOf(item, index);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return num;
	}

	// Token: 0x0600A8AE RID: 43182 RVA: 0x003EE0C8 File Offset: 0x003EC2C8
	public int LastIndexOf(T item, int index, int count)
	{
		this.LockList.EnterReadLock();
		int num;
		try
		{
			num = this.m_TList.LastIndexOf(item, index, count);
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return num;
	}

	// Token: 0x0600A8AF RID: 43183 RVA: 0x003EE110 File Offset: 0x003EC310
	public bool Remove(T item)
	{
		this.LockList.EnterWriteLock();
		bool flag;
		try
		{
			flag = this.m_TList.Remove(item);
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
		return flag;
	}

	// Token: 0x0600A8B0 RID: 43184 RVA: 0x003EE154 File Offset: 0x003EC354
	public int RemoveAll(Predicate<T> match)
	{
		this.LockList.EnterWriteLock();
		int num;
		try
		{
			num = this.m_TList.RemoveAll(match);
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
		return num;
	}

	// Token: 0x0600A8B1 RID: 43185 RVA: 0x003EE198 File Offset: 0x003EC398
	public void RemoveAt(int index)
	{
		this.LockList.EnterWriteLock();
		try
		{
			this.m_TList.RemoveAt(index);
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
	}

	// Token: 0x0600A8B2 RID: 43186 RVA: 0x003EE1DC File Offset: 0x003EC3DC
	public void RemoveRange(int index, int count)
	{
		this.LockList.EnterWriteLock();
		try
		{
			this.m_TList.RemoveRange(index, count);
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
	}

	// Token: 0x0600A8B3 RID: 43187 RVA: 0x003EE220 File Offset: 0x003EC420
	public void Reverse()
	{
		this.LockList.EnterWriteLock();
		try
		{
			this.m_TList.Reverse();
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
	}

	// Token: 0x0600A8B4 RID: 43188 RVA: 0x003EE264 File Offset: 0x003EC464
	public void Reverse(int index, int count)
	{
		this.LockList.EnterWriteLock();
		try
		{
			this.m_TList.Reverse(index, count);
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
	}

	// Token: 0x0600A8B5 RID: 43189 RVA: 0x003EE2A8 File Offset: 0x003EC4A8
	public void Sort()
	{
		this.LockList.EnterWriteLock();
		try
		{
			this.m_TList.Sort();
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
	}

	// Token: 0x0600A8B6 RID: 43190 RVA: 0x003EE2EC File Offset: 0x003EC4EC
	public void Sort(Comparison<T> comparison)
	{
		this.LockList.EnterWriteLock();
		try
		{
			this.m_TList.Sort(comparison);
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
	}

	// Token: 0x0600A8B7 RID: 43191 RVA: 0x003EE330 File Offset: 0x003EC530
	public void Sort(IComparer<T> comparer)
	{
		this.LockList.EnterWriteLock();
		try
		{
			this.m_TList.Sort(comparer);
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
	}

	// Token: 0x0600A8B8 RID: 43192 RVA: 0x003EE374 File Offset: 0x003EC574
	public void Sort(int index, int count, IComparer<T> comparer)
	{
		this.LockList.EnterWriteLock();
		try
		{
			this.m_TList.Sort(index, count, comparer);
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
	}

	// Token: 0x0600A8B9 RID: 43193 RVA: 0x003EE3B8 File Offset: 0x003EC5B8
	public T[] ToArray()
	{
		this.LockList.EnterReadLock();
		T[] array;
		try
		{
			array = this.m_TList.ToArray();
		}
		finally
		{
			this.LockList.ExitReadLock();
		}
		return array;
	}

	// Token: 0x0600A8BA RID: 43194 RVA: 0x003EE3FC File Offset: 0x003EC5FC
	public void TrimExcess()
	{
		this.LockList.EnterWriteLock();
		try
		{
			this.m_TList.TrimExcess();
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
	}

	// Token: 0x0600A8BB RID: 43195 RVA: 0x003EE440 File Offset: 0x003EC640
	public bool TrueForAll(Predicate<T> match)
	{
		this.LockList.EnterWriteLock();
		bool flag;
		try
		{
			flag = this.m_TList.TrueForAll(match);
		}
		finally
		{
			this.LockList.ExitWriteLock();
		}
		return flag;
	}

	// Token: 0x04007D0F RID: 32015
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<T> m_TList;

	// Token: 0x04007D10 RID: 32016
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly ReaderWriterLockSlim LockList = new ReaderWriterLockSlim();

	// Token: 0x04007D11 RID: 32017
	[PublicizedFrom(EAccessModifier.Private)]
	public int m_Disposed;
}
