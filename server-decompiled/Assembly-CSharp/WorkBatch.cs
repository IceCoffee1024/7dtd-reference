using System;
using System.Collections.Generic;

// Token: 0x02001337 RID: 4919
public class WorkBatch<T>
{
	// Token: 0x06009B35 RID: 39733 RVA: 0x003AE518 File Offset: 0x003AC718
	public WorkBatch()
	{
		this.queuingList = new List<T>();
		this.workingList = new List<T>();
		this.sync = new object();
	}

	// Token: 0x06009B36 RID: 39734 RVA: 0x003AE544 File Offset: 0x003AC744
	public int Count()
	{
		int num = this.workingList.Count;
		object obj = this.sync;
		lock (obj)
		{
			num += this.queuingList.Count;
		}
		return num;
	}

	// Token: 0x06009B37 RID: 39735 RVA: 0x003AE59C File Offset: 0x003AC79C
	public void Clear()
	{
		object obj = this.sync;
		lock (obj)
		{
			this.queuingList.Clear();
		}
		this.workingList.Clear();
	}

	// Token: 0x06009B38 RID: 39736 RVA: 0x003AE5EC File Offset: 0x003AC7EC
	public void DoWork(Action<T> _action)
	{
		this.FlipLists();
		this.workingList.ForEach(_action);
		this.workingList.Clear();
	}

	// Token: 0x06009B39 RID: 39737 RVA: 0x003AE60C File Offset: 0x003AC80C
	public void Add(T _item)
	{
		object obj = this.sync;
		lock (obj)
		{
			this.queuingList.Add(_item);
		}
	}

	// Token: 0x06009B3A RID: 39738 RVA: 0x003AE654 File Offset: 0x003AC854
	public bool Remove(T _item)
	{
		object obj = this.sync;
		bool flag2;
		lock (obj)
		{
			flag2 = this.queuingList.Remove(_item);
		}
		return flag2;
	}

	// Token: 0x06009B3B RID: 39739 RVA: 0x003AE69C File Offset: 0x003AC89C
	[PublicizedFrom(EAccessModifier.Private)]
	public void FlipLists()
	{
		object obj = this.sync;
		lock (obj)
		{
			List<T> list = this.workingList;
			this.workingList = this.queuingList;
			this.queuingList = list;
		}
	}

	// Token: 0x040074F9 RID: 29945
	[PublicizedFrom(EAccessModifier.Private)]
	public List<T> queuingList;

	// Token: 0x040074FA RID: 29946
	[PublicizedFrom(EAccessModifier.Private)]
	public List<T> workingList;

	// Token: 0x040074FB RID: 29947
	[PublicizedFrom(EAccessModifier.Private)]
	public object sync;
}
