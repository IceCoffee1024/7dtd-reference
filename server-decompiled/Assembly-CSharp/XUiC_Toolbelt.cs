using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020010AA RID: 4266
[Preserve]
public class XUiC_Toolbelt : XUiC_ItemStackGrid
{
	// Token: 0x17000FEC RID: 4076
	// (get) Token: 0x0600872F RID: 34607 RVA: 0x0033ABEA File Offset: 0x00338DEA
	// (set) Token: 0x06008730 RID: 34608 RVA: 0x0033ABF2 File Offset: 0x00338DF2
	public int CurrentPage
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000FED RID: 4077
	// (get) Token: 0x06008731 RID: 34609 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override XUiC_ItemStack.StackLocationTypes StackLocation
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return XUiC_ItemStack.StackLocationTypes.ToolBelt;
		}
	}

	// Token: 0x06008732 RID: 34610 RVA: 0x0033ABFC File Offset: 0x00338DFC
	public override void Init()
	{
		base.Init();
		XUiC_Toolbelt.ID = base.WindowGroup.Id;
		XUiController childById = base.GetChildById("btnToolbeltPrev");
		if (childById != null)
		{
			childById.OnPress += this.BtnToolbeltPrev_OnPress;
		}
		XUiController childById2 = base.GetChildById("btnToolbeltNext");
		if (childById2 != null)
		{
			childById2.OnPress += this.BtnToolbeltNext_OnPress;
		}
	}

	// Token: 0x06008733 RID: 34611 RVA: 0x0033AC64 File Offset: 0x00338E64
	public override ItemStack[] GetSlots()
	{
		ItemStack[] toolbeltItemStacks = this.xui.PlayerInventory.GetToolbeltItemStacks();
		XUiC_ItemStack[] itemControllers = this.itemControllers;
		int num = ((itemControllers != null) ? itemControllers.Length : toolbeltItemStacks.Length);
		int num2 = this.CurrentPage * num;
		ItemStack[] array = new ItemStack[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = ((num2 + i < toolbeltItemStacks.Length) ? toolbeltItemStacks[num2 + i] : ItemStack.Empty.Clone());
		}
		return array;
	}

	// Token: 0x06008734 RID: 34612 RVA: 0x0033ACD4 File Offset: 0x00338ED4
	public override void Update(float _dt)
	{
		if (!XUi.IsGameRunning())
		{
			return;
		}
		Inventory toolbelt = this.xui.PlayerInventory.Toolbelt;
		if (this.currentHoldingIndex != toolbelt.GetFocusedItemIdx() && this.itemControllers.Length != 0)
		{
			int num;
			if (this.TryAbsoluteToView(this.currentHoldingIndex, out num))
			{
				this.itemControllers[num].IsHolding = false;
			}
			this.currentHoldingIndex = toolbelt.GetFocusedItemIdx();
			this.GoToPage(this.currentHoldingIndex / this.itemControllers.Length, false);
			int num2;
			if (this.TryAbsoluteToView(this.currentHoldingIndex, out num2))
			{
				this.itemControllers[num2].IsHolding = true;
			}
		}
		if (Time.time > this.updateTime)
		{
			this.updateTime = Time.time + 0.5f;
			bool flag = toolbelt.IsHoldingItemActionRunning();
			if (this.lastActionRunning != flag)
			{
				this.currentHoldingIndex = toolbelt.holdingItemIdx;
				int holdingItemDataSlotNoBarehandFallback = toolbelt.holdingItemDataSlotNoBarehandFallback;
				if (holdingItemDataSlotNoBarehandFallback >= 0)
				{
					int num4;
					if (flag)
					{
						this.lastActionSlot = holdingItemDataSlotNoBarehandFallback;
						int num3;
						if (this.TryAbsoluteToView(holdingItemDataSlotNoBarehandFallback, out num3))
						{
							this.itemControllers[num3].HiddenLock = true;
						}
					}
					else if (this.TryAbsoluteToView(this.lastActionSlot, out num4))
					{
						this.itemControllers[num4].HiddenLock = false;
					}
				}
				this.lastActionRunning = flag;
			}
			if (!GameManager.Instance.bCursorVisible)
			{
				this.ClearHoveredItems();
			}
		}
		this.UpdateQuickSwap();
		if (this.IsDirty)
		{
			base.RefreshBindings();
			this.IsDirty = false;
		}
		base.Update(_dt);
	}

	// Token: 0x06008735 RID: 34613 RVA: 0x0033AE3C File Offset: 0x0033903C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateBackend(ItemStack[] stackList)
	{
		ItemStack[] toolbeltItemStacks = this.xui.PlayerInventory.GetToolbeltItemStacks();
		int num = this.CurrentPage * stackList.Length;
		int num2 = 0;
		while (num2 < stackList.Length && num + num2 < toolbeltItemStacks.Length)
		{
			toolbeltItemStacks[num + num2] = stackList[num2];
			num2++;
		}
		this.xui.PlayerInventory.SetToolbeltItemStacks(toolbeltItemStacks);
	}

	// Token: 0x06008736 RID: 34614 RVA: 0x0033AE94 File Offset: 0x00339094
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SetStacks(ItemStack[] stackList)
	{
		base.SetStacks(stackList);
		if (this.itemControllers == null)
		{
			return;
		}
		int num = this.CurrentPage * this.itemControllers.Length;
		for (int i = 0; i < this.itemControllers.Length; i++)
		{
			this.itemControllers[i].SlotNumber = num + i;
		}
	}

	// Token: 0x06008737 RID: 34615 RVA: 0x0033AEE4 File Offset: 0x003390E4
	public bool AddItemToCurrentPage(ItemStack itemStack)
	{
		XUiC_ItemStack[] itemControllers = this.itemControllers;
		int num = ((itemControllers != null) ? itemControllers.Length : 0);
		int num2;
		return num > 0 && this.xui.PlayerInventory.Toolbelt.AddItem(itemStack, this.CurrentPage * num, num, out num2);
	}

	// Token: 0x06008738 RID: 34616 RVA: 0x0033AF28 File Offset: 0x00339128
	[PublicizedFrom(EAccessModifier.Private)]
	public bool TryAbsoluteToView(int absIdx, out int viewIdx)
	{
		if (this.itemControllers == null || this.itemControllers.Length == 0)
		{
			viewIdx = -1;
			return false;
		}
		int num = this.CurrentPage * this.itemControllers.Length;
		viewIdx = absIdx - num;
		return viewIdx >= 0 && viewIdx < this.itemControllers.Length;
	}

	// Token: 0x06008739 RID: 34617 RVA: 0x0033AF74 File Offset: 0x00339174
	[PublicizedFrom(EAccessModifier.Private)]
	public bool TryViewToAbsolute(int viewIdx, int page, out int absIdx)
	{
		if (this.itemControllers == null || viewIdx < 0 || viewIdx >= this.itemControllers.Length)
		{
			absIdx = -1;
			return false;
		}
		int num = page * this.itemControllers.Length;
		absIdx = viewIdx + num;
		return absIdx >= 0;
	}

	// Token: 0x0600873A RID: 34618 RVA: 0x0033AFB8 File Offset: 0x003391B8
	[PublicizedFrom(EAccessModifier.Private)]
	public void UpdateQuickSwap()
	{
		int quickSwapSlot = this.xui.PlayerInventory.QuickSwapSlot;
		int num = this.CurrentPage * this.itemControllers.Length;
		for (int i = 0; i < this.itemControllers.Length; i++)
		{
			this.itemControllers[i].isQuickSwap = num + i == quickSwapSlot;
		}
	}

	// Token: 0x0600873B RID: 34619 RVA: 0x0033B00C File Offset: 0x0033920C
	public void GoToPage(int newPage, bool persistFocus = false)
	{
		if (newPage == this.CurrentPage || newPage < 0 || newPage >= ToolbeltConfig.CurrentConfig.PageCount)
		{
			return;
		}
		int num;
		if (this.TryAbsoluteToView(this.currentHoldingIndex, out num))
		{
			this.itemControllers[num].IsHolding = false;
		}
		int num2;
		if (persistFocus && this.TryViewToAbsolute(num, newPage, out num2))
		{
			this.currentHoldingIndex = num2;
			this.xui.PlayerInventory.Toolbelt.SetFocusedItemIdx(this.currentHoldingIndex);
			this.xui.PlayerInventory.Toolbelt.SetHoldingItemIdx(this.currentHoldingIndex);
		}
		this.CurrentPage = newPage;
		this.PlayerInventory_OnToolbeltItemsChanged();
		this.IsDirty = true;
		int num3;
		if (this.TryAbsoluteToView(this.currentHoldingIndex, out num3))
		{
			this.itemControllers[num3].IsHolding = true;
		}
	}

	// Token: 0x0600873C RID: 34620 RVA: 0x0033B0D1 File Offset: 0x003392D1
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnToolbeltPrev_OnPress(XUiController _sender, int _mouseButton)
	{
		this.PrevPage();
	}

	// Token: 0x0600873D RID: 34621 RVA: 0x0033B0D9 File Offset: 0x003392D9
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnToolbeltNext_OnPress(XUiController _sender, int _mouseButton)
	{
		this.NextPage();
	}

	// Token: 0x0600873E RID: 34622 RVA: 0x0033B0E4 File Offset: 0x003392E4
	public void PrevPage()
	{
		if (ToolbeltConfig.CurrentConfig.PageCount <= 0)
		{
			return;
		}
		int num = (this.CurrentPage - 1 + ToolbeltConfig.CurrentConfig.PageCount) % ToolbeltConfig.CurrentConfig.PageCount;
		this.GoToPage(num, true);
	}

	// Token: 0x0600873F RID: 34623 RVA: 0x0033B128 File Offset: 0x00339328
	public void NextPage()
	{
		if (ToolbeltConfig.CurrentConfig.PageCount <= 0)
		{
			return;
		}
		int num = (this.CurrentPage + 1) % ToolbeltConfig.CurrentConfig.PageCount;
		this.GoToPage(num, true);
	}

	// Token: 0x06008740 RID: 34624 RVA: 0x0033B160 File Offset: 0x00339360
	public override void OnOpen()
	{
		base.OnOpen();
		this.xui.PlayerInventory.OnToolbeltItemsChanged += this.PlayerInventory_OnToolbeltItemsChanged;
		this.PlayerInventory_OnToolbeltItemsChanged();
		this.currentHoldingIndex = this.xui.PlayerInventory.Toolbelt.holdingItemIdx;
		int num;
		if (this.TryAbsoluteToView(this.currentHoldingIndex, out num))
		{
			this.itemControllers[num].IsHolding = true;
		}
		this.xui.playerUI.windowManager.Open(this.xui.DragAndDropWindow.WindowGroup, false);
	}

	// Token: 0x06008741 RID: 34625 RVA: 0x002CB152 File Offset: 0x002C9352
	[PublicizedFrom(EAccessModifier.Private)]
	public void PlayerInventory_OnToolbeltItemsChanged()
	{
		this.SetStacks(this.GetSlots());
		this.IsDirty = true;
	}

	// Token: 0x06008742 RID: 34626 RVA: 0x0033B1F4 File Offset: 0x003393F4
	public override void OnClose()
	{
		base.OnClose();
		this.xui.PlayerInventory.OnToolbeltItemsChanged -= this.PlayerInventory_OnToolbeltItemsChanged;
		GUIWindowManager windowManager = this.xui.playerUI.windowManager;
		XUiC_DragAndDropWindow dragAndDropWindow = this.xui.DragAndDropWindow;
		windowManager.Close((dragAndDropWindow != null) ? dragAndDropWindow.WindowGroup : null, false);
		int num;
		if (this.TryAbsoluteToView(this.currentHoldingIndex, out num))
		{
			this.itemControllers[num].IsHolding = false;
		}
	}

	// Token: 0x06008743 RID: 34627 RVA: 0x0033B270 File Offset: 0x00339470
	public int ResolveShortcutSlot(int key, bool shiftPressed)
	{
		if (key < 0)
		{
			return key;
		}
		int num = key;
		if (shiftPressed && ToolbeltConfig.CurrentConfig.BarsPerPage > 1)
		{
			num += ToolbeltConfig.CurrentConfig.SlotsPerBar;
		}
		return num + this.CurrentPage * ToolbeltConfig.CurrentConfig.BarsPerPage * ToolbeltConfig.CurrentConfig.SlotsPerBar;
	}

	// Token: 0x06008744 RID: 34628 RVA: 0x0033B2C4 File Offset: 0x003394C4
	public int WrapFocusWithinPage(int currentFocus, int direction)
	{
		XUiC_ItemStack[] itemControllers = this.itemControllers;
		int num = ((itemControllers != null) ? itemControllers.Length : 0);
		if (num <= 0)
		{
			return currentFocus;
		}
		int num2 = this.CurrentPage * num;
		int num3 = num2 + num;
		int num4 = currentFocus + direction;
		if (num4 < num2)
		{
			num4 = num3 - 1;
		}
		else if (num4 >= num3)
		{
			num4 = num2;
		}
		return num4;
	}

	// Token: 0x06008745 RID: 34629 RVA: 0x0033B30C File Offset: 0x0033950C
	[PublicizedFrom(EAccessModifier.Internal)]
	public bool TryGetSlotControl(int slotIdx, out XUiC_ItemStack itemStack)
	{
		int num;
		if (this.TryAbsoluteToView(slotIdx, out num))
		{
			itemStack = this.itemControllers[num];
			return true;
		}
		itemStack = null;
		return false;
	}

	// Token: 0x06008746 RID: 34630 RVA: 0x0033B334 File Offset: 0x00339534
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		if (_bindingName == "beltslots")
		{
			_value = ToolbeltConfig.CurrentConfig.SlotsPerBar.ToString();
			return true;
		}
		if (_bindingName == "beltCount")
		{
			_value = ToolbeltConfig.CurrentConfig.BarsPerPage.ToString();
			return true;
		}
		if (_bindingName == "toolbeltpage")
		{
			_value = (this.CurrentPage + 1).ToString() + "/" + ToolbeltConfig.CurrentConfig.PageCount.ToString();
			return true;
		}
		if (!(_bindingName == "showpager"))
		{
			return base.GetBindingValueInternal(ref _value, _bindingName);
		}
		_value = (ToolbeltConfig.CurrentConfig.PageCount > 1).ToString();
		return true;
	}

	// Token: 0x04006477 RID: 25719
	public static string ID = "";

	// Token: 0x04006478 RID: 25720
	[PublicizedFrom(EAccessModifier.Private)]
	public int currentHoldingIndex;

	// Token: 0x04006479 RID: 25721
	[PublicizedFrom(EAccessModifier.Private)]
	public int lastActionSlot;

	// Token: 0x0400647A RID: 25722
	[PublicizedFrom(EAccessModifier.Private)]
	public bool lastActionRunning;

	// Token: 0x0400647B RID: 25723
	[PublicizedFrom(EAccessModifier.Protected)]
	public float updateTime;
}
