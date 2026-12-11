using System;
using System.Collections.Generic;

// Token: 0x020013F1 RID: 5105
public class CaseInsensitiveStringDictionary<TValue> : Dictionary<string, TValue>
{
	// Token: 0x0600A02C RID: 41004 RVA: 0x003C829F File Offset: 0x003C649F
	public CaseInsensitiveStringDictionary()
		: base(StringComparer.OrdinalIgnoreCase)
	{
	}

	// Token: 0x0600A02D RID: 41005 RVA: 0x003C82AC File Offset: 0x003C64AC
	public CaseInsensitiveStringDictionary(int _capacity)
		: base(_capacity, StringComparer.OrdinalIgnoreCase)
	{
	}

	// Token: 0x0600A02E RID: 41006 RVA: 0x003C82BA File Offset: 0x003C64BA
	public CaseInsensitiveStringDictionary(IDictionary<string, TValue> _dictionary)
		: base(_dictionary, StringComparer.OrdinalIgnoreCase)
	{
	}

	// Token: 0x0600A02F RID: 41007 RVA: 0x003C82C8 File Offset: 0x003C64C8
	[Obsolete("CaseInsensitiveStringDictionary constructors with explicit comparer are deprecated in favor of the variants without, as these automatically set the appropriate comparer for the enum key type.", true)]
	public CaseInsensitiveStringDictionary(IEqualityComparer<string> _comparer)
		: base(_comparer)
	{
	}

	// Token: 0x0600A030 RID: 41008 RVA: 0x003C82D1 File Offset: 0x003C64D1
	[Obsolete("CaseInsensitiveStringDictionary constructors with explicit comparer are deprecated in favor of the variants without, as these automatically set the appropriate comparer for the enum key type.", true)]
	public CaseInsensitiveStringDictionary(int _capacity, IEqualityComparer<string> _comparer)
		: base(_capacity, _comparer)
	{
	}

	// Token: 0x0600A031 RID: 41009 RVA: 0x003C82DB File Offset: 0x003C64DB
	[Obsolete("CaseInsensitiveStringDictionary constructors with explicit comparer are deprecated in favor of the variants without, as these automatically set the appropriate comparer for the enum key type.", true)]
	public CaseInsensitiveStringDictionary(IDictionary<string, TValue> _dictionary, IEqualityComparer<string> _comparer)
		: base(_dictionary, _comparer)
	{
	}
}
