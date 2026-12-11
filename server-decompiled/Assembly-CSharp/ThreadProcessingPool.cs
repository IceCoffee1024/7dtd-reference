using System;
using System.Collections.Generic;

// Token: 0x02000C54 RID: 3156
public class ThreadProcessingPool
{
	// Token: 0x170009DB RID: 2523
	// (get) Token: 0x06005F9A RID: 24474 RVA: 0x00260570 File Offset: 0x0025E770
	public int Count
	{
		get
		{
			object poolLock = this._poolLock;
			int count;
			lock (poolLock)
			{
				count = this.pool.Count;
			}
			return count;
		}
	}

	// Token: 0x06005F9B RID: 24475 RVA: 0x002605B8 File Offset: 0x0025E7B8
	public ThreadProcessingPool(int initialCapacity, int initialCount)
	{
		this._poolLock = new object();
		this.pool = new List<ThreadProcessing>(initialCapacity);
		for (int i = 0; i < initialCount; i++)
		{
			this.pool.Add(new ThreadProcessing());
		}
	}

	// Token: 0x06005F9C RID: 24476 RVA: 0x00260600 File Offset: 0x0025E800
	public ThreadProcessing GetObject(List<ThreadInfoParam> _JobList)
	{
		object poolLock = this._poolLock;
		ThreadProcessing threadProcessing;
		lock (poolLock)
		{
			if (this.pool.Count == 0)
			{
				threadProcessing = new ThreadProcessing(_JobList);
			}
			else
			{
				ThreadProcessing threadProcessing2 = this.pool[this.pool.Count - 1];
				this.pool.RemoveAt(this.pool.Count - 1);
				threadProcessing2.Init(_JobList);
				threadProcessing = threadProcessing2;
			}
		}
		return threadProcessing;
	}

	// Token: 0x06005F9D RID: 24477 RVA: 0x0026068C File Offset: 0x0025E88C
	public void ReturnObject(ThreadProcessing item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("ThreadProcessing is null");
		}
		object poolLock = this._poolLock;
		lock (poolLock)
		{
			if (this.pool.Contains(item))
			{
				throw new InvalidOperationException("ThreadProcessing already in pool");
			}
			this.pool.Add(item);
		}
	}

	// Token: 0x04004B26 RID: 19238
	[PublicizedFrom(EAccessModifier.Private)]
	public List<ThreadProcessing> pool;

	// Token: 0x04004B27 RID: 19239
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly object _poolLock;
}
