using System;
using System.Collections.Generic;

// Token: 0x0200147A RID: 5242
public class MemoryPooledObject<T> where T : IMemoryPoolableObject, new()
{
	// Token: 0x0600A42B RID: 42027 RVA: 0x003D7F92 File Offset: 0x003D6192
	public MemoryPooledObject(int _maxCapacity)
	{
		this.pool = new List<T>(_maxCapacity);
		this.maxCapacity = _maxCapacity;
	}

	// Token: 0x0600A42C RID: 42028 RVA: 0x003D7FAD File Offset: 0x003D61AD
	public void SetCapacity(int _maxCapacity)
	{
		this.pool.Capacity = _maxCapacity;
		this.maxCapacity = _maxCapacity;
	}

	// Token: 0x0600A42D RID: 42029 RVA: 0x003D7FC4 File Offset: 0x003D61C4
	public T AllocSync(bool _bReset)
	{
		List<T> list = this.pool;
		T t;
		lock (list)
		{
			t = this.Alloc(_bReset);
		}
		return t;
	}

	// Token: 0x0600A42E RID: 42030 RVA: 0x003D8008 File Offset: 0x003D6208
	public T Alloc(bool _bReset)
	{
		T t;
		if (this.poolSize == 0)
		{
			t = new T();
		}
		else
		{
			this.poolSize--;
			t = this.pool[this.poolSize];
			this.pool[this.poolSize] = default(T);
		}
		if (_bReset)
		{
			t.Reset();
		}
		return t;
	}

	// Token: 0x0600A42F RID: 42031 RVA: 0x003D8070 File Offset: 0x003D6270
	public void FreeSync(IList<T> _array)
	{
		List<T> list = this.pool;
		lock (list)
		{
			for (int i = 0; i < _array.Count; i++)
			{
				T t = _array[i];
				if (t != null)
				{
					this.Free(t);
					_array[i] = default(T);
				}
			}
		}
	}

	// Token: 0x0600A430 RID: 42032 RVA: 0x003D80E4 File Offset: 0x003D62E4
	public void FreeSync(Queue<T> _queue)
	{
		List<T> list = this.pool;
		lock (list)
		{
			while (_queue.Count > 0)
			{
				this.Free(_queue.Dequeue());
			}
		}
	}

	// Token: 0x0600A431 RID: 42033 RVA: 0x003D8138 File Offset: 0x003D6338
	public void FreeSync(T _t)
	{
		List<T> list = this.pool;
		lock (list)
		{
			this.Free(_t);
		}
	}

	// Token: 0x0600A432 RID: 42034 RVA: 0x003D817C File Offset: 0x003D637C
	public void Free(T[] _array)
	{
		for (int i = 0; i < _array.Length; i++)
		{
			T t = _array[i];
			if (t != null)
			{
				this.Free(t);
				_array[i] = default(T);
			}
		}
	}

	// Token: 0x0600A433 RID: 42035 RVA: 0x003D81C0 File Offset: 0x003D63C0
	public void Free(List<T> _list)
	{
		for (int i = 0; i < _list.Count; i++)
		{
			T t = _list[i];
			if (t != null)
			{
				this.Free(t);
			}
		}
		_list.Clear();
	}

	// Token: 0x0600A434 RID: 42036 RVA: 0x003D81FC File Offset: 0x003D63FC
	public void Cleanup()
	{
		List<T> list = this.pool;
		lock (list)
		{
			for (int i = 0; i < this.poolSize; i++)
			{
				T t = this.pool[i];
				if (t != null)
				{
					t.Cleanup();
				}
			}
			this.pool.Clear();
			this.poolSize = 0;
		}
	}

	// Token: 0x0600A435 RID: 42037 RVA: 0x003D827C File Offset: 0x003D647C
	public void Free(T _t)
	{
		if (this.poolSize >= this.pool.Count && this.poolSize < this.maxCapacity)
		{
			_t.Reset();
			this.pool.Add(_t);
			this.poolSize++;
			return;
		}
		if (this.poolSize < this.maxCapacity)
		{
			_t.Reset();
			List<T> list = this.pool;
			int num = this.poolSize;
			this.poolSize = num + 1;
			list[num] = _t;
			return;
		}
		_t.Cleanup();
	}

	// Token: 0x0600A436 RID: 42038 RVA: 0x003D8318 File Offset: 0x003D6518
	public int GetPoolSize()
	{
		return this.poolSize;
	}

	// Token: 0x04007B08 RID: 31496
	[PublicizedFrom(EAccessModifier.Private)]
	public List<T> pool;

	// Token: 0x04007B09 RID: 31497
	[PublicizedFrom(EAccessModifier.Private)]
	public int poolSize;

	// Token: 0x04007B0A RID: 31498
	[PublicizedFrom(EAccessModifier.Private)]
	public int maxCapacity;
}
