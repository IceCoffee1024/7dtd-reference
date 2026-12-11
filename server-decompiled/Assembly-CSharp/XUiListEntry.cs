using System;

// Token: 0x02000EA8 RID: 3752
public abstract class XUiListEntry<T> : IComparable<T> where T : XUiListEntry<T>
{
	// Token: 0x060073D8 RID: 29656
	public abstract int CompareTo(T _otherEntry);

	// Token: 0x060073D9 RID: 29657 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool MatchesSearch(string _searchString)
	{
		return true;
	}

	// Token: 0x17000D8E RID: 3470
	// (get) Token: 0x060073DA RID: 29658 RVA: 0x002C3905 File Offset: 0x002C1B05
	// (set) Token: 0x060073DB RID: 29659 RVA: 0x002C390D File Offset: 0x002C1B0D
	public virtual bool UiDirty { get; set; }

	// Token: 0x060073DC RID: 29660 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiListEntry()
	{
	}
}
