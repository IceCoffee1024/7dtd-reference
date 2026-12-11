using System;
using System.Collections.Generic;

// Token: 0x020013D8 RID: 5080
public sealed class BiDictionary<TKey, TValue>
{
	// Token: 0x06009FBA RID: 40890 RVA: 0x003C6394 File Offset: 0x003C4594
	public void Add(TKey key, TValue value)
	{
		if (this.m_keyToValue.ContainsKey(key))
		{
			throw new ArgumentException("Key already in dictionary.", "key");
		}
		if (this.m_valueToKey.ContainsKey(value))
		{
			throw new ArgumentException("Value already in dictionary.", "value");
		}
		this.m_keyToValue.Add(key, value);
		this.m_valueToKey.Add(value, key);
	}

	// Token: 0x06009FBB RID: 40891 RVA: 0x003C63F7 File Offset: 0x003C45F7
	public bool ContainsKey(TKey key)
	{
		return this.m_keyToValue.ContainsKey(key);
	}

	// Token: 0x06009FBC RID: 40892 RVA: 0x003C6405 File Offset: 0x003C4605
	public bool ContainsValue(TValue value)
	{
		return this.m_valueToKey.ContainsKey(value);
	}

	// Token: 0x06009FBD RID: 40893 RVA: 0x003C6413 File Offset: 0x003C4613
	public bool TryGetByKey(TKey key, out TValue value)
	{
		return this.m_keyToValue.TryGetValue(key, out value);
	}

	// Token: 0x06009FBE RID: 40894 RVA: 0x003C6422 File Offset: 0x003C4622
	public bool TryGetByValue(TValue value, out TKey key)
	{
		return this.m_valueToKey.TryGetValue(value, out key);
	}

	// Token: 0x06009FBF RID: 40895 RVA: 0x003C6434 File Offset: 0x003C4634
	public bool RemoveByKey(TKey key)
	{
		TValue tvalue;
		if (!this.m_keyToValue.Remove(key, out tvalue))
		{
			return false;
		}
		this.m_valueToKey.Remove(tvalue);
		return true;
	}

	// Token: 0x06009FC0 RID: 40896 RVA: 0x003C6464 File Offset: 0x003C4664
	public bool RemoveByValue(TValue value)
	{
		TKey tkey;
		if (!this.m_valueToKey.Remove(value, out tkey))
		{
			return false;
		}
		this.m_keyToValue.Remove(tkey);
		return true;
	}

	// Token: 0x040078FE RID: 30974
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<TKey, TValue> m_keyToValue = new Dictionary<TKey, TValue>();

	// Token: 0x040078FF RID: 30975
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<TValue, TKey> m_valueToKey = new Dictionary<TValue, TKey>();
}
