using System;
using System.Collections.Generic;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000D65 RID: 3429
[Preserve]
public class XUiC_PopupMenu : XUiController
{
	// Token: 0x17000B19 RID: 2841
	// (get) Token: 0x060067D9 RID: 26585 RVA: 0x00294508 File Offset: 0x00292708
	// (set) Token: 0x060067DA RID: 26586 RVA: 0x00294510 File Offset: 0x00292710
	[XuiXmlAttribute("menu_min_width", false)]
	public int MenuMinWidth
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = 100;

	// Token: 0x17000B1A RID: 2842
	// (get) Token: 0x060067DB RID: 26587 RVA: 0x00294519 File Offset: 0x00292719
	// (set) Token: 0x060067DC RID: 26588 RVA: 0x00294521 File Offset: 0x00292721
	[XuiXmlAttribute("element_padding_over_label", false)]
	public int MaxWidthPadding
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	} = 60;

	// Token: 0x17000B1B RID: 2843
	// (get) Token: 0x060067DD RID: 26589 RVA: 0x0029452A File Offset: 0x0029272A
	// (set) Token: 0x060067DE RID: 26590 RVA: 0x00294532 File Offset: 0x00292732
	[XuiXmlAttribute("slider_min_width", false)]
	public int SliderMinWidth { get; set; } = 250;

	// Token: 0x17000B1C RID: 2844
	// (get) Token: 0x060067DF RID: 26591 RVA: 0x0029453B File Offset: 0x0029273B
	[XuiXmlBinding("grid_width")]
	public int GridSizeX
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.gridSize.x;
		}
	}

	// Token: 0x17000B1D RID: 2845
	// (get) Token: 0x060067E0 RID: 26592 RVA: 0x00294548 File Offset: 0x00292748
	[XuiXmlBinding("grid_height")]
	public int GridSizeY
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.gridSize.y;
		}
	}

	// Token: 0x17000B1E RID: 2846
	// (get) Token: 0x060067E1 RID: 26593 RVA: 0x00294555 File Offset: 0x00292755
	[XuiXmlBinding("title")]
	public string Title
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.title ?? "";
		}
	}

	// Token: 0x060067E2 RID: 26594 RVA: 0x00294566 File Offset: 0x00292766
	public override void Init()
	{
		base.Init();
		this.xui.PopupMenuWindow = this;
	}

	// Token: 0x060067E3 RID: 26595 RVA: 0x0029457A File Offset: 0x0029277A
	public override void Cleanup()
	{
		base.Cleanup();
		this.xui.PopupMenuWindow = null;
	}

	// Token: 0x060067E4 RID: 26596 RVA: 0x0029458E File Offset: 0x0029278E
	public XUiC_PopupMenu Setup(Vector2i _offsetPosition, string _title = "")
	{
		this.clearItems();
		this.IsOver = false;
		this.xuiPosition = this.xui.GetMouseXUiPosition();
		this.offset = _offsetPosition;
		this.title = _title;
		this.IsDirty = true;
		return this;
	}

	// Token: 0x060067E5 RID: 26597 RVA: 0x002945C4 File Offset: 0x002927C4
	public XUiC_PopupMenu AddItem(XUiC_PopupMenuItem.Entry _newMenuItems)
	{
		this.menuItems.Add(_newMenuItems);
		this.IsDirty = true;
		return this;
	}

	// Token: 0x060067E6 RID: 26598 RVA: 0x002945DC File Offset: 0x002927DC
	[PublicizedFrom(EAccessModifier.Private)]
	public void clearItems()
	{
		this.menuItems.Clear();
		XUiC_PopupMenuItem[] array = this.popupMenuItems;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetEntry(null);
		}
		this.IsDirty = true;
	}

	// Token: 0x060067E7 RID: 26599 RVA: 0x0029461A File Offset: 0x0029281A
	public XUiC_PopupMenu Show()
	{
		this.xui.playerUI.windowManager.Open(this.windowGroup, false);
		this.justOpened = true;
		return this;
	}

	// Token: 0x060067E8 RID: 26600 RVA: 0x00294640 File Offset: 0x00292840
	public void Close()
	{
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		this.clearItems();
	}

	// Token: 0x060067E9 RID: 26601 RVA: 0x00294664 File Offset: 0x00292864
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.menuItems.Count > 0 && !this.justOpened)
		{
			if (PlatformManager.NativePlatform.Input.CurrentInputStyle == PlayerInputManager.InputStyle.Keyboard)
			{
				if ((this.xui.playerUI.CursorController.GetMouseButtonUp(UICamera.MouseButton.LeftButton) | this.xui.playerUI.playerInput.GUIActions.RightStick.WasReleased) && !this.IsOver)
				{
					this.Close();
				}
			}
			else if (this.xui.playerUI.playerInput.GUIActions.Cancel.WasReleased)
			{
				this.Close();
			}
		}
		if (this.justOpened)
		{
			this.justOpened = false;
			if (this.menuItems.Count == 0)
			{
				this.Close();
				return;
			}
			int num = this.MenuMinWidth - this.MaxWidthPadding;
			int num2 = this.menuItems.Count - 1;
			for (int i = 0; i < this.popupMenuItems.Length; i++)
			{
				int num3 = this.popupMenuItems[i].SetEntry((i < this.menuItems.Count) ? this.menuItems[i] : null);
				if (num3 > num)
				{
					num = num3;
				}
				if (i < num2 && i < this.menuItems.Count && this.menuItems[i].IsEnabled)
				{
					num2 = i;
				}
			}
			num += this.MaxWidthPadding;
			this.gridSize = new Vector2i(num, this.menuItems.Count * this.gridView.CellHeight);
			this.limitPositionToScreenBounds();
			this.xui.playerUI.CursorController.SetNavigationTargetLater(this.popupMenuItems[num2].ViewComponent);
			this.IsDirty = true;
		}
		if (this.IsDirty)
		{
			this.IsDirty = false;
			base.RefreshBindings();
		}
	}

	// Token: 0x060067EA RID: 26602 RVA: 0x00294834 File Offset: 0x00292A34
	[PublicizedFrom(EAccessModifier.Private)]
	public void limitPositionToScreenBounds()
	{
		Vector2i vector2i = this.gridSize;
		vector2i.y = -vector2i.y;
		Vector2i vector2i2 = this.xui.GetXUiScreenSize() / 2;
		Vector2i vector2i3 = new Vector2i((int)((double)vector2i2.x * 0.97), (int)((double)vector2i2.y * 0.97));
		Vector2i vector2i4 = this.xuiPosition + this.offset;
		Vector2i vector2i5 = vector2i4;
		Vector2i vector2i6 = vector2i5 + vector2i;
		if (vector2i6.x >= vector2i3.x)
		{
			vector2i4.x = vector2i3.x - vector2i.x;
		}
		else if (vector2i5.x <= -vector2i3.x)
		{
			vector2i4.x = -vector2i3.x;
		}
		if (vector2i6.y <= -vector2i3.y)
		{
			vector2i4.y = -vector2i3.y - vector2i.y;
		}
		else if (vector2i5.y >= vector2i3.y)
		{
			vector2i4.y = vector2i3.y;
		}
		base.ViewComponent.Position = vector2i4;
		base.ViewComponent.TryUpdatePosition();
	}

	// Token: 0x0400502B RID: 20523
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<XUiC_PopupMenuItem.Entry> menuItems = new List<XUiC_PopupMenuItem.Entry>();

	// Token: 0x0400502C RID: 20524
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2i xuiPosition;

	// Token: 0x0400502D RID: 20525
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2i offset;

	// Token: 0x0400502E RID: 20526
	public bool IsOver;

	// Token: 0x0400502F RID: 20527
	[XuiBindComponent("list", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_Grid gridView;

	// Token: 0x04005030 RID: 20528
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_PopupMenuItem[] popupMenuItems;

	// Token: 0x04005034 RID: 20532
	[PublicizedFrom(EAccessModifier.Private)]
	public string title;

	// Token: 0x04005035 RID: 20533
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2i gridSize = Vector2i.one;

	// Token: 0x04005036 RID: 20534
	[PublicizedFrom(EAccessModifier.Private)]
	public bool justOpened;
}
