using System;
using System.Collections.Generic;
using Platform;

// Token: 0x020011B2 RID: 4530
public class XUiWindowGroup : GUIWindow
{
	// Token: 0x17001190 RID: 4496
	// (get) Token: 0x060090C5 RID: 37061 RVA: 0x003686BA File Offset: 0x003668BA
	// (set) Token: 0x060090C6 RID: 37062 RVA: 0x003686C2 File Offset: 0x003668C2
	public bool Initialized
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x060090C7 RID: 37063 RVA: 0x003686CC File Offset: 0x003668CC
	public XUiWindowGroup(XUi _xui, string _id, XUiWindowGroup.EHasActionSetFor _hasActionSetFor, string _defaultSelectedName, int _stackPanelYOffset, int _stackPanelPadding, bool _openBackpackOnOpen, bool _closeCompassOnOpen)
		: base(_id)
	{
		this.Windows = this.windows.AsReadOnly();
		this.xui = _xui;
		this.playerUI = this.xui.playerUI;
		this.windowManager = this.playerUI.windowManager;
		this.hasActionSetFor = _hasActionSetFor;
		this.defaultSelectedView = _defaultSelectedName;
		if (_stackPanelYOffset != -2147483648)
		{
			this.StackPanelYOffset = _stackPanelYOffset;
		}
		if (_stackPanelPadding != -2147483648)
		{
			this.StackPanelPadding = _stackPanelPadding;
		}
		this.openBackpackOnOpen = _openBackpackOnOpen;
		this.closeCompassOnOpen = _closeCompassOnOpen;
	}

	// Token: 0x060090C8 RID: 37064 RVA: 0x00368790 File Offset: 0x00366990
	public void Init()
	{
		if (this.Initialized)
		{
			return;
		}
		this.Controller.AutoBindComponents();
		this.Controller.Init();
		this.Controller.AutoBindEvents();
		foreach (XUiController xuiController in this.Controller.Children)
		{
			if (xuiController.ViewComponent != null)
			{
				this.windows.Add((XUiV_Window)xuiController.ViewComponent);
				xuiController.ViewComponent.IsVisible = false;
			}
		}
		this.windowManager.Add(this);
		this.Initialized = true;
	}

	// Token: 0x060090C9 RID: 37065 RVA: 0x00368848 File Offset: 0x00366A48
	public override void Cleanup()
	{
		if (this.cleanedUp)
		{
			return;
		}
		this.cleanedUp = true;
		CursorControllerAbs cursorController = this.xui.playerUI.CursorController;
		if (cursorController.navigationTarget != null && cursorController.navigationTarget.Controller.IsChildOf(this.Controller))
		{
			cursorController.SetNavigationTarget(null);
		}
		this.Controller.Cleanup();
	}

	// Token: 0x060090CA RID: 37066 RVA: 0x003688A8 File Offset: 0x00366AA8
	public override void OnOpen()
	{
		base.OnOpen();
		this.Controller.OnOpen();
		this.applyDefaultSelectedView();
		if (this.closeCompassOnOpen)
		{
			this.windowManager.Close("compass");
		}
		if (this.openBackpackOnOpen && GameManager.Instance != null)
		{
			this.windowManager.Open("backpack", false);
		}
		this.xui.RecenterWindowGroup(this, false);
		bool flag;
		switch (this.hasActionSetFor)
		{
		case XUiWindowGroup.EHasActionSetFor.Both:
			flag = true;
			break;
		case XUiWindowGroup.EHasActionSetFor.OnlyController:
			flag = PlatformManager.NativePlatform.Input.CurrentInputStyle != PlayerInputManager.InputStyle.Keyboard;
			break;
		case XUiWindowGroup.EHasActionSetFor.OnlyKeyboard:
			flag = PlatformManager.NativePlatform.Input.CurrentInputStyle == PlayerInputManager.InputStyle.Keyboard;
			break;
		case XUiWindowGroup.EHasActionSetFor.None:
			flag = false;
			break;
		default:
			flag = this.hasActionSetThisOpen;
			break;
		}
		this.hasActionSetThisOpen = flag;
	}

	// Token: 0x060090CB RID: 37067 RVA: 0x0036897C File Offset: 0x00366B7C
	[PublicizedFrom(EAccessModifier.Private)]
	public void applyDefaultSelectedView()
	{
		if (string.IsNullOrEmpty(this.defaultSelectedView))
		{
			return;
		}
		if (this.defaultSelectedView.StartsWith("bp."))
		{
			XUiC_BackpackWindow.defaultSelectedElement = this.defaultSelectedView.Remove(0, 3);
			return;
		}
		XUiController childById = this.Controller.GetChildById(this.defaultSelectedView);
		if (childById != null)
		{
			childById.SelectCursorElement(true, false);
			return;
		}
		Log.Warning("Could not find selectable element " + this.defaultSelectedView + " in WindowGroup " + this.Id);
	}

	// Token: 0x060090CC RID: 37068 RVA: 0x003689FC File Offset: 0x00366BFC
	public override void OnClose()
	{
		base.OnClose();
		XUiC_DragAndDropWindow dragAndDropWindow = this.xui.DragAndDropWindow;
		if (dragAndDropWindow != null)
		{
			dragAndDropWindow.PlaceItemBackInInventory();
		}
		this.Controller.OnClose();
		if (this.openBackpackOnOpen && GameManager.Instance != null)
		{
			this.windowManager.Close("backpack");
		}
		if (this.xui.ToolTipWindow != null)
		{
			this.xui.ToolTipWindow.ToolTip = "";
		}
		XUiC_PopupMenu popupMenuWindow = this.xui.PopupMenuWindow;
		if (popupMenuWindow == null)
		{
			return;
		}
		popupMenuWindow.Close();
	}

	// Token: 0x060090CD RID: 37069 RVA: 0x00368A8C File Offset: 0x00366C8C
	public override bool HasActionSet()
	{
		return this.hasActionSetThisOpen;
	}

	// Token: 0x060090CE RID: 37070 RVA: 0x00368A94 File Offset: 0x00366C94
	public bool HasStackPanelWindows()
	{
		if (this.Controller == null)
		{
			return false;
		}
		using (List<XUiV_Window>.Enumerator enumerator = this.windows.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsInStackPanel)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x040069F0 RID: 27120
	public readonly XUi xui;

	// Token: 0x040069F1 RID: 27121
	public XUiController Controller;

	// Token: 0x040069F3 RID: 27123
	public readonly bool LeftPanelVAlignTop = true;

	// Token: 0x040069F4 RID: 27124
	public readonly bool RightPanelVAlignTop = true;

	// Token: 0x040069F5 RID: 27125
	public readonly int StackPanelYOffset = 457;

	// Token: 0x040069F6 RID: 27126
	public readonly int StackPanelPadding = 9;

	// Token: 0x040069F7 RID: 27127
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly bool openBackpackOnOpen;

	// Token: 0x040069F8 RID: 27128
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly bool closeCompassOnOpen;

	// Token: 0x040069F9 RID: 27129
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly string defaultSelectedView;

	// Token: 0x040069FA RID: 27130
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiWindowGroup.EHasActionSetFor hasActionSetFor;

	// Token: 0x040069FB RID: 27131
	[PublicizedFrom(EAccessModifier.Private)]
	public bool hasActionSetThisOpen = true;

	// Token: 0x040069FC RID: 27132
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<XUiV_Window> windows = new List<XUiV_Window>();

	// Token: 0x040069FD RID: 27133
	public readonly IReadOnlyList<XUiV_Window> Windows;

	// Token: 0x040069FE RID: 27134
	[PublicizedFrom(EAccessModifier.Private)]
	public bool cleanedUp;

	// Token: 0x020011B3 RID: 4531
	public enum EHasActionSetFor
	{
		// Token: 0x04006A00 RID: 27136
		Both,
		// Token: 0x04006A01 RID: 27137
		OnlyController,
		// Token: 0x04006A02 RID: 27138
		OnlyKeyboard,
		// Token: 0x04006A03 RID: 27139
		None
	}
}
