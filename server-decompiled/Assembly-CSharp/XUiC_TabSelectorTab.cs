using System;
using UnityEngine.Scripting;

// Token: 0x02000EB9 RID: 3769
[Preserve]
public class XUiC_TabSelectorTab : XUiController
{
	// Token: 0x17000DC4 RID: 3524
	// (get) Token: 0x060074B9 RID: 29881 RVA: 0x002C6247 File Offset: 0x002C4447
	// (set) Token: 0x060074BA RID: 29882 RVA: 0x002C624F File Offset: 0x002C444F
	[XuiXmlAttribute("tab_key", false)]
	public string TabKey
	{
		get
		{
			return this.tabKey;
		}
		set
		{
			if (this.tabKey == value)
			{
				return;
			}
			this.tabKey = value;
			this.TabHeaderText = Localization.Get(this.tabKey, false, null);
			this.IsDirty = true;
		}
	}

	// Token: 0x17000DC5 RID: 3525
	// (get) Token: 0x060074BB RID: 29883 RVA: 0x002C6281 File Offset: 0x002C4481
	// (set) Token: 0x060074BC RID: 29884 RVA: 0x002C6289 File Offset: 0x002C4489
	[XuiXmlAttribute("tab_caption", false)]
	public string TabHeaderText
	{
		get
		{
			return this.tabHeaderText;
		}
		set
		{
			if (this.tabHeaderText == value)
			{
				return;
			}
			this.tabHeaderText = value;
			if (this.TabButton != null)
			{
				this.TabButton.IsDirty = true;
			}
			this.IsDirty = true;
		}
	}

	// Token: 0x17000DC6 RID: 3526
	// (get) Token: 0x060074BD RID: 29885 RVA: 0x002C62BC File Offset: 0x002C44BC
	// (set) Token: 0x060074BE RID: 29886 RVA: 0x002C62C4 File Offset: 0x002C44C4
	[XuiXmlAttribute("tab_sprite", false)]
	public string TabHeaderSprite
	{
		get
		{
			return this.tabHeaderSprite;
		}
		set
		{
			if (this.tabHeaderSprite == value)
			{
				return;
			}
			this.tabHeaderSprite = value;
			if (this.TabButton != null)
			{
				this.TabButton.IsDirty = true;
			}
			this.IsDirty = true;
		}
	}

	// Token: 0x17000DC7 RID: 3527
	// (get) Token: 0x060074BF RID: 29887 RVA: 0x002C62F7 File Offset: 0x002C44F7
	// (set) Token: 0x060074C0 RID: 29888 RVA: 0x002C6300 File Offset: 0x002C4500
	[XuiXmlAttribute("tab_visible", false)]
	public bool TabVisible
	{
		get
		{
			return this.tabVisible;
		}
		set
		{
			if (value == this.tabVisible)
			{
				return;
			}
			this.tabVisible = value;
			XUiC_TabSelectorButton tabButton = this.TabButton;
			if (tabButton != null)
			{
				tabButton.UpdateVisibilityState();
			}
			XUiC_TabSelector xuiC_TabSelector = this.parentSelector;
			if (xuiC_TabSelector != null)
			{
				xuiC_TabSelector.TabVisibilityChanged(this, this.tabVisible);
			}
			this.IsDirty = true;
		}
	}

	// Token: 0x17000DC8 RID: 3528
	// (get) Token: 0x060074C1 RID: 29889 RVA: 0x002C634E File Offset: 0x002C454E
	// (set) Token: 0x060074C2 RID: 29890 RVA: 0x002C6358 File Offset: 0x002C4558
	[XuiXmlBinding("tab_selected")]
	public bool TabSelected
	{
		get
		{
			return this.tabSelected;
		}
		set
		{
			if (value == this.tabSelected)
			{
				return;
			}
			this.tabSelected = value;
			this.TabButton.UpdateSelectionState();
			base.ViewComponent.IsVisible = this.tabSelected;
			this.parentSelector.SelectedTab = this;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000DC9 RID: 3529
	// (get) Token: 0x060074C3 RID: 29891 RVA: 0x002C63A5 File Offset: 0x002C45A5
	// (set) Token: 0x060074C4 RID: 29892 RVA: 0x002C63AD File Offset: 0x002C45AD
	[XuiXmlBinding("tab_highlight")]
	public bool TabHighlight
	{
		get
		{
			return this.tabHighlight;
		}
		set
		{
			if (value == this.tabHighlight)
			{
				return;
			}
			this.tabHighlight = value;
			this.TabButton.IsDirty = true;
			this.IsDirty = true;
		}
	}

	// Token: 0x060074C5 RID: 29893 RVA: 0x002C63D3 File Offset: 0x002C45D3
	[XuiXmlAttribute("tab_caption_key", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeTabCaptionKey(string _value)
	{
		this.TabHeaderText = Localization.Get(_value, false, null);
	}

	// Token: 0x060074C6 RID: 29894 RVA: 0x002C63E3 File Offset: 0x002C45E3
	public override void Init()
	{
		base.Init();
		this.parentSelector = base.GetParentByType<XUiC_TabSelector>();
	}

	// Token: 0x060074C7 RID: 29895 RVA: 0x00293A3B File Offset: 0x00291C3B
	public override void Update(float _dt)
	{
		base.Update(_dt);
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x0400570A RID: 22282
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_TabSelector parentSelector;

	// Token: 0x0400570B RID: 22283
	public XUiC_TabSelectorButton TabButton;

	// Token: 0x0400570C RID: 22284
	[PublicizedFrom(EAccessModifier.Private)]
	public string tabKey;

	// Token: 0x0400570D RID: 22285
	[PublicizedFrom(EAccessModifier.Private)]
	public string tabHeaderText;

	// Token: 0x0400570E RID: 22286
	[PublicizedFrom(EAccessModifier.Private)]
	public string tabHeaderSprite;

	// Token: 0x0400570F RID: 22287
	[PublicizedFrom(EAccessModifier.Private)]
	public bool tabVisible = true;

	// Token: 0x04005710 RID: 22288
	[PublicizedFrom(EAccessModifier.Private)]
	public bool tabSelected;

	// Token: 0x04005711 RID: 22289
	[PublicizedFrom(EAccessModifier.Private)]
	public bool tabHighlight;
}
