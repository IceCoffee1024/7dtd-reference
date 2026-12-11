using System;
using System.Collections.Generic;

// Token: 0x0200142A RID: 5162
public class EnumDictionary<TKey, TValue> : Dictionary<TKey, TValue> where TKey : struct, IConvertible
{
	// Token: 0x0600A198 RID: 41368 RVA: 0x003CD9CD File Offset: 0x003CBBCD
	public EnumDictionary()
		: base(new FastEnumIntEqualityComparer<TKey>())
	{
	}

	// Token: 0x0600A199 RID: 41369 RVA: 0x003CD9DA File Offset: 0x003CBBDA
	public EnumDictionary(int capacity)
		: base(capacity, new FastEnumIntEqualityComparer<TKey>())
	{
	}

	// Token: 0x0600A19A RID: 41370 RVA: 0x003CD9E8 File Offset: 0x003CBBE8
	public EnumDictionary(IDictionary<TKey, TValue> dictionary)
		: base(dictionary, new FastEnumIntEqualityComparer<TKey>())
	{
	}

	// Token: 0x0600A19B RID: 41371 RVA: 0x003CD9F6 File Offset: 0x003CBBF6
	[Obsolete("EnumDictionary constructors with explicit comparer are deprecated in favor of the variants without, as these automatically set the appropriate comparer for the enum key type.", true)]
	public EnumDictionary(IEqualityComparer<TKey> comparer)
		: base(comparer)
	{
	}

	// Token: 0x0600A19C RID: 41372 RVA: 0x003CD9FF File Offset: 0x003CBBFF
	[Obsolete("EnumDictionary constructors with explicit comparer are deprecated in favor of the variants without, as these automatically set the appropriate comparer for the enum key type.", true)]
	public EnumDictionary(int capacity, IEqualityComparer<TKey> comparer)
		: base(capacity, comparer)
	{
	}

	// Token: 0x0600A19D RID: 41373 RVA: 0x003CDA09 File Offset: 0x003CBC09
	[Obsolete("EnumDictionary constructors with explicit comparer are deprecated in favor of the variants without, as these automatically set the appropriate comparer for the enum key type.", true)]
	public EnumDictionary(IDictionary<TKey, TValue> dictionary, IEqualityComparer<TKey> comparer)
		: base(dictionary, comparer)
	{
	}
}
