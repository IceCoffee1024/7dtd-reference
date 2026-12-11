using System;
using System.Collections.Generic;

// Token: 0x02001417 RID: 5143
public class DictionaryLinkedList<T, S>
{
	// Token: 0x0600A0F0 RID: 41200 RVA: 0x003CB2BA File Offset: 0x003C94BA
	public DictionaryLinkedList()
	{
		this.dict = new Dictionary<T, S>();
	}

	// Token: 0x0600A0F1 RID: 41201 RVA: 0x003CB2E3 File Offset: 0x003C94E3
	public DictionaryLinkedList(IEqualityComparer<T> _comparer)
	{
		this.dict = new Dictionary<T, S>(_comparer);
	}

	// Token: 0x0600A0F2 RID: 41202 RVA: 0x003CB310 File Offset: 0x003C9510
	public void Add(T _key, S _value)
	{
		this.dict.Add(_key, _value);
		LinkedListNode<S> linkedListNode = this.list.AddLast(_value);
		this.indices.Add(_key, linkedListNode);
	}

	// Token: 0x0600A0F3 RID: 41203 RVA: 0x003CB344 File Offset: 0x003C9544
	public void Set(T _key, S _value)
	{
		if (this.dict.ContainsKey(_key))
		{
			this.Remove(_key);
		}
		this.Add(_key, _value);
	}

	// Token: 0x0600A0F4 RID: 41204 RVA: 0x003CB364 File Offset: 0x003C9564
	public void Remove(T _key)
	{
		if (this.dict.ContainsKey(_key))
		{
			S s = this.dict[_key];
			this.dict.Remove(_key);
			LinkedListNode<S> linkedListNode = this.indices[_key];
			this.list.Remove(linkedListNode);
			this.indices.Remove(_key);
		}
	}

	// Token: 0x0600A0F5 RID: 41205 RVA: 0x003CB3BF File Offset: 0x003C95BF
	public void Clear()
	{
		this.list.Clear();
		this.dict.Clear();
		this.indices.Clear();
	}

	// Token: 0x17001330 RID: 4912
	// (get) Token: 0x0600A0F6 RID: 41206 RVA: 0x003CB3E2 File Offset: 0x003C95E2
	public int Count
	{
		get
		{
			return this.list.Count;
		}
	}

	// Token: 0x040079C9 RID: 31177
	public Dictionary<T, S> dict;

	// Token: 0x040079CA RID: 31178
	public LinkedList<S> list = new LinkedList<S>();

	// Token: 0x040079CB RID: 31179
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<T, LinkedListNode<S>> indices = new Dictionary<T, LinkedListNode<S>>();
}
