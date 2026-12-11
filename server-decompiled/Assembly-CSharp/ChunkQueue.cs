using System;
using ConcurrentCollections;

// Token: 0x02000361 RID: 865
public class ChunkQueue
{
	// Token: 0x060018FE RID: 6398 RVA: 0x0008D048 File Offset: 0x0008B248
	public void Add(long item)
	{
		object @lock = this._lock;
		lock (@lock)
		{
			this.KeyQueue.Add(item);
		}
	}

	// Token: 0x060018FF RID: 6399 RVA: 0x0008D090 File Offset: 0x0008B290
	public void Clear()
	{
		this.KeyQueue.Clear();
	}

	// Token: 0x06001900 RID: 6400 RVA: 0x0008D09D File Offset: 0x0008B29D
	public bool Contains(long item)
	{
		return this.KeyQueue.Contains(item);
	}

	// Token: 0x06001901 RID: 6401 RVA: 0x0008D0AB File Offset: 0x0008B2AB
	public void Remove(long item)
	{
		this.KeyQueue.TryRemove(item);
	}

	// Token: 0x04000FF4 RID: 4084
	[PublicizedFrom(EAccessModifier.Private)]
	public object _lock = new object();

	// Token: 0x04000FF5 RID: 4085
	[PublicizedFrom(EAccessModifier.Private)]
	public ConcurrentHashSet<long> KeyQueue = new ConcurrentHashSet<long>();
}
