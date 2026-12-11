using System;

// Token: 0x020014CB RID: 5323
public class RingBuffer<T>
{
	// Token: 0x0600A691 RID: 42641 RVA: 0x003E1E0A File Offset: 0x003E000A
	public RingBuffer(int _count)
	{
		this.data = new T[_count];
	}

	// Token: 0x0600A692 RID: 42642 RVA: 0x003E1E20 File Offset: 0x003E0020
	public void Add(T _el)
	{
		T[] array = this.data;
		int num = this.idx;
		this.idx = num + 1;
		array[num] = _el;
		if (this.idx >= this.data.Length)
		{
			this.idx = 0;
		}
		this.count++;
		if (this.count > this.data.Length)
		{
			this.count = this.data.Length;
		}
	}

	// Token: 0x170013C2 RID: 5058
	// (get) Token: 0x0600A693 RID: 42643 RVA: 0x003E1E8D File Offset: 0x003E008D
	public int Count
	{
		get
		{
			return this.count;
		}
	}

	// Token: 0x0600A694 RID: 42644 RVA: 0x003E1E95 File Offset: 0x003E0095
	public void Clear()
	{
		this.count = 0;
		this.idx = 0;
	}

	// Token: 0x0600A695 RID: 42645 RVA: 0x003E1EA5 File Offset: 0x003E00A5
	public void SetToLast()
	{
		this.readIdx = this.idx - 1;
		if (this.readIdx < 0)
		{
			this.readIdx = this.data.Length - 1;
		}
	}

	// Token: 0x0600A696 RID: 42646 RVA: 0x003E1ECE File Offset: 0x003E00CE
	public T Peek()
	{
		return this.data[this.readIdx];
	}

	// Token: 0x0600A697 RID: 42647 RVA: 0x003E1EE4 File Offset: 0x003E00E4
	public T GetPrev()
	{
		T[] array = this.data;
		int num = this.readIdx;
		this.readIdx = num - 1;
		T t = array[num];
		if (this.readIdx < 0)
		{
			this.readIdx = this.data.Length - 1;
		}
		return t;
	}

	// Token: 0x0600A698 RID: 42648 RVA: 0x003E1F28 File Offset: 0x003E0128
	public T GetNext()
	{
		T[] array = this.data;
		int num = this.readIdx;
		this.readIdx = num + 1;
		T t = array[num];
		if (this.readIdx >= this.data.Length)
		{
			this.readIdx = 0;
		}
		return t;
	}

	// Token: 0x04007C07 RID: 31751
	[PublicizedFrom(EAccessModifier.Private)]
	public T[] data;

	// Token: 0x04007C08 RID: 31752
	[PublicizedFrom(EAccessModifier.Private)]
	public int idx;

	// Token: 0x04007C09 RID: 31753
	[PublicizedFrom(EAccessModifier.Private)]
	public int count;

	// Token: 0x04007C0A RID: 31754
	[PublicizedFrom(EAccessModifier.Private)]
	public int readIdx;
}
