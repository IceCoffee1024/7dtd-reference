using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x020014C0 RID: 5312
public class ReadOnlyDictionaryWrapper<TKey, TValueIn, TValueOut> : IReadOnlyDictionary<TKey, TValueOut>, IEnumerable<KeyValuePair<TKey, TValueOut>>, IEnumerable, IReadOnlyCollection<KeyValuePair<TKey, TValueOut>> where TValueIn : TValueOut
{
	// Token: 0x0600A645 RID: 42565 RVA: 0x003E0214 File Offset: 0x003DE414
	public ReadOnlyDictionaryWrapper(IReadOnlyDictionary<TKey, TValueIn> dict)
	{
		this.m_dict = dict;
	}

	// Token: 0x0600A646 RID: 42566 RVA: 0x003E0223 File Offset: 0x003DE423
	public IEnumerator<KeyValuePair<TKey, TValueOut>> GetEnumerator()
	{
		foreach (KeyValuePair<TKey, TValueIn> keyValuePair in this.m_dict)
		{
			TKey tkey;
			TValueIn tvalueIn;
			keyValuePair.Deconstruct(out tkey, out tvalueIn);
			TKey tkey2 = tkey;
			TValueIn tvalueIn2 = tvalueIn;
			yield return new KeyValuePair<TKey, TValueOut>(tkey2, (TValueOut)((object)tvalueIn2));
		}
		IEnumerator<KeyValuePair<TKey, TValueIn>> enumerator = null;
		yield break;
		yield break;
	}

	// Token: 0x0600A647 RID: 42567 RVA: 0x003E0232 File Offset: 0x003DE432
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		return this.m_dict.GetEnumerator();
	}

	// Token: 0x170013B4 RID: 5044
	// (get) Token: 0x0600A648 RID: 42568 RVA: 0x003E023F File Offset: 0x003DE43F
	public int Count
	{
		get
		{
			return this.m_dict.Count;
		}
	}

	// Token: 0x0600A649 RID: 42569 RVA: 0x003E024C File Offset: 0x003DE44C
	public bool ContainsKey(TKey key)
	{
		return this.m_dict.ContainsKey(key);
	}

	// Token: 0x0600A64A RID: 42570 RVA: 0x003E025C File Offset: 0x003DE45C
	public bool TryGetValue(TKey key, out TValueOut value)
	{
		TValueIn tvalueIn;
		bool flag = this.m_dict.TryGetValue(key, out tvalueIn);
		value = (TValueOut)((object)tvalueIn);
		return flag;
	}

	// Token: 0x170013B5 RID: 5045
	public TValueOut this[TKey key]
	{
		get
		{
			return (TValueOut)((object)this.m_dict[key]);
		}
	}

	// Token: 0x170013B6 RID: 5046
	// (get) Token: 0x0600A64C RID: 42572 RVA: 0x003E02A0 File Offset: 0x003DE4A0
	public IEnumerable<TKey> Keys
	{
		get
		{
			return this.m_dict.Keys;
		}
	}

	// Token: 0x170013B7 RID: 5047
	// (get) Token: 0x0600A64D RID: 42573 RVA: 0x003E02AD File Offset: 0x003DE4AD
	public IEnumerable<TValueOut> Values
	{
		get
		{
			foreach (TValueIn tvalueIn in this.m_dict.Values)
			{
				yield return (TValueOut)((object)tvalueIn);
			}
			IEnumerator<TValueIn> enumerator = null;
			yield break;
			yield break;
		}
	}

	// Token: 0x04007BED RID: 31725
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly IReadOnlyDictionary<TKey, TValueIn> m_dict;
}
