using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x020013E2 RID: 5090
public class BlockingQueue<T>
{
	// Token: 0x06009FE9 RID: 40937 RVA: 0x003C6F90 File Offset: 0x003C5190
	public void Enqueue(T item)
	{
		Queue<T> queue = this.queue;
		lock (queue)
		{
			this.queue.Enqueue(item);
			Monitor.PulseAll(this.queue);
		}
	}

	// Token: 0x06009FEA RID: 40938 RVA: 0x003C6FE4 File Offset: 0x003C51E4
	public T Dequeue()
	{
		Queue<T> queue = this.queue;
		T t;
		lock (queue)
		{
			while (this.queue.Count == 0)
			{
				if (this.closing)
				{
					t = default(T);
					return t;
				}
				Monitor.Wait(this.queue);
			}
			t = this.queue.Dequeue();
		}
		return t;
	}

	// Token: 0x06009FEB RID: 40939 RVA: 0x003C705C File Offset: 0x003C525C
	public bool HasData()
	{
		Queue<T> queue = this.queue;
		bool flag2;
		lock (queue)
		{
			flag2 = this.queue.Count > 0;
		}
		return flag2;
	}

	// Token: 0x06009FEC RID: 40940 RVA: 0x003C70A8 File Offset: 0x003C52A8
	public void Close()
	{
		Queue<T> queue = this.queue;
		lock (queue)
		{
			this.closing = true;
			Monitor.PulseAll(this.queue);
		}
	}

	// Token: 0x06009FED RID: 40941 RVA: 0x003C70F4 File Offset: 0x003C52F4
	public void Clear()
	{
		Queue<T> queue = this.queue;
		lock (queue)
		{
			this.queue.Clear();
		}
	}

	// Token: 0x04007924 RID: 31012
	[PublicizedFrom(EAccessModifier.Private)]
	public bool closing;

	// Token: 0x04007925 RID: 31013
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Queue<T> queue = new Queue<T>();
}
