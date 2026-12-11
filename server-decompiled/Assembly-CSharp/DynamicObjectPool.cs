using System;
using System.Collections.Generic;

// Token: 0x0200147B RID: 5243
public class DynamicObjectPool<T> where T : new()
{
	// Token: 0x0600A437 RID: 42039 RVA: 0x003D8320 File Offset: 0x003D6520
	public DynamicObjectPool(int objectsPerBlock)
	{
		this.Init(objectsPerBlock, int.MaxValue);
	}

	// Token: 0x0600A438 RID: 42040 RVA: 0x003D8334 File Offset: 0x003D6534
	public DynamicObjectPool(int objectsPerBlock, int maxObjects)
	{
		this.Init(objectsPerBlock, maxObjects);
	}

	// Token: 0x0600A439 RID: 42041 RVA: 0x003D8344 File Offset: 0x003D6544
	public void AllocateBlock(int numObjects)
	{
		for (int i = 0; i < numObjects; i++)
		{
			this.push(new T());
		}
		this.m_numAllocatedObjects += numObjects;
	}

	// Token: 0x0600A43A RID: 42042 RVA: 0x003D8376 File Offset: 0x003D6576
	public T Allocate()
	{
		if (this.m_numFreeObjects < 1)
		{
			this.AllocateBlock(this.m_numObjectsPerBlock);
		}
		this.m_numUsedObjects++;
		return this.pop();
	}

	// Token: 0x0600A43B RID: 42043 RVA: 0x003D83A4 File Offset: 0x003D65A4
	public T[] Allocate(int numToAllocate)
	{
		if (numToAllocate < 1)
		{
			return null;
		}
		T[] array = new T[numToAllocate];
		while (this.m_numFreeObjects < numToAllocate)
		{
			this.AllocateBlock(this.m_numObjectsPerBlock);
		}
		for (int i = 0; i < numToAllocate; i++)
		{
			array[i] = this.Allocate();
		}
		return array;
	}

	// Token: 0x0600A43C RID: 42044 RVA: 0x003D83EF File Offset: 0x003D65EF
	public void Free(T obj)
	{
		this.push(obj);
		this.m_numUsedObjects--;
	}

	// Token: 0x0600A43D RID: 42045 RVA: 0x003D8408 File Offset: 0x003D6608
	public void Free(T[] array)
	{
		foreach (T t in array)
		{
			this.Free(t);
		}
	}

	// Token: 0x0600A43E RID: 42046 RVA: 0x003D8434 File Offset: 0x003D6634
	public void Compact()
	{
		this.m_numFreeObjects = 0;
		this.m_numAllocatedObjects -= this.m_freeObjects.Count;
		this.m_freeObjects = new List<T>(this.m_numObjectsPerBlock);
	}

	// Token: 0x1700137F RID: 4991
	// (get) Token: 0x0600A43F RID: 42047 RVA: 0x003D8466 File Offset: 0x003D6666
	public int NumAllocatedObjects
	{
		get
		{
			return this.m_numAllocatedObjects;
		}
	}

	// Token: 0x17001380 RID: 4992
	// (get) Token: 0x0600A440 RID: 42048 RVA: 0x003D846E File Offset: 0x003D666E
	public int NumUsedObjects
	{
		get
		{
			return this.m_numUsedObjects;
		}
	}

	// Token: 0x17001381 RID: 4993
	// (get) Token: 0x0600A441 RID: 42049 RVA: 0x003D8476 File Offset: 0x003D6676
	public int NumFreeObjects
	{
		get
		{
			return this.m_numFreeObjects;
		}
	}

	// Token: 0x17001382 RID: 4994
	// (get) Token: 0x0600A442 RID: 42050 RVA: 0x003D847E File Offset: 0x003D667E
	public int MaxObjects
	{
		get
		{
			return this.m_maxObjects;
		}
	}

	// Token: 0x0600A443 RID: 42051 RVA: 0x003D8486 File Offset: 0x003D6686
	[PublicizedFrom(EAccessModifier.Private)]
	public void Init(int objectsPerBlock, int maxObjects)
	{
		this.m_numObjectsPerBlock = objectsPerBlock;
		this.m_maxObjects = maxObjects;
		this.m_freeObjects = new List<T>(objectsPerBlock);
	}

	// Token: 0x0600A444 RID: 42052 RVA: 0x003D84A4 File Offset: 0x003D66A4
	[PublicizedFrom(EAccessModifier.Private)]
	public void push(T t)
	{
		if (this.m_numFreeObjects >= this.m_freeObjects.Count)
		{
			this.m_freeObjects.Add(t);
		}
		else
		{
			this.m_freeObjects[this.m_numFreeObjects] = t;
		}
		this.m_numFreeObjects++;
	}

	// Token: 0x0600A445 RID: 42053 RVA: 0x003D84F4 File Offset: 0x003D66F4
	[PublicizedFrom(EAccessModifier.Private)]
	public T pop()
	{
		if (this.m_numFreeObjects < 1)
		{
			return default(T);
		}
		List<T> freeObjects = this.m_freeObjects;
		int num = this.m_numFreeObjects - 1;
		this.m_numFreeObjects = num;
		return freeObjects[num];
	}

	// Token: 0x04007B0B RID: 31499
	[PublicizedFrom(EAccessModifier.Private)]
	public int m_numAllocatedObjects;

	// Token: 0x04007B0C RID: 31500
	[PublicizedFrom(EAccessModifier.Private)]
	public int m_numUsedObjects;

	// Token: 0x04007B0D RID: 31501
	[PublicizedFrom(EAccessModifier.Private)]
	public int m_numFreeObjects;

	// Token: 0x04007B0E RID: 31502
	[PublicizedFrom(EAccessModifier.Private)]
	public int m_numObjectsPerBlock;

	// Token: 0x04007B0F RID: 31503
	[PublicizedFrom(EAccessModifier.Private)]
	public int m_maxObjects;

	// Token: 0x04007B10 RID: 31504
	[PublicizedFrom(EAccessModifier.Private)]
	public List<T> m_freeObjects;
}
