using System;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000EAD RID: 3757
[Preserve]
public class XUiC_Paging : XUiController
{
	// Token: 0x17000DA6 RID: 3494
	// (get) Token: 0x06007438 RID: 29752 RVA: 0x002C4B46 File Offset: 0x002C2D46
	// (set) Token: 0x06007439 RID: 29753 RVA: 0x002C4B4E File Offset: 0x002C2D4E
	public int CurrentPageNumber
	{
		get
		{
			return this.currentPageNumber;
		}
		set
		{
			value = Mathf.Clamp(value, 0, this.LastPageNumber);
			if (value == this.currentPageNumber)
			{
				return;
			}
			this.currentPageNumber = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000DA7 RID: 3495
	// (get) Token: 0x0600743A RID: 29754 RVA: 0x002C4B77 File Offset: 0x002C2D77
	[XuiXmlBinding("pagenumber")]
	public int CurrentPageNumberNatural
	{
		get
		{
			return this.CurrentPageNumber + 1;
		}
	}

	// Token: 0x17000DA8 RID: 3496
	// (get) Token: 0x0600743B RID: 29755 RVA: 0x002C4B81 File Offset: 0x002C2D81
	// (set) Token: 0x0600743C RID: 29756 RVA: 0x002C4B8C File Offset: 0x002C2D8C
	public int LastPageNumber
	{
		get
		{
			return this.lastPageNumber;
		}
		set
		{
			if (value == this.lastPageNumber)
			{
				return;
			}
			this.lastPageNumber = value;
			this.IsDirty = true;
			if (this.CurrentPageNumber > this.lastPageNumber)
			{
				this.CurrentPageNumber = this.lastPageNumber;
				XUiEvent_PageChangedEventHandler onPageChanged = this.OnPageChanged;
				if (onPageChanged == null)
				{
					return;
				}
				onPageChanged();
			}
		}
	}

	// Token: 0x17000DA9 RID: 3497
	// (get) Token: 0x0600743D RID: 29757 RVA: 0x002C4BDB File Offset: 0x002C2DDB
	[XuiXmlBinding("maxpagenumber")]
	public int LastPageNumberNatural
	{
		get
		{
			return this.LastPageNumber + 1;
		}
	}

	// Token: 0x17000DAA RID: 3498
	// (get) Token: 0x0600743E RID: 29758 RVA: 0x002C4BE5 File Offset: 0x002C2DE5
	// (set) Token: 0x0600743F RID: 29759 RVA: 0x002C4BED File Offset: 0x002C2DED
	[XuiXmlBinding("over_content_area")]
	public bool ControllerOverContentArea
	{
		get
		{
			return this.controllerOverContentArea;
		}
		set
		{
			if (this.controllerOverContentArea == value)
			{
				return;
			}
			this.controllerOverContentArea = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000DAB RID: 3499
	// (get) Token: 0x06007440 RID: 29760 RVA: 0x002C4C07 File Offset: 0x002C2E07
	// (set) Token: 0x06007441 RID: 29761 RVA: 0x002C4C0F File Offset: 0x002C2E0F
	[XuiXmlAttribute("show_max_page", false)]
	[XuiXmlBinding("showmaxpage")]
	public bool ShowMaxPage { get; set; }

	// Token: 0x17000DAC RID: 3500
	// (get) Token: 0x06007442 RID: 29762 RVA: 0x002C4C18 File Offset: 0x002C2E18
	// (set) Token: 0x06007443 RID: 29763 RVA: 0x002C4C20 File Offset: 0x002C2E20
	[XuiXmlAttribute("separator", false)]
	[XuiXmlBinding("separator")]
	public string Separator { get; set; } = "/";

	// Token: 0x17000DAD RID: 3501
	// (get) Token: 0x06007444 RID: 29764 RVA: 0x002C4C29 File Offset: 0x002C2E29
	// (set) Token: 0x06007445 RID: 29765 RVA: 0x002C4C31 File Offset: 0x002C2E31
	[XuiXmlAttribute("contents_parent", false)]
	public string ContentParentName { get; set; }

	// Token: 0x17000DAE RID: 3502
	// (get) Token: 0x06007446 RID: 29766 RVA: 0x002C4C3A File Offset: 0x002C2E3A
	// (set) Token: 0x06007447 RID: 29767 RVA: 0x002C4C42 File Offset: 0x002C2E42
	[XuiXmlAttribute("hotkeys_enabled", false)]
	public bool HotkeysEnabled { get; set; } = true;

	// Token: 0x140000B3 RID: 179
	// (add) Token: 0x06007448 RID: 29768 RVA: 0x002C4C4C File Offset: 0x002C2E4C
	// (remove) Token: 0x06007449 RID: 29769 RVA: 0x002C4C84 File Offset: 0x002C2E84
	public event XUiEvent_PageChangedEventHandler OnPageChanged;

	// Token: 0x0600744A RID: 29770 RVA: 0x002C4CBC File Offset: 0x002C2EBC
	public override void Init()
	{
		base.Init();
		if (this.btnPageDown != null)
		{
			this.btnPageDown.OnPress += delegate(XUiController _, int _)
			{
				this.PageDown();
			};
		}
		if (this.btnPageUp != null)
		{
			this.btnPageUp.OnPress += delegate(XUiController _, int _)
			{
				this.PageUp();
			};
		}
		if (!string.IsNullOrEmpty(this.ContentParentName))
		{
			XUiController xuiController = this;
			while (!xuiController.TryGetChildController<XUiController>(this.ContentParentName, out this.contentsParent))
			{
				xuiController = xuiController.Parent;
				if (xuiController == null)
				{
					break;
				}
			}
			if (this.contentsParent == null)
			{
				Log.Warning("[XUi] Could not find contents parent '" + this.ContentParentName + "' for pager. Hierarchy: " + base.GetXuiHierarchy());
			}
		}
		else
		{
			Log.Warning("[XUi] No contents parent set for pager. Hierarchy: " + base.GetXuiHierarchy());
		}
		this.handlePageDownAction = new Func<bool>(this.PageDown);
		this.handlePageUpAction = new Func<bool>(this.PageUp);
		this.CurrentPageNumber = 0;
	}

	// Token: 0x0600744B RID: 29771 RVA: 0x002C4DA4 File Offset: 0x002C2FA4
	public bool PageUp()
	{
		if (this.CurrentPageNumber >= this.LastPageNumber)
		{
			return false;
		}
		int num = this.CurrentPageNumber;
		this.CurrentPageNumber = num + 1;
		XUiEvent_PageChangedEventHandler onPageChanged = this.OnPageChanged;
		if (onPageChanged != null)
		{
			onPageChanged();
		}
		return true;
	}

	// Token: 0x0600744C RID: 29772 RVA: 0x002C4DE4 File Offset: 0x002C2FE4
	public bool PageDown()
	{
		if (this.CurrentPageNumber <= 0)
		{
			return false;
		}
		int num = this.CurrentPageNumber;
		this.CurrentPageNumber = num - 1;
		XUiEvent_PageChangedEventHandler onPageChanged = this.OnPageChanged;
		if (onPageChanged != null)
		{
			onPageChanged();
		}
		return true;
	}

	// Token: 0x0600744D RID: 29773 RVA: 0x002C4E1E File Offset: 0x002C301E
	public int GetPage()
	{
		return this.CurrentPageNumber;
	}

	// Token: 0x0600744E RID: 29774 RVA: 0x002C4E26 File Offset: 0x002C3026
	public void SetPage(int _page)
	{
		this.CurrentPageNumber = _page;
	}

	// Token: 0x0600744F RID: 29775 RVA: 0x002C4E2F File Offset: 0x002C302F
	public int GetLastPage()
	{
		return this.LastPageNumber;
	}

	// Token: 0x06007450 RID: 29776 RVA: 0x002C4E37 File Offset: 0x002C3037
	public void SetLastPageByElementsAndPageLength(int _elementCount, int _pageLength)
	{
		this.LastPageNumber = Math.Max(0, Mathf.CeilToInt((float)_elementCount / (float)_pageLength) - 1);
	}

	// Token: 0x06007451 RID: 29777 RVA: 0x002C4E51 File Offset: 0x002C3051
	public void Reset()
	{
		this.CurrentPageNumber = 0;
	}

	// Token: 0x06007452 RID: 29778 RVA: 0x002C4E5A File Offset: 0x002C305A
	public override void Update(float _dt)
	{
		base.Update(_dt);
		this.ControllerOverContentArea = this.updateControllerState();
		if (this.ControllerOverContentArea)
		{
			XUi.HandlePaging(this.xui, this.handlePageUpAction, this.handlePageDownAction, false);
		}
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x06007453 RID: 29779 RVA: 0x002C4E98 File Offset: 0x002C3098
	[PublicizedFrom(EAccessModifier.Private)]
	public bool updateControllerState()
	{
		IPlatform nativePlatform = PlatformManager.NativePlatform;
		bool flag;
		if (nativePlatform == null)
		{
			flag = false;
		}
		else
		{
			PlayerInputManager input = nativePlatform.Input;
			PlayerInputManager.InputStyle? inputStyle = ((input != null) ? new PlayerInputManager.InputStyle?(input.CurrentInputStyle) : null);
			PlayerInputManager.InputStyle inputStyle2 = PlayerInputManager.InputStyle.Keyboard;
			flag = (inputStyle.GetValueOrDefault() == inputStyle2) & (inputStyle != null);
		}
		return !flag && this.contentsParent != null && this.HotkeysEnabled && !XUiC_Paging.IsOverPagingOverrideElement && this.xui.playerUI.CursorController.CurrentTarget != null && this.xui.playerUI.CursorController.CurrentTarget.Controller.IsSelfOrChildOf(this.contentsParent);
	}

	// Token: 0x040056D6 RID: 22230
	public static bool IsOverPagingOverrideElement;

	// Token: 0x040056D7 RID: 22231
	[PublicizedFrom(EAccessModifier.Private)]
	public int currentPageNumber;

	// Token: 0x040056D8 RID: 22232
	[PublicizedFrom(EAccessModifier.Private)]
	public bool controllerOverContentArea;

	// Token: 0x040056DE RID: 22238
	[PublicizedFrom(EAccessModifier.Private)]
	public Func<bool> handlePageDownAction;

	// Token: 0x040056DF RID: 22239
	[PublicizedFrom(EAccessModifier.Private)]
	public Func<bool> handlePageUpAction;

	// Token: 0x040056E0 RID: 22240
	[PublicizedFrom(EAccessModifier.Private)]
	public int lastPageNumber;

	// Token: 0x040056E1 RID: 22241
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiController contentsParent;

	// Token: 0x040056E2 RID: 22242
	[XuiBindComponent("pageUp", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiController btnPageUp;

	// Token: 0x040056E3 RID: 22243
	[XuiBindComponent("pageDown", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiController btnPageDown;
}
