using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

// Token: 0x02001461 RID: 5217
public class LinkedDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>
{
	// Token: 0x0600A366 RID: 41830 RVA: 0x003D5C36 File Offset: 0x003D3E36
	public LinkedDictionary()
	{
		this.m_dictionary = new Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>();
		this.m_list = new LinkedList<KeyValuePair<TKey, TValue>>();
	}

	// Token: 0x0600A367 RID: 41831 RVA: 0x003D5C54 File Offset: 0x003D3E54
	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return this.m_list.GetEnumerator();
	}

	// Token: 0x0600A368 RID: 41832 RVA: 0x003D5C66 File Offset: 0x003D3E66
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		return this.GetEnumerator();
	}

	// Token: 0x0600A369 RID: 41833 RVA: 0x003D5C6E File Offset: 0x003D3E6E
	[PublicizedFrom(EAccessModifier.Private)]
	public void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> item)
	{
		this.Add(item.Key, item.Value);
	}

	// Token: 0x0600A36A RID: 41834 RVA: 0x003D5C84 File Offset: 0x003D3E84
	public void Clear()
	{
		this.m_dictionary.Clear();
		this.m_list.Clear();
	}

	// Token: 0x0600A36B RID: 41835 RVA: 0x003D5C9C File Offset: 0x003D3E9C
	[PublicizedFrom(EAccessModifier.Private)]
	public bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> item)
	{
		LinkedListNode<KeyValuePair<TKey, TValue>> linkedListNode;
		return this.m_dictionary.TryGetValue(item.Key, out linkedListNode) && EqualityComparer<TValue>.Default.Equals(linkedListNode.Value.Value, item.Value);
	}

	// Token: 0x0600A36C RID: 41836 RVA: 0x003D5CE0 File Offset: 0x003D3EE0
	[PublicizedFrom(EAccessModifier.Private)]
	public void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (arrayIndex < 0 || arrayIndex > array.Length)
		{
			throw new ArgumentOutOfRangeException("arrayIndex");
		}
		if (array.Length - arrayIndex < this.m_list.Count)
		{
			throw new ArgumentException("Not have enough space after the given arrayIndex.", "array");
		}
		LinkedListNode<KeyValuePair<TKey, TValue>> first = this.m_list.First;
		int i = arrayIndex;
		LinkedListNode<KeyValuePair<TKey, TValue>> linkedListNode = first;
		while (i < array.Length)
		{
			array[arrayIndex] = linkedListNode.Value;
			i++;
			linkedListNode = linkedListNode.Next;
		}
	}

	// Token: 0x0600A36D RID: 41837 RVA: 0x003D5D64 File Offset: 0x003D3F64
	[PublicizedFrom(EAccessModifier.Private)]
	public bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> item)
	{
		LinkedListNode<KeyValuePair<TKey, TValue>> linkedListNode;
		return this.m_dictionary.TryGetValue(item.Key, out linkedListNode) && EqualityComparer<TValue>.Default.Equals(linkedListNode.Value.Value, item.Value) && this.Remove(item.Key);
	}

	// Token: 0x17001358 RID: 4952
	// (get) Token: 0x0600A36E RID: 41838 RVA: 0x00010C96 File Offset: 0x0000EE96
	public bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return false;
		}
	}

	// Token: 0x0600A36F RID: 41839 RVA: 0x003D5DB9 File Offset: 0x003D3FB9
	public void Add(TKey key, TValue value)
	{
		if (this.m_dictionary.ContainsKey(key))
		{
			throw new ArgumentException("Already contains key.", "key");
		}
		this.m_dictionary.Add(key, this.m_list.AddLast(new KeyValuePair<TKey, TValue>(key, value)));
	}

	// Token: 0x0600A370 RID: 41840 RVA: 0x003D5DF7 File Offset: 0x003D3FF7
	[PublicizedFrom(EAccessModifier.Private)]
	public bool System.Collections.Generic.IDictionary<TKey,TValue>.ContainsKey(TKey key)
	{
		return this.m_dictionary.ContainsKey(key);
	}

	// Token: 0x0600A371 RID: 41841 RVA: 0x003D5E08 File Offset: 0x003D4008
	public bool Remove(TKey key)
	{
		LinkedListNode<KeyValuePair<TKey, TValue>> linkedListNode;
		if (!this.m_dictionary.Remove(key, out linkedListNode))
		{
			return false;
		}
		this.m_list.Remove(linkedListNode);
		return true;
	}

	// Token: 0x0600A372 RID: 41842 RVA: 0x003D5DF7 File Offset: 0x003D3FF7
	public bool ContainsKey(TKey key)
	{
		return this.m_dictionary.ContainsKey(key);
	}

	// Token: 0x0600A373 RID: 41843 RVA: 0x003D5E34 File Offset: 0x003D4034
	public bool TryGetValue(TKey key, out TValue value)
	{
		LinkedListNode<KeyValuePair<TKey, TValue>> linkedListNode;
		if (!this.m_dictionary.TryGetValue(key, out linkedListNode))
		{
			value = default(TValue);
			return false;
		}
		value = linkedListNode.Value.Value;
		return true;
	}

	// Token: 0x17001359 RID: 4953
	public TValue this[TKey key]
	{
		get
		{
			return this.m_dictionary[key].Value.Value;
		}
		set
		{
			LinkedListNode<KeyValuePair<TKey, TValue>> linkedListNode;
			if (this.m_dictionary.TryGetValue(key, out linkedListNode))
			{
				linkedListNode.Value = new KeyValuePair<TKey, TValue>(key, value);
				return;
			}
			this.m_dictionary.Add(key, this.m_list.AddLast(new KeyValuePair<TKey, TValue>(key, value)));
		}
	}

	// Token: 0x1700135A RID: 4954
	// (get) Token: 0x0600A376 RID: 41846 RVA: 0x003D5EE1 File Offset: 0x003D40E1
	public IEnumerable<TKey> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Keys
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.Keys;
		}
	}

	// Token: 0x1700135B RID: 4955
	// (get) Token: 0x0600A377 RID: 41847 RVA: 0x003D5EE9 File Offset: 0x003D40E9
	public IEnumerable<TValue> System.Collections.Generic.IReadOnlyDictionary<TKey,TValue>.Values
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.Values;
		}
	}

	// Token: 0x1700135C RID: 4956
	// (get) Token: 0x0600A378 RID: 41848 RVA: 0x003D5EF1 File Offset: 0x003D40F1
	public ICollection<TKey> Keys
	{
		get
		{
			return new LinkedDictionary<TKey, TValue>.KeyCollection(this);
		}
	}

	// Token: 0x1700135D RID: 4957
	// (get) Token: 0x0600A379 RID: 41849 RVA: 0x003D5EFE File Offset: 0x003D40FE
	public ICollection<TValue> Values
	{
		get
		{
			return new LinkedDictionary<TKey, TValue>.ValueCollection(this);
		}
	}

	// Token: 0x1700135E RID: 4958
	// (get) Token: 0x0600A37A RID: 41850 RVA: 0x003D5F0B File Offset: 0x003D410B
	public int Count
	{
		get
		{
			return this.m_list.Count;
		}
	}

	// Token: 0x04007AC6 RID: 31430
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>> m_dictionary;

	// Token: 0x04007AC7 RID: 31431
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly LinkedList<KeyValuePair<TKey, TValue>> m_list;

	// Token: 0x02001462 RID: 5218
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly struct KeyCollection : ICollection<TKey>, IEnumerable<TKey>, IEnumerable
	{
		// Token: 0x0600A37B RID: 41851 RVA: 0x003D5F18 File Offset: 0x003D4118
		public KeyCollection(LinkedDictionary<TKey, TValue> parent)
		{
			this.m_parent = parent;
		}

		// Token: 0x0600A37C RID: 41852 RVA: 0x003D5F21 File Offset: 0x003D4121
		public IEnumerator<TKey> GetEnumerator()
		{
			return this.m_parent.m_list.Select<KeyValuePair<TKey, TValue>, TKey>((KeyValuePair<TKey, TValue> pair) => pair.Key).GetEnumerator();
		}

		// Token: 0x0600A37D RID: 41853 RVA: 0x003D5F57 File Offset: 0x003D4157
		[PublicizedFrom(EAccessModifier.Private)]
		public IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600A37E RID: 41854 RVA: 0x00006566 File Offset: 0x00004766
		public void Add(TKey item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600A37F RID: 41855 RVA: 0x003D5F5F File Offset: 0x003D415F
		public void Clear()
		{
			this.m_parent.Clear();
		}

		// Token: 0x0600A380 RID: 41856 RVA: 0x003D5F6C File Offset: 0x003D416C
		public bool Contains(TKey item)
		{
			return this.m_parent.ContainsKey(item);
		}

		// Token: 0x0600A381 RID: 41857 RVA: 0x003D5F7C File Offset: 0x003D417C
		public void CopyTo(TKey[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (arrayIndex < 0 || arrayIndex > array.Length)
			{
				throw new ArgumentOutOfRangeException("arrayIndex");
			}
			if (array.Length - arrayIndex < this.m_parent.m_list.Count)
			{
				throw new ArgumentException("Not have enough space after the given arrayIndex.", "array");
			}
			LinkedListNode<KeyValuePair<TKey, TValue>> first = this.m_parent.m_list.First;
			int i = arrayIndex;
			LinkedListNode<KeyValuePair<TKey, TValue>> linkedListNode = first;
			while (i < array.Length)
			{
				array[arrayIndex] = linkedListNode.Value.Key;
				i++;
				linkedListNode = linkedListNode.Next;
			}
		}

		// Token: 0x0600A382 RID: 41858 RVA: 0x003D6010 File Offset: 0x003D4210
		public bool Remove(TKey item)
		{
			return item != null && this.m_parent.Remove(item);
		}

		// Token: 0x1700135F RID: 4959
		// (get) Token: 0x0600A383 RID: 41859 RVA: 0x003D6028 File Offset: 0x003D4228
		public int Count
		{
			get
			{
				return this.m_parent.m_list.Count;
			}
		}

		// Token: 0x17001360 RID: 4960
		// (get) Token: 0x0600A384 RID: 41860 RVA: 0x00010C96 File Offset: 0x0000EE96
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04007AC8 RID: 31432
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly LinkedDictionary<TKey, TValue> m_parent;
	}

	// Token: 0x02001464 RID: 5220
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly struct ValueCollection : ICollection<TValue>, IEnumerable<TValue>, IEnumerable
	{
		// Token: 0x0600A388 RID: 41864 RVA: 0x003D604F File Offset: 0x003D424F
		public ValueCollection(LinkedDictionary<TKey, TValue> parent)
		{
			this.m_parent = parent;
		}

		// Token: 0x0600A389 RID: 41865 RVA: 0x003D6058 File Offset: 0x003D4258
		public IEnumerator<TValue> GetEnumerator()
		{
			return this.m_parent.m_list.Select<KeyValuePair<TKey, TValue>, TValue>((KeyValuePair<TKey, TValue> pair) => pair.Value).GetEnumerator();
		}

		// Token: 0x0600A38A RID: 41866 RVA: 0x003D608E File Offset: 0x003D428E
		[PublicizedFrom(EAccessModifier.Private)]
		public IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600A38B RID: 41867 RVA: 0x00006566 File Offset: 0x00004766
		public void Add(TValue item)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600A38C RID: 41868 RVA: 0x003D6096 File Offset: 0x003D4296
		public void Clear()
		{
			this.m_parent.Clear();
		}

		// Token: 0x0600A38D RID: 41869 RVA: 0x003D60A4 File Offset: 0x003D42A4
		public bool Contains(TValue item)
		{
			return this.m_parent.m_list.Any<KeyValuePair<TKey, TValue>>((KeyValuePair<TKey, TValue> pair) => !EqualityComparer<TValue>.Default.Equals(pair.Value, item));
		}

		// Token: 0x0600A38E RID: 41870 RVA: 0x003D60DC File Offset: 0x003D42DC
		public void CopyTo(TValue[] array, int arrayIndex)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (arrayIndex < 0 || arrayIndex > array.Length)
			{
				throw new ArgumentOutOfRangeException("arrayIndex");
			}
			if (array.Length - arrayIndex < this.m_parent.m_list.Count)
			{
				throw new ArgumentException("Not have enough space after the given arrayIndex.", "array");
			}
			LinkedListNode<KeyValuePair<TKey, TValue>> first = this.m_parent.m_list.First;
			int i = arrayIndex;
			LinkedListNode<KeyValuePair<TKey, TValue>> linkedListNode = first;
			while (i < array.Length)
			{
				array[arrayIndex] = linkedListNode.Value.Value;
				i++;
				linkedListNode = linkedListNode.Next;
			}
		}

		// Token: 0x0600A38F RID: 41871 RVA: 0x003D6170 File Offset: 0x003D4370
		public bool Remove(TValue item)
		{
			for (LinkedListNode<KeyValuePair<TKey, TValue>> linkedListNode = this.m_parent.m_list.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				if (EqualityComparer<TValue>.Default.Equals(linkedListNode.Value.Value, item))
				{
					this.m_parent.Remove(linkedListNode.Value.Key);
					return true;
				}
			}
			return false;
		}

		// Token: 0x17001361 RID: 4961
		// (get) Token: 0x0600A390 RID: 41872 RVA: 0x003D61D4 File Offset: 0x003D43D4
		public int Count
		{
			get
			{
				return this.m_parent.m_list.Count;
			}
		}

		// Token: 0x17001362 RID: 4962
		// (get) Token: 0x0600A391 RID: 41873 RVA: 0x00010C96 File Offset: 0x0000EE96
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04007ACB RID: 31435
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly LinkedDictionary<TKey, TValue> m_parent;
	}
}
