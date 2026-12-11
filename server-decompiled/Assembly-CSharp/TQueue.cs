using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

// Token: 0x0200150C RID: 5388
public class TQueue<T> : ICollection, IEnumerable
{
	// Token: 0x0600A8CA RID: 43210 RVA: 0x003EE723 File Offset: 0x003EC923
	public TQueue()
	{
		this.m_Queue = new Queue<T>();
	}

	// Token: 0x0600A8CB RID: 43211 RVA: 0x003EE74C File Offset: 0x003EC94C
	public TQueue(int capacity)
	{
		this.m_Queue = new Queue<T>(capacity);
	}

	// Token: 0x0600A8CC RID: 43212 RVA: 0x003EE776 File Offset: 0x003EC976
	public TQueue(IEnumerable<T> collection)
	{
		this.m_Queue = new Queue<T>(collection);
	}

	// Token: 0x0600A8CD RID: 43213 RVA: 0x003EE7A0 File Offset: 0x003EC9A0
	public IEnumerator<T> GetEnumerator()
	{
		this.LockQ.EnterReadLock();
		Queue<T> queue;
		try
		{
			queue = new Queue<T>(this.m_Queue);
		}
		finally
		{
			this.LockQ.ExitReadLock();
		}
		foreach (T t in queue)
		{
			yield return t;
		}
		Queue<T>.Enumerator enumerator = default(Queue<T>.Enumerator);
		yield break;
		yield break;
	}

	// Token: 0x0600A8CE RID: 43214 RVA: 0x003EE7AF File Offset: 0x003EC9AF
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		this.LockQ.EnterReadLock();
		Queue<T> queue;
		try
		{
			queue = new Queue<T>(this.m_Queue);
		}
		finally
		{
			this.LockQ.ExitReadLock();
		}
		foreach (T t in queue)
		{
			yield return t;
		}
		Queue<T>.Enumerator enumerator = default(Queue<T>.Enumerator);
		yield break;
		yield break;
	}

	// Token: 0x0600A8CF RID: 43215 RVA: 0x003EE7C0 File Offset: 0x003EC9C0
	public void CopyTo(Array array, int index)
	{
		this.LockQ.EnterReadLock();
		try
		{
			this.m_Queue.ToArray().CopyTo(array, index);
		}
		finally
		{
			this.LockQ.ExitReadLock();
		}
	}

	// Token: 0x0600A8D0 RID: 43216 RVA: 0x003EE808 File Offset: 0x003ECA08
	public void CopyTo(T[] array, int index)
	{
		this.LockQ.EnterReadLock();
		try
		{
			this.m_Queue.CopyTo(array, index);
		}
		finally
		{
			this.LockQ.ExitReadLock();
		}
	}

	// Token: 0x170013F7 RID: 5111
	// (get) Token: 0x0600A8D1 RID: 43217 RVA: 0x003EE84C File Offset: 0x003ECA4C
	public int Count
	{
		get
		{
			this.LockQ.EnterReadLock();
			int count;
			try
			{
				count = this.m_Queue.Count;
			}
			finally
			{
				this.LockQ.ExitReadLock();
			}
			return count;
		}
	}

	// Token: 0x170013F8 RID: 5112
	// (get) Token: 0x0600A8D2 RID: 43218 RVA: 0x0001FF61 File Offset: 0x0001E161
	public bool IsSynchronized
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170013F9 RID: 5113
	// (get) Token: 0x0600A8D3 RID: 43219 RVA: 0x003EE890 File Offset: 0x003ECA90
	public object SyncRoot
	{
		get
		{
			return this.objSyncRoot;
		}
	}

	// Token: 0x0600A8D4 RID: 43220 RVA: 0x003EE898 File Offset: 0x003ECA98
	public void Enqueue(T item)
	{
		this.LockQ.EnterWriteLock();
		try
		{
			this.m_Queue.Enqueue(item);
		}
		finally
		{
			this.LockQ.ExitWriteLock();
		}
	}

	// Token: 0x0600A8D5 RID: 43221 RVA: 0x003EE8DC File Offset: 0x003ECADC
	public T Dequeue()
	{
		this.LockQ.EnterWriteLock();
		T t;
		try
		{
			t = this.m_Queue.Dequeue();
		}
		finally
		{
			this.LockQ.ExitWriteLock();
		}
		return t;
	}

	// Token: 0x0600A8D6 RID: 43222 RVA: 0x003EE920 File Offset: 0x003ECB20
	public void EnqueueAll(IEnumerable<T> ItemsToQueue)
	{
		this.LockQ.EnterWriteLock();
		try
		{
			foreach (T t in ItemsToQueue)
			{
				this.m_Queue.Enqueue(t);
			}
		}
		finally
		{
			this.LockQ.ExitWriteLock();
		}
	}

	// Token: 0x0600A8D7 RID: 43223 RVA: 0x003EE990 File Offset: 0x003ECB90
	public void EnqueueAll(TList<T> ItemsToQueue)
	{
		this.LockQ.EnterWriteLock();
		try
		{
			foreach (object obj in ItemsToQueue)
			{
				T t = (T)((object)obj);
				this.m_Queue.Enqueue(t);
			}
		}
		finally
		{
			this.LockQ.ExitWriteLock();
		}
	}

	// Token: 0x0600A8D8 RID: 43224 RVA: 0x003EEA0C File Offset: 0x003ECC0C
	public TList<T> DequeueAll()
	{
		this.LockQ.EnterWriteLock();
		TList<T> tlist2;
		try
		{
			TList<T> tlist = new TList<T>();
			while (this.m_Queue.Count > 0)
			{
				tlist.Add(this.m_Queue.Dequeue());
			}
			tlist2 = tlist;
		}
		finally
		{
			this.LockQ.ExitWriteLock();
		}
		return tlist2;
	}

	// Token: 0x0600A8D9 RID: 43225 RVA: 0x003EEA6C File Offset: 0x003ECC6C
	public void Clear()
	{
		this.LockQ.EnterWriteLock();
		try
		{
			this.m_Queue.Clear();
		}
		finally
		{
			this.LockQ.ExitWriteLock();
		}
	}

	// Token: 0x0600A8DA RID: 43226 RVA: 0x003EEAB0 File Offset: 0x003ECCB0
	public bool Contains(T item)
	{
		this.LockQ.EnterReadLock();
		bool flag;
		try
		{
			flag = this.m_Queue.Contains(item);
		}
		finally
		{
			this.LockQ.ExitReadLock();
		}
		return flag;
	}

	// Token: 0x0600A8DB RID: 43227 RVA: 0x003EEAF4 File Offset: 0x003ECCF4
	public T Peek()
	{
		this.LockQ.EnterReadLock();
		T t;
		try
		{
			t = this.m_Queue.Peek();
		}
		finally
		{
			this.LockQ.ExitReadLock();
		}
		return t;
	}

	// Token: 0x0600A8DC RID: 43228 RVA: 0x003EEB38 File Offset: 0x003ECD38
	public T[] ToArray()
	{
		this.LockQ.EnterReadLock();
		T[] array;
		try
		{
			array = this.m_Queue.ToArray();
		}
		finally
		{
			this.LockQ.ExitReadLock();
		}
		return array;
	}

	// Token: 0x0600A8DD RID: 43229 RVA: 0x003EEB7C File Offset: 0x003ECD7C
	public void TrimExcess()
	{
		this.LockQ.EnterWriteLock();
		try
		{
			this.m_Queue.TrimExcess();
		}
		finally
		{
			this.LockQ.ExitWriteLock();
		}
	}

	// Token: 0x04007D1A RID: 32026
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Queue<T> m_Queue;

	// Token: 0x04007D1B RID: 32027
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly ReaderWriterLockSlim LockQ = new ReaderWriterLockSlim();

	// Token: 0x04007D1C RID: 32028
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly object objSyncRoot = new object();
}
