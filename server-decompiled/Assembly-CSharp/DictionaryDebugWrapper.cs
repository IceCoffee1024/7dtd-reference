using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x0200140B RID: 5131
public sealed class DictionaryDebugWrapper<TKey, TValue> : CollectionDebugWrapper<KeyValuePair<TKey, TValue>>, IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	// Token: 0x0600A0B7 RID: 41143 RVA: 0x003CA7D2 File Offset: 0x003C89D2
	public DictionaryDebugWrapper()
		: this(new Dictionary<TKey, TValue>())
	{
	}

	// Token: 0x0600A0B8 RID: 41144 RVA: 0x003CA7DF File Offset: 0x003C89DF
	public DictionaryDebugWrapper(IDictionary<TKey, TValue> dictionary)
		: this(null, dictionary)
	{
	}

	// Token: 0x0600A0B9 RID: 41145 RVA: 0x003CA7E9 File Offset: 0x003C89E9
	public DictionaryDebugWrapper(DebugWrapper parent, IDictionary<TKey, TValue> dictionary)
		: base(parent, dictionary)
	{
		this.m_dictionary = dictionary;
		this.Keys = new CollectionDebugWrapper<TKey>(this, this.m_dictionary.Keys);
		this.Values = new CollectionDebugWrapper<TValue>(this, this.m_dictionary.Values);
	}

	// Token: 0x0600A0BA RID: 41146 RVA: 0x003CA828 File Offset: 0x003C8A28
	public void Add(TKey key, TValue value)
	{
		using (base.DebugReadWriteScope())
		{
			this.m_dictionary.Add(key, value);
		}
	}

	// Token: 0x0600A0BB RID: 41147 RVA: 0x003CA868 File Offset: 0x003C8A68
	public bool ContainsKey(TKey key)
	{
		bool flag;
		using (base.DebugReadScope())
		{
			flag = this.m_dictionary.ContainsKey(key);
		}
		return flag;
	}

	// Token: 0x0600A0BC RID: 41148 RVA: 0x003CA8A8 File Offset: 0x003C8AA8
	public bool Remove(TKey key)
	{
		bool flag;
		using (base.DebugReadWriteScope())
		{
			flag = this.m_dictionary.Remove(key);
		}
		return flag;
	}

	// Token: 0x0600A0BD RID: 41149 RVA: 0x003CA8E8 File Offset: 0x003C8AE8
	public bool TryGetValue(TKey key, out TValue value)
	{
		bool flag;
		using (base.DebugReadScope())
		{
			flag = this.m_dictionary.TryGetValue(key, out value);
		}
		return flag;
	}

	// Token: 0x1700132C RID: 4908
	public TValue this[TKey key]
	{
		get
		{
			TValue tvalue;
			using (base.DebugReadScope())
			{
				tvalue = this.m_dictionary[key];
			}
			return tvalue;
		}
		set
		{
			using (base.DebugReadWriteScope())
			{
				this.m_dictionary[key] = value;
			}
		}
	}

	// Token: 0x1700132D RID: 4909
	// (get) Token: 0x0600A0C0 RID: 41152 RVA: 0x003CA9A8 File Offset: 0x003C8BA8
	public ICollection<TKey> Keys { get; }

	// Token: 0x1700132E RID: 4910
	// (get) Token: 0x0600A0C1 RID: 41153 RVA: 0x003CA9B0 File Offset: 0x003C8BB0
	public ICollection<TValue> Values { get; }

	// Token: 0x040079B3 RID: 31155
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly IDictionary<TKey, TValue> m_dictionary;
}
