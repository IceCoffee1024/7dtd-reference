using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000EB8 RID: 3768
[Preserve]
public class XUiC_TabSelectorButton : XUiController
{
	// Token: 0x17000DBD RID: 3517
	// (get) Token: 0x060074A7 RID: 29863 RVA: 0x002C5FA2 File Offset: 0x002C41A2
	// (set) Token: 0x060074A8 RID: 29864 RVA: 0x002C5FAC File Offset: 0x002C41AC
	public XUiC_TabSelectorTab Tab
	{
		get
		{
			return this.tab;
		}
		set
		{
			if (this.tab == value)
			{
				return;
			}
			if (this.tab != null)
			{
				this.tab.CustomAttributes.EntryModified -= this.tabCustomAttributesListener;
			}
			this.tab = value;
			if (this.tab != null)
			{
				this.tab.CustomAttributes.EntryModified += this.tabCustomAttributesListener;
			}
			base.RefreshBindings();
		}
	}

	// Token: 0x17000DBE RID: 3518
	// (get) Token: 0x060074A9 RID: 29865 RVA: 0x002C6018 File Offset: 0x002C4218
	[XuiXmlBinding("tab_selected")]
	public bool TabSelected
	{
		get
		{
			XUiC_TabSelectorTab xuiC_TabSelectorTab = this.Tab;
			return xuiC_TabSelectorTab != null && xuiC_TabSelectorTab.TabSelected;
		}
	}

	// Token: 0x17000DBF RID: 3519
	// (get) Token: 0x060074AA RID: 29866 RVA: 0x002C602B File Offset: 0x002C422B
	[XuiXmlBinding("tab_name")]
	public string TabName
	{
		get
		{
			XUiC_TabSelectorTab xuiC_TabSelectorTab = this.Tab;
			return ((xuiC_TabSelectorTab != null) ? xuiC_TabSelectorTab.TabKey : null) ?? "";
		}
	}

	// Token: 0x17000DC0 RID: 3520
	// (get) Token: 0x060074AB RID: 29867 RVA: 0x002C6048 File Offset: 0x002C4248
	[XuiXmlBinding("tab_name_localized")]
	public string TabNameLocalized
	{
		get
		{
			XUiC_TabSelectorTab xuiC_TabSelectorTab = this.Tab;
			return ((xuiC_TabSelectorTab != null) ? xuiC_TabSelectorTab.TabHeaderText : null) ?? "";
		}
	}

	// Token: 0x17000DC1 RID: 3521
	// (get) Token: 0x060074AC RID: 29868 RVA: 0x002C6065 File Offset: 0x002C4265
	[XuiXmlBinding("tab_sprite")]
	public string TabSprite
	{
		get
		{
			XUiC_TabSelectorTab xuiC_TabSelectorTab = this.Tab;
			return ((xuiC_TabSelectorTab != null) ? xuiC_TabSelectorTab.TabHeaderSprite : null) ?? "";
		}
	}

	// Token: 0x17000DC2 RID: 3522
	// (get) Token: 0x060074AD RID: 29869 RVA: 0x002C6082 File Offset: 0x002C4282
	[XuiXmlBinding("tab_highlight")]
	public bool TabHighlight
	{
		get
		{
			XUiC_TabSelectorTab xuiC_TabSelectorTab = this.Tab;
			return xuiC_TabSelectorTab != null && xuiC_TabSelectorTab.TabHighlight;
		}
	}

	// Token: 0x17000DC3 RID: 3523
	// (get) Token: 0x060074AE RID: 29870 RVA: 0x002C6095 File Offset: 0x002C4295
	[XuiXmlBinding("tab_custom_attributes")]
	public ObservableDictionary<string, object> TabCustomAttributes
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_TabSelectorTab xuiC_TabSelectorTab = this.Tab;
			return ((xuiC_TabSelectorTab != null) ? xuiC_TabSelectorTab.CustomAttributes : null) ?? this.CustomAttributes;
		}
	}

	// Token: 0x060074AF RID: 29871 RVA: 0x002C60B4 File Offset: 0x002C42B4
	public override void Init()
	{
		base.Init();
		this.OuterDimensionsTransform = base.ViewComponent.UiTransform.FindRecursive("border");
		if (this.simpleButton != null)
		{
			this.simpleButton.OnPressed += delegate(XUiController _, int _)
			{
				this.parentSelector.TabButtonClicked(this);
			};
			return;
		}
		this.interactionView = this.findClickableChild(this);
		if (this.interactionView == null)
		{
			Log.Error("[XUi] TabSelectorButton without SimpleButton or other view with 'on_press=true' in windowGroup '" + this.windowGroup.Id + "'");
			return;
		}
		this.interactionView.Controller.OnPress += delegate(XUiController _, int _)
		{
			this.parentSelector.TabButtonClicked(this);
		};
	}

	// Token: 0x060074B0 RID: 29872 RVA: 0x002C6154 File Offset: 0x002C4354
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiView findClickableChild(XUiController _controller)
	{
		if (_controller.ViewComponent.EventOnPress)
		{
			return _controller.ViewComponent;
		}
		foreach (XUiController xuiController in _controller.Children)
		{
			XUiView xuiView = this.findClickableChild(xuiController);
			if (xuiView != null)
			{
				return xuiView;
			}
		}
		return null;
	}

	// Token: 0x060074B1 RID: 29873 RVA: 0x00293A3B File Offset: 0x00291C3B
	public override void Update(float _dt)
	{
		base.Update(_dt);
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x060074B2 RID: 29874 RVA: 0x0008B883 File Offset: 0x00089A83
	[PublicizedFrom(EAccessModifier.Private)]
	public void tabCustomAttributesListener(object _sender, DictionaryChangedEventArgs<string, object> _e)
	{
		base.RefreshBindings();
	}

	// Token: 0x060074B3 RID: 29875 RVA: 0x002C61C8 File Offset: 0x002C43C8
	public void UpdateSelectionState()
	{
		if (this.simpleButton != null)
		{
			this.simpleButton.Button.Selected = this.Tab.TabSelected;
		}
		base.RefreshBindings();
	}

	// Token: 0x060074B4 RID: 29876 RVA: 0x002C61F3 File Offset: 0x002C43F3
	public void UpdateVisibilityState()
	{
		base.ViewComponent.IsVisible = this.Tab.TabVisible;
	}

	// Token: 0x060074B5 RID: 29877 RVA: 0x002C620B File Offset: 0x002C440B
	public void PlayClickSound()
	{
		if (this.simpleButton != null)
		{
			this.simpleButton.Button.PlayClickSound();
			return;
		}
		if (this.interactionView != null)
		{
			this.interactionView.PlayClickSound();
		}
	}

	// Token: 0x04005705 RID: 22277
	[XuiBindParent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_TabSelector parentSelector;

	// Token: 0x04005706 RID: 22278
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_TabSelectorTab tab;

	// Token: 0x04005707 RID: 22279
	[XuiBindComponent(false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_SimpleButton simpleButton;

	// Token: 0x04005708 RID: 22280
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiView interactionView;

	// Token: 0x04005709 RID: 22281
	public Transform OuterDimensionsTransform;
}
