using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x020014F9 RID: 5369
public class StringSpanDictionary<T> : IDictionary<string, T>, ICollection<KeyValuePair<string, T>>, IEnumerable<KeyValuePair<string, T>>, IEnumerable, IReadOnlyDictionary<string, T>, IReadOnlyCollection<KeyValuePair<string, T>>
{
	// Token: 0x0600A819 RID: 43033 RVA: 0x003EA870 File Offset: 0x003E8A70
	public StringSpanDictionary()
		: this(new Dictionary<string, T>())
	{
	}

	// Token: 0x0600A81A RID: 43034 RVA: 0x003EA87D File Offset: 0x003E8A7D
	public StringSpanDictionary(IDictionary<string, T> dict)
	{
		this.m_dict = dict;
		this.m_hashToKeys = new Dictionary<int, List<string>>();
	}

	// Token: 0x0600A81B RID: 43035 RVA: 0x003EA897 File Offset: 0x003E8A97
	[PublicizedFrom(EAccessModifier.Private)]
	public static int GenerateHash(StringSpan key)
	{
		return key.GetHashCode();
	}

	// Token: 0x0600A81C RID: 43036 RVA: 0x003EA8A8 File Offset: 0x003E8AA8
	[PublicizedFrom(EAccessModifier.Private)]
	public void AddHash(string key)
	{
		int num = StringSpanDictionary<T>.GenerateHash(key);
		List<string> list;
		if (!this.m_hashToKeys.TryGetValue(num, out list))
		{
			list = new List<string>();
			this.m_hashToKeys.Add(num, list);
		}
		using (List<string>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current == key)
				{
					return;
				}
			}
		}
		list.Add(key);
	}

	// Token: 0x0600A81D RID: 43037 RVA: 0x003EA930 File Offset: 0x003E8B30
	[PublicizedFrom(EAccessModifier.Private)]
	public void RemoveHash(string key)
	{
		int num = StringSpanDictionary<T>.GenerateHash(key);
		List<string> list;
		if (!this.m_hashToKeys.TryGetValue(num, out list))
		{
			return;
		}
		list.Remove(key);
		if (list.Count > 0)
		{
			return;
		}
		this.m_hashToKeys.Remove(num);
	}

	// Token: 0x0600A81E RID: 43038 RVA: 0x003EA97C File Offset: 0x003E8B7C
	[PublicizedFrom(EAccessModifier.Private)]
	public bool TryGetStringFromHashedKeys(StringSpan spanKey, out string stringKey)
	{
		int num = StringSpanDictionary<T>.GenerateHash(spanKey);
		List<string> list;
		if (!this.m_hashToKeys.TryGetValue(num, out list))
		{
			stringKey = null;
			return false;
		}
		foreach (string text in list)
		{
			if (!(text != spanKey))
			{
				stringKey = text;
				return true;
			}
		}
		stringKey = null;
		return false;
	}

	// Token: 0x0600A81F RID: 43039 RVA: 0x003EA9FC File Offset: 0x003E8BFC
	public void Add(StringSpan key, T value)
	{
		string text;
		if (!this.TryGetStringFromHashedKeys(key, out text))
		{
			this.Add(key.ToString(), value);
			return;
		}
		this.Add(text, value);
	}

	// Token: 0x0600A820 RID: 43040 RVA: 0x003EAA34 File Offset: 0x003E8C34
	public bool ContainsKey(StringSpan key)
	{
		string text;
		return this.TryGetStringFromHashedKeys(key, out text) && this.ContainsKey(text);
	}

	// Token: 0x0600A821 RID: 43041 RVA: 0x003EAA58 File Offset: 0x003E8C58
	public bool Remove(StringSpan key)
	{
		string text;
		return this.TryGetStringFromHashedKeys(key, out text) && this.Remove(text);
	}

	// Token: 0x0600A822 RID: 43042 RVA: 0x003EAA7C File Offset: 0x003E8C7C
	public bool TryGetValue(StringSpan key, out T value)
	{
		string text;
		if (!this.TryGetStringFromHashedKeys(key, out text))
		{
			value = default(T);
			return false;
		}
		return this.TryGetValue(text, out value);
	}

	// Token: 0x170013E6 RID: 5094
	public T this[StringSpan key]
	{
		get
		{
			string text;
			if (!this.TryGetStringFromHashedKeys(key, out text))
			{
				throw new KeyNotFoundException();
			}
			return this[text];
		}
		set
		{
			string text;
			if (!this.TryGetStringFromHashedKeys(key, out text))
			{
				this[key.ToString()] = value;
				return;
			}
			this[text] = value;
		}
	}

	// Token: 0x0600A825 RID: 43045 RVA: 0x003EAB05 File Offset: 0x003E8D05
	public IEnumerator<KeyValuePair<string, T>> GetEnumerator()
	{
		return this.m_dict.GetEnumerator();
	}

	// Token: 0x0600A826 RID: 43046 RVA: 0x003EAB05 File Offset: 0x003E8D05
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		return this.m_dict.GetEnumerator();
	}

	// Token: 0x0600A827 RID: 43047 RVA: 0x003EAB12 File Offset: 0x003E8D12
	[PublicizedFrom(EAccessModifier.Private)]
	public void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,T>>.Add(KeyValuePair<string, T> item)
	{
		this.Add(item.Key, item.Value);
	}

	// Token: 0x0600A828 RID: 43048 RVA: 0x003EAB28 File Offset: 0x003E8D28
	public void Clear()
	{
		this.m_dict.Clear();
		this.m_hashToKeys.Clear();
	}

	// Token: 0x0600A829 RID: 43049 RVA: 0x003EAB40 File Offset: 0x003E8D40
	public bool Contains(KeyValuePair<string, T> item)
	{
		return this.m_dict.Contains(item);
	}

	// Token: 0x0600A82A RID: 43050 RVA: 0x003EAB4E File Offset: 0x003E8D4E
	[PublicizedFrom(EAccessModifier.Private)]
	public void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,T>>.CopyTo(KeyValuePair<string, T>[] array, int arrayIndex)
	{
		this.m_dict.CopyTo(array, arrayIndex);
	}

	// Token: 0x0600A82B RID: 43051 RVA: 0x003EAB5D File Offset: 0x003E8D5D
	[PublicizedFrom(EAccessModifier.Private)]
	public bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,T>>.Remove(KeyValuePair<string, T> item)
	{
		bool flag = this.m_dict.Remove(item);
		if (!this.m_dict.ContainsKey(item.Key))
		{
			this.RemoveHash(item.Key);
		}
		return flag;
	}

	// Token: 0x170013E7 RID: 5095
	// (get) Token: 0x0600A82C RID: 43052 RVA: 0x003EAB8C File Offset: 0x003E8D8C
	public int Count
	{
		get
		{
			return this.m_dict.Count;
		}
	}

	// Token: 0x170013E8 RID: 5096
	// (get) Token: 0x0600A82D RID: 43053 RVA: 0x003EAB99 File Offset: 0x003E8D99
	public bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,T>>.IsReadOnly
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.m_dict.IsReadOnly;
		}
	}

	// Token: 0x0600A82E RID: 43054 RVA: 0x003EABA6 File Offset: 0x003E8DA6
	public void Add(string key, T value)
	{
		this.m_dict.Add(key, value);
		this.AddHash(key);
	}

	// Token: 0x0600A82F RID: 43055 RVA: 0x003EABBC File Offset: 0x003E8DBC
	public bool ContainsKey(string key)
	{
		return this.m_dict.ContainsKey(key);
	}

	// Token: 0x0600A830 RID: 43056 RVA: 0x003EABCA File Offset: 0x003E8DCA
	public bool Remove(string key)
	{
		bool flag = this.m_dict.Remove(key);
		if (!this.m_dict.ContainsKey(key))
		{
			this.RemoveHash(key);
		}
		return flag;
	}

	// Token: 0x0600A831 RID: 43057 RVA: 0x003EABED File Offset: 0x003E8DED
	public bool TryGetValue(string key, out T value)
	{
		return this.m_dict.TryGetValue(key, out value);
	}

	// Token: 0x170013E9 RID: 5097
	public T this[string key]
	{
		get
		{
			return this.m_dict[key];
		}
		set
		{
			this.m_dict[key] = value;
			this.AddHash(key);
		}
	}

	// Token: 0x170013EA RID: 5098
	// (get) Token: 0x0600A834 RID: 43060 RVA: 0x003EAC20 File Offset: 0x003E8E20
	public ICollection<string> Keys
	{
		get
		{
			return this.m_dict.Keys;
		}
	}

	// Token: 0x170013EB RID: 5099
	// (get) Token: 0x0600A835 RID: 43061 RVA: 0x003EAC2D File Offset: 0x003E8E2D
	public ICollection<T> Values
	{
		get
		{
			return this.m_dict.Values;
		}
	}

	// Token: 0x170013EC RID: 5100
	// (get) Token: 0x0600A836 RID: 43062 RVA: 0x003EAC20 File Offset: 0x003E8E20
	public IEnumerable<string> System.Collections.Generic.IReadOnlyDictionary<System.String,T>.Keys
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.m_dict.Keys;
		}
	}

	// Token: 0x170013ED RID: 5101
	// (get) Token: 0x0600A837 RID: 43063 RVA: 0x003EAC2D File Offset: 0x003E8E2D
	public IEnumerable<T> System.Collections.Generic.IReadOnlyDictionary<System.String,T>.Values
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.m_dict.Values;
		}
	}

	// Token: 0x04007CC2 RID: 31938
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly IDictionary<string, T> m_dict;

	// Token: 0x04007CC3 RID: 31939
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<int, List<string>> m_hashToKeys;
}
