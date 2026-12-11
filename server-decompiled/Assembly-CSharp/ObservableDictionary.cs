using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02001490 RID: 5264
public class ObservableDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IDictionary, ICollection
{
	// Token: 0x0600A4A1 RID: 42145 RVA: 0x003DA688 File Offset: 0x003D8888
	public ObservableDictionary()
		: this(new Dictionary<TKey, TValue>())
	{
	}

	// Token: 0x0600A4A2 RID: 42146 RVA: 0x003DA695 File Offset: 0x003D8895
	public ObservableDictionary(Dictionary<TKey, TValue> dictionary)
	{
		this._dictionary = dictionary;
	}

	// Token: 0x14000104 RID: 260
	// (add) Token: 0x0600A4A3 RID: 42147 RVA: 0x003DA6A4 File Offset: 0x003D88A4
	// (remove) Token: 0x0600A4A4 RID: 42148 RVA: 0x003DA6DC File Offset: 0x003D88DC
	public event DictionaryAddEventHandler<TKey, TValue> EntryAdded;

	// Token: 0x14000105 RID: 261
	// (add) Token: 0x0600A4A5 RID: 42149 RVA: 0x003DA714 File Offset: 0x003D8914
	// (remove) Token: 0x0600A4A6 RID: 42150 RVA: 0x003DA74C File Offset: 0x003D894C
	public event DictionaryRemoveEventHandler<TKey, TValue> EntryRemoved;

	// Token: 0x14000106 RID: 262
	// (add) Token: 0x0600A4A7 RID: 42151 RVA: 0x003DA784 File Offset: 0x003D8984
	// (remove) Token: 0x0600A4A8 RID: 42152 RVA: 0x003DA7BC File Offset: 0x003D89BC
	public event DictionaryUpdatedValueEventHandler<TKey, TValue> EntryUpdatedValue;

	// Token: 0x14000107 RID: 263
	// (add) Token: 0x0600A4A9 RID: 42153 RVA: 0x003DA7F4 File Offset: 0x003D89F4
	// (remove) Token: 0x0600A4AA RID: 42154 RVA: 0x003DA82C File Offset: 0x003D8A2C
	public event DictionaryEntryModifiedEventHandler<TKey, TValue> EntryModified;

	// Token: 0x0600A4AB RID: 42155 RVA: 0x003DA861 File Offset: 0x003D8A61
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnEntryModified(TKey key, TValue value, ObservableDictionary<TKey, TValue>.EChangeType action)
	{
		DictionaryEntryModifiedEventHandler<TKey, TValue> entryModified = this.EntryModified;
		if (entryModified == null)
		{
			return;
		}
		entryModified(this, new DictionaryChangedEventArgs<TKey, TValue>(key, value, action));
	}

	// Token: 0x0600A4AC RID: 42156 RVA: 0x003DA87C File Offset: 0x003D8A7C
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnEntryAdded(TKey key, TValue value)
	{
		DictionaryAddEventHandler<TKey, TValue> entryAdded = this.EntryAdded;
		if (entryAdded != null)
		{
			entryAdded(this, new DictionaryChangedEventArgs<TKey, TValue>(key, value, ObservableDictionary<TKey, TValue>.EChangeType.Added));
		}
		this.OnEntryModified(key, value, ObservableDictionary<TKey, TValue>.EChangeType.Added);
	}

	// Token: 0x0600A4AD RID: 42157 RVA: 0x003DA8A1 File Offset: 0x003D8AA1
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnEntryRemoved(TKey key, TValue value)
	{
		DictionaryRemoveEventHandler<TKey, TValue> entryRemoved = this.EntryRemoved;
		if (entryRemoved != null)
		{
			entryRemoved(this, new DictionaryChangedEventArgs<TKey, TValue>(key, value, ObservableDictionary<TKey, TValue>.EChangeType.Removed));
		}
		this.OnEntryModified(key, value, ObservableDictionary<TKey, TValue>.EChangeType.Removed);
	}

	// Token: 0x0600A4AE RID: 42158 RVA: 0x003DA8C6 File Offset: 0x003D8AC6
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnEntryUpdated(TKey key, TValue value)
	{
		DictionaryUpdatedValueEventHandler<TKey, TValue> entryUpdatedValue = this.EntryUpdatedValue;
		if (entryUpdatedValue != null)
		{
			entryUpdatedValue(this, new DictionaryChangedEventArgs<TKey, TValue>(key, value, ObservableDictionary<TKey, TValue>.EChangeType.Updated));
		}
		this.OnEntryModified(key, value, ObservableDictionary<TKey, TValue>.EChangeType.Updated);
	}

	// Token: 0x0600A4AF RID: 42159 RVA: 0x003DA8EB File Offset: 0x003D8AEB
	public void Add(TKey key, TValue value)
	{
		this._dictionary.Add(key, value);
		this.OnEntryAdded(key, value);
	}

	// Token: 0x0600A4B0 RID: 42160 RVA: 0x003DA904 File Offset: 0x003D8B04
	public bool Remove(TKey key)
	{
		TValue tvalue;
		if (this._dictionary.TryGetValue(key, out tvalue) && this._dictionary.Remove(key))
		{
			this.OnEntryRemoved(key, tvalue);
			return true;
		}
		return false;
	}

	// Token: 0x17001387 RID: 4999
	public TValue this[TKey key]
	{
		get
		{
			return this._dictionary[key];
		}
		set
		{
			if (this._dictionary.ContainsKey(key))
			{
				this._dictionary[key] = value;
				this.OnEntryUpdated(key, value);
				return;
			}
			this._dictionary[key] = value;
			this.OnEntryAdded(key, value);
		}
	}

	// Token: 0x17001388 RID: 5000
	// (get) Token: 0x0600A4B3 RID: 42163 RVA: 0x003DA983 File Offset: 0x003D8B83
	public ICollection<TKey> Keys
	{
		get
		{
			return this._dictionary.Keys;
		}
	}

	// Token: 0x17001389 RID: 5001
	// (get) Token: 0x0600A4B4 RID: 42164 RVA: 0x003DA990 File Offset: 0x003D8B90
	public ICollection<TValue> Values
	{
		get
		{
			return this._dictionary.Values;
		}
	}

	// Token: 0x0600A4B5 RID: 42165 RVA: 0x003DA99D File Offset: 0x003D8B9D
	public bool ContainsKey(TKey key)
	{
		return this._dictionary.ContainsKey(key);
	}

	// Token: 0x0600A4B6 RID: 42166 RVA: 0x003DA9AB File Offset: 0x003D8BAB
	public bool TryGetValue(TKey key, out TValue value)
	{
		return this._dictionary.TryGetValue(key, out value);
	}

	// Token: 0x0600A4B7 RID: 42167 RVA: 0x003DA9BA File Offset: 0x003D8BBA
	public void Add(KeyValuePair<TKey, TValue> item)
	{
		this.Add(item.Key, item.Value);
	}

	// Token: 0x0600A4B8 RID: 42168 RVA: 0x003DA9D0 File Offset: 0x003D8BD0
	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		return this.Remove(item.Key);
	}

	// Token: 0x0600A4B9 RID: 42169 RVA: 0x003DA9DF File Offset: 0x003D8BDF
	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return this._dictionary.ContainsKey(item.Key) && EqualityComparer<TValue>.Default.Equals(this._dictionary[item.Key], item.Value);
	}

	// Token: 0x0600A4BA RID: 42170 RVA: 0x003DAA1A File Offset: 0x003D8C1A
	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		((ICollection<KeyValuePair<TKey, TValue>>)this._dictionary).CopyTo(array, arrayIndex);
	}

	// Token: 0x1700138A RID: 5002
	// (get) Token: 0x0600A4BB RID: 42171 RVA: 0x003DAA29 File Offset: 0x003D8C29
	public int Count
	{
		get
		{
			return this._dictionary.Count;
		}
	}

	// Token: 0x1700138B RID: 5003
	// (get) Token: 0x0600A4BC RID: 42172 RVA: 0x00010C96 File Offset: 0x0000EE96
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600A4BD RID: 42173 RVA: 0x003DAA38 File Offset: 0x003D8C38
	public void Clear()
	{
		foreach (TKey tkey in new List<TKey>(this._dictionary.Keys))
		{
			this.Remove(tkey);
		}
	}

	// Token: 0x0600A4BE RID: 42174 RVA: 0x003DAA98 File Offset: 0x003D8C98
	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return this._dictionary.GetEnumerator();
	}

	// Token: 0x0600A4BF RID: 42175 RVA: 0x003DAA98 File Offset: 0x003D8C98
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		return this._dictionary.GetEnumerator();
	}

	// Token: 0x0600A4C0 RID: 42176 RVA: 0x003DAAAA File Offset: 0x003D8CAA
	[PublicizedFrom(EAccessModifier.Private)]
	public void System.Collections.ICollection.CopyTo(Array array, int index)
	{
		((ICollection)this._dictionary).CopyTo(array, index);
	}

	// Token: 0x1700138C RID: 5004
	// (get) Token: 0x0600A4C1 RID: 42177 RVA: 0x003DAAB9 File Offset: 0x003D8CB9
	public bool System.Collections.ICollection.IsSynchronized
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return ((ICollection)this._dictionary).IsSynchronized;
		}
	}

	// Token: 0x1700138D RID: 5005
	// (get) Token: 0x0600A4C2 RID: 42178 RVA: 0x003DAAC6 File Offset: 0x003D8CC6
	public object System.Collections.ICollection.SyncRoot
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return ((ICollection)this._dictionary).SyncRoot;
		}
	}

	// Token: 0x1700138E RID: 5006
	// (get) Token: 0x0600A4C3 RID: 42179 RVA: 0x003DAAD3 File Offset: 0x003D8CD3
	public bool System.Collections.IDictionary.IsFixedSize
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return ((IDictionary)this._dictionary).IsFixedSize;
		}
	}

	// Token: 0x1700138F RID: 5007
	// (get) Token: 0x0600A4C4 RID: 42180 RVA: 0x003DAAE0 File Offset: 0x003D8CE0
	public bool System.Collections.IDictionary.IsReadOnly
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return ((IDictionary)this._dictionary).IsReadOnly;
		}
	}

	// Token: 0x17001390 RID: 5008
	// (get) Token: 0x0600A4C5 RID: 42181 RVA: 0x003DAAED File Offset: 0x003D8CED
	public ICollection System.Collections.IDictionary.Keys
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return ((IDictionary)this._dictionary).Keys;
		}
	}

	// Token: 0x17001391 RID: 5009
	// (get) Token: 0x0600A4C6 RID: 42182 RVA: 0x003DAAFA File Offset: 0x003D8CFA
	public ICollection System.Collections.IDictionary.Values
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return ((IDictionary)this._dictionary).Values;
		}
	}

	// Token: 0x17001392 RID: 5010
	public object this[object key]
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return ((IDictionary)this._dictionary)[key];
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			((IDictionary)this._dictionary)[key] = value;
		}
	}

	// Token: 0x0600A4C9 RID: 42185 RVA: 0x003DAB24 File Offset: 0x003D8D24
	[PublicizedFrom(EAccessModifier.Private)]
	public void System.Collections.IDictionary.Add(object key, object value)
	{
		((IDictionary)this._dictionary).Add(key, value);
	}

	// Token: 0x0600A4CA RID: 42186 RVA: 0x003DAB33 File Offset: 0x003D8D33
	[PublicizedFrom(EAccessModifier.Private)]
	public bool System.Collections.IDictionary.Contains(object key)
	{
		return ((IDictionary)this._dictionary).Contains(key);
	}

	// Token: 0x0600A4CB RID: 42187 RVA: 0x003DAB41 File Offset: 0x003D8D41
	[PublicizedFrom(EAccessModifier.Private)]
	public IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator()
	{
		return ((IDictionary)this._dictionary).GetEnumerator();
	}

	// Token: 0x0600A4CC RID: 42188 RVA: 0x003DAB4E File Offset: 0x003D8D4E
	[PublicizedFrom(EAccessModifier.Private)]
	public void System.Collections.IDictionary.Remove(object key)
	{
		((IDictionary)this._dictionary).Remove(key);
	}

	// Token: 0x04007B5D RID: 31581
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<TKey, TValue> _dictionary;

	// Token: 0x02001491 RID: 5265
	public enum EChangeType
	{
		// Token: 0x04007B63 RID: 31587
		Added,
		// Token: 0x04007B64 RID: 31588
		Removed,
		// Token: 0x04007B65 RID: 31589
		Updated
	}
}
