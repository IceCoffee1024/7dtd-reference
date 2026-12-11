using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02001071 RID: 4209
[Preserve]
public class XUiC_SignStackGrid : XUiController
{
	// Token: 0x17000FAF RID: 4015
	// (get) Token: 0x0600854F RID: 34127 RVA: 0x0032E0FC File Offset: 0x0032C2FC
	// (set) Token: 0x06008550 RID: 34128 RVA: 0x0032E104 File Offset: 0x0032C304
	public int Length
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000FB0 RID: 4016
	// (get) Token: 0x06008551 RID: 34129 RVA: 0x0032E10D File Offset: 0x0032C30D
	// (set) Token: 0x06008552 RID: 34130 RVA: 0x0032E115 File Offset: 0x0032C315
	public int Page
	{
		get
		{
			return this.page;
		}
		set
		{
			this.page = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x06008553 RID: 34131 RVA: 0x0032E125 File Offset: 0x0032C325
	public override void Init()
	{
		base.Init();
		this.signStackControllers = base.GetChildrenByType<XUiC_SignStack>(null);
		this.Length = this.signStackControllers.Length;
		this.IsDirty = false;
	}

	// Token: 0x06008554 RID: 34132 RVA: 0x0032E150 File Offset: 0x0032C350
	public void SetSignIds(List<GlobalSignId> signIdList, GlobalSignId newSelectedId)
	{
		this.xui.GetChildByType<XUiC_SignGalleryWindow>();
		int count = signIdList.Count;
		this.currentList = signIdList;
		this.selectedId = newSelectedId;
		for (int i = 0; i < this.Length; i++)
		{
			int num = i + this.Length * this.page;
			XUiC_SignStack xuiC_SignStack = this.signStackControllers[i];
			if (num < count)
			{
				xuiC_SignStack.SignId = signIdList[num];
				if (xuiC_SignStack.SignId == this.selectedId)
				{
					xuiC_SignStack.IsSelected = true;
				}
				else if (xuiC_SignStack.IsSelected)
				{
					xuiC_SignStack.IsSelected = false;
				}
			}
			else
			{
				xuiC_SignStack.SignId = GlobalSignId.InvalidId;
				if (xuiC_SignStack.IsSelected)
				{
					xuiC_SignStack.IsSelected = false;
				}
			}
		}
		this.IsDirty = false;
	}

	// Token: 0x06008555 RID: 34133 RVA: 0x00302B26 File Offset: 0x00300D26
	public override void OnOpen()
	{
		if (base.ViewComponent != null && !base.ViewComponent.IsVisible)
		{
			base.ViewComponent.IsVisible = true;
		}
	}

	// Token: 0x06008556 RID: 34134 RVA: 0x002EFFC9 File Offset: 0x002EE1C9
	public override void OnClose()
	{
		if (base.ViewComponent != null && base.ViewComponent.IsVisible)
		{
			base.ViewComponent.IsVisible = false;
		}
	}

	// Token: 0x06008557 RID: 34135 RVA: 0x0032E207 File Offset: 0x0032C407
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.IsDirty)
		{
			this.SetSignIds(this.currentList, this.selectedId);
			this.IsDirty = false;
		}
	}

	// Token: 0x040062E1 RID: 25313
	[PublicizedFrom(EAccessModifier.Protected)]
	public int curPageIdx;

	// Token: 0x040062E2 RID: 25314
	[PublicizedFrom(EAccessModifier.Protected)]
	public int numPages;

	// Token: 0x040062E3 RID: 25315
	[PublicizedFrom(EAccessModifier.Private)]
	public int page;

	// Token: 0x040062E4 RID: 25316
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_SignStack[] signStackControllers;

	// Token: 0x040062E5 RID: 25317
	[PublicizedFrom(EAccessModifier.Private)]
	public GlobalSignId selectedId;

	// Token: 0x040062E6 RID: 25318
	[PublicizedFrom(EAccessModifier.Private)]
	public List<GlobalSignId> currentList;
}
