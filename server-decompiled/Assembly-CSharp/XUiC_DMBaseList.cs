using System;

// Token: 0x02000D9B RID: 3483
public abstract class XUiC_DMBaseList<T> : XUiC_List<T> where T : XUiListEntry<T>
{
	// Token: 0x1400008E RID: 142
	// (add) Token: 0x06006925 RID: 26917 RVA: 0x0029C500 File Offset: 0x0029A700
	// (remove) Token: 0x06006926 RID: 26918 RVA: 0x0029C538 File Offset: 0x0029A738
	public event XUiC_DMBaseList<T>.ListEntryHoveredDelegate OnEntryHovered;

	// Token: 0x06006927 RID: 26919 RVA: 0x0029C570 File Offset: 0x0029A770
	public override void Init()
	{
		base.Init();
		XUiC_List<T>.XUiC_ListEntry[] listEntryControllers = this.listEntryControllers;
		for (int i = 0; i < listEntryControllers.Length; i++)
		{
			listEntryControllers[i].OnHover += this.childElementHovered;
		}
		foreach (XUiController xuiController in this.pager.Children)
		{
			xuiController.OnHover += this.childElementHovered;
		}
		base.PageContentsChanged += this.pageContentsChangedHandler;
		this.searchBox.OnHover += this.childElementHovered;
	}

	// Token: 0x06006928 RID: 26920 RVA: 0x0029C62C File Offset: 0x0029A82C
	[PublicizedFrom(EAccessModifier.Protected)]
	public void pageContentsChangedHandler(XUiC_List<T> _list)
	{
		if (this.hoveredElement == null || this.OnEntryHovered == null)
		{
			return;
		}
		T t = default(T);
		XUiC_List<T>.XUiC_ListEntry xuiC_ListEntry = this.hoveredElement as XUiC_List<T>.XUiC_ListEntry;
		if (xuiC_ListEntry != null)
		{
			t = xuiC_ListEntry.GetEntry();
		}
		this.OnEntryHovered(t, false);
		this.OnEntryHovered(t, true);
	}

	// Token: 0x06006929 RID: 26921 RVA: 0x0029C684 File Offset: 0x0029A884
	[PublicizedFrom(EAccessModifier.Protected)]
	public void childElementHovered(XUiController _sender, bool _isOver)
	{
		this.hoveredElement = (_isOver ? _sender : null);
		XUiC_List<T>.XUiC_ListEntry xuiC_ListEntry = _sender as XUiC_List<T>.XUiC_ListEntry;
		XUiC_DMBaseList<T>.ListEntryHoveredDelegate onEntryHovered = this.OnEntryHovered;
		if (onEntryHovered == null)
		{
			return;
		}
		onEntryHovered((xuiC_ListEntry != null) ? xuiC_ListEntry.GetEntry() : default(T), _isOver);
	}

	// Token: 0x0600692A RID: 26922 RVA: 0x0029C6CA File Offset: 0x0029A8CA
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_DMBaseList()
	{
	}

	// Token: 0x04005112 RID: 20754
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiController hoveredElement;

	// Token: 0x02000D9C RID: 3484
	// (Invoke) Token: 0x0600692C RID: 26924
	public delegate void ListEntryHoveredDelegate(T _entry, bool _isOver);
}
