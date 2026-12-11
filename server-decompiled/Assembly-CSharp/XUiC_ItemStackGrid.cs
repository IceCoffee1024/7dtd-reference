using System;
using InControl;
using UnityEngine.Scripting;

// Token: 0x02000F81 RID: 3969
[UnityEngine.Scripting.Preserve]
public class XUiC_ItemStackGrid : XUiController
{
	// Token: 0x17000EB6 RID: 3766
	// (get) Token: 0x06007C57 RID: 31831 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual XUiC_ItemStack.StackLocationTypes StackLocation
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return XUiC_ItemStack.StackLocationTypes.Backpack;
		}
	}

	// Token: 0x17000EB7 RID: 3767
	// (get) Token: 0x06007C58 RID: 31832 RVA: 0x002F39A0 File Offset: 0x002F1BA0
	// (set) Token: 0x06007C59 RID: 31833 RVA: 0x002F39A8 File Offset: 0x002F1BA8
	public XUiC_ContainerStandardControls.MatchesFiltersDelegate MatchesFiltersFunc
	{
		get
		{
			return this.matchesFiltersFunc;
		}
		set
		{
			if (this.matchesFiltersFunc == value)
			{
				return;
			}
			this.matchesFiltersFunc = value;
			this.updateSearch();
		}
	}

	// Token: 0x06007C5A RID: 31834 RVA: 0x002F39C8 File Offset: 0x002F1BC8
	public override void Init()
	{
		base.Init();
		if (!base.TryGetParentView<XUiV_ScrollView>(out this.scrollView))
		{
			base.TryGetChildView<XUiV_ScrollView>("", out this.scrollView);
		}
		this.itemControllers = base.GetChildrenByType<XUiC_ItemStack>(null);
		this.bAwakeCalled = true;
		this.IsDirty = false;
		this.handleSlotChangedDelegate = new XUiEvent_SlotChangedEventHandler(this.HandleSlotChangedEvent);
	}

	// Token: 0x06007C5B RID: 31835 RVA: 0x002F3A29 File Offset: 0x002F1C29
	public virtual XUiC_ItemStack[] GetItemStackControllers()
	{
		return this.itemControllers;
	}

	// Token: 0x06007C5C RID: 31836 RVA: 0x002F3A31 File Offset: 0x002F1C31
	public virtual ItemStack[] GetSlots()
	{
		return this.getUISlots();
	}

	// Token: 0x06007C5D RID: 31837 RVA: 0x002F3A3C File Offset: 0x002F1C3C
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual ItemStack[] getUISlots()
	{
		ItemStack[] array = new ItemStack[this.itemControllers.Length];
		for (int i = 0; i < this.itemControllers.Length; i++)
		{
			array[i] = this.itemControllers[i].ItemStack.Clone();
		}
		return array;
	}

	// Token: 0x06007C5E RID: 31838 RVA: 0x002F3A80 File Offset: 0x002F1C80
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void SetStacks(ItemStack[] stackList)
	{
		if (stackList == null)
		{
			return;
		}
		XUiC_ItemInfoWindow childByType = this.xui.GetChildByType<XUiC_ItemInfoWindow>();
		int num = 0;
		while (num < stackList.Length && this.itemControllers.Length > num && stackList.Length > num)
		{
			XUiC_ItemStack xuiC_ItemStack = this.itemControllers[num];
			xuiC_ItemStack.SlotChangedEvent -= this.handleSlotChangedDelegate;
			xuiC_ItemStack.ItemStack = stackList[num].Clone();
			xuiC_ItemStack.SlotChangedEvent += this.handleSlotChangedDelegate;
			xuiC_ItemStack.SlotNumber = num;
			xuiC_ItemStack.InfoWindow = childByType;
			xuiC_ItemStack.StackLocation = this.StackLocation;
			num++;
		}
	}

	// Token: 0x06007C5F RID: 31839 RVA: 0x002F3B04 File Offset: 0x002F1D04
	public void AssembleLockSingleStack(ItemStack stack)
	{
		for (int i = 0; i < this.itemControllers.Length; i++)
		{
			XUiC_ItemStack xuiC_ItemStack = this.itemControllers[i];
			if (xuiC_ItemStack.ItemStack.itemValue.Equals(stack.itemValue))
			{
				this.xui.AssembleItem.CurrentItemStackController = xuiC_ItemStack;
				return;
			}
		}
	}

	// Token: 0x06007C60 RID: 31840 RVA: 0x002F3B57 File Offset: 0x002F1D57
	public virtual void HandleSlotChangedEvent(int slotNumber, ItemStack stack)
	{
		if (this.items != null)
		{
			this.items[slotNumber] = stack.Clone();
		}
		this.UpdateBackend(this.getUISlots());
	}

	// Token: 0x06007C61 RID: 31841 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void UpdateBackend(ItemStack[] stackList)
	{
	}

	// Token: 0x06007C62 RID: 31842 RVA: 0x002F3B7C File Offset: 0x002F1D7C
	public virtual void ClearHoveredItems()
	{
		for (int i = 0; i < this.itemControllers.Length; i++)
		{
			this.itemControllers[i].Hovered(false);
		}
	}

	// Token: 0x06007C63 RID: 31843 RVA: 0x002F3BAC File Offset: 0x002F1DAC
	public int FindFirstEmptySlot()
	{
		int num = -1;
		for (int i = 0; i < this.itemControllers.Length; i++)
		{
			if (this.itemControllers[i].ViewComponent.IsActiveInHierarchy && this.itemControllers[i].ItemStack.IsEmpty())
			{
				num = i;
				break;
			}
		}
		return num;
	}

	// Token: 0x06007C64 RID: 31844 RVA: 0x002F3BFB File Offset: 0x002F1DFB
	public override void OnOpen()
	{
		base.OnOpen();
		ThreadManager.RunTaskAfterFrames(new Action(this.updateSearch), 1);
		this.IsDirty = true;
		this.xui.playerUI.RegisterItemStackGrid(this);
	}

	// Token: 0x06007C65 RID: 31845 RVA: 0x002F3C2D File Offset: 0x002F1E2D
	public override void OnClose()
	{
		base.OnClose();
		this.ClearHoveredItems();
		this.xui.playerUI.UnregisterItemStackGrid(this);
	}

	// Token: 0x06007C66 RID: 31846 RVA: 0x002F3C4C File Offset: 0x002F1E4C
	public override void Update(float _dt)
	{
		base.Update(_dt);
		this.handleItemDrop();
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x06007C67 RID: 31847 RVA: 0x002F3C62 File Offset: 0x002F1E62
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnHovered(bool _isOver)
	{
		base.OnHovered(_isOver);
		this.isOver = _isOver;
		this.xui.CalloutWindow.UpdateCalloutsForItemStack(base.ViewComponent.UiTransform.gameObject, null, this.isOver, true, true, true);
	}

	// Token: 0x06007C68 RID: 31848 RVA: 0x002F3C9C File Offset: 0x002F1E9C
	[PublicizedFrom(EAccessModifier.Private)]
	public void handleItemDrop()
	{
		PlayerActionsGUI guiactions = this.xui.playerUI.playerInput.GUIActions;
		CursorControllerAbs cursorController = this.xui.playerUI.CursorController;
		bool mouseButtonUp = cursorController.GetMouseButtonUp(UICamera.MouseButton.LeftButton);
		bool mouseButtonDown = cursorController.GetMouseButtonDown(UICamera.MouseButton.LeftButton);
		bool mouseButtonUp2 = cursorController.GetMouseButtonUp(UICamera.MouseButton.RightButton);
		bool mouseButtonDown2 = cursorController.GetMouseButtonDown(UICamera.MouseButton.RightButton);
		if (!this.isOver || !base.ViewComponent.UiTransformIsHovered || !base.ViewComponent.EventOnPress)
		{
			this.lastClicked = false;
			return;
		}
		if (this.xui.DragAndDropWindow.CurrentStack.IsEmpty())
		{
			return;
		}
		if (guiactions.LastInputType == BindingSourceType.DeviceBindingSource)
		{
			bool wasReleased = guiactions.Submit.WasReleased;
			bool wasReleased2 = guiactions.HalfStack.WasReleased;
			if (wasReleased)
			{
				this.dropDragAndDropItem(-1);
				return;
			}
			if (wasReleased2)
			{
				this.dropDragAndDropItem(1);
				return;
			}
		}
		else
		{
			if (mouseButtonDown || mouseButtonDown2)
			{
				this.lastClicked = true;
			}
			if (this.lastClicked)
			{
				if (mouseButtonUp)
				{
					this.dropDragAndDropItem(-1);
					this.lastClicked = false;
					return;
				}
				if (mouseButtonUp2)
				{
					this.dropDragAndDropItem(1);
					this.lastClicked = false;
				}
			}
		}
	}

	// Token: 0x06007C69 RID: 31849 RVA: 0x002F3DA4 File Offset: 0x002F1FA4
	[PublicizedFrom(EAccessModifier.Private)]
	public void dropDragAndDropItem(int _dropCount = -1)
	{
		ItemStack itemStack = this.xui.DragAndDropWindow.CurrentStack;
		int count = itemStack.count;
		if (_dropCount <= 0 || _dropCount > count)
		{
			_dropCount = count;
		}
		ItemStack itemStack2 = itemStack.Clone();
		itemStack2.count = _dropCount;
		this.dropItemToGrid(itemStack2);
		if (_dropCount != itemStack2.count)
		{
			this.itemControllers[0].PlayPlaceSound(itemStack);
			itemStack.count -= _dropCount - itemStack2.count;
			if (itemStack.count == 0)
			{
				itemStack = ItemStack.Empty;
			}
			this.xui.DragAndDropWindow.SetCurrentStack(itemStack, false);
		}
		this.xui.CalloutWindow.UpdateCalloutsForItemStack(base.ViewComponent.UiTransform.gameObject, null, this.isOver, true, true, true);
	}

	// Token: 0x06007C6A RID: 31850 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void dropItemToGrid(ItemStack _dropStack)
	{
	}

	// Token: 0x06007C6B RID: 31851 RVA: 0x002F3E60 File Offset: 0x002F2060
	[PublicizedFrom(EAccessModifier.Protected)]
	public void updateSearch()
	{
		XUiC_ItemStack[] array = this.itemControllers;
		for (int i = 0; i < array.Length; i++)
		{
			XUiC_ItemStack uiItemStack = array[i];
			if (uiItemStack != null)
			{
				bool flag = true;
				if (this.MatchesFiltersFunc != null)
				{
					ItemStack itemStack = uiItemStack.ItemStack;
					flag = this.MatchesFiltersFunc(itemStack);
				}
				uiItemStack.MatchesSearch = flag;
				if (flag && uiItemStack.IsSelected && this.scrollView != null)
				{
					ThreadManager.RunTaskAfterFrames(delegate
					{
						this.scrollView.MakeVisible(uiItemStack.ViewComponent);
					}, 1);
				}
			}
		}
	}

	// Token: 0x04005C38 RID: 23608
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_ItemStack[] itemControllers;

	// Token: 0x04005C39 RID: 23609
	[PublicizedFrom(EAccessModifier.Protected)]
	public ItemStack[] items;

	// Token: 0x04005C3A RID: 23610
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiV_ScrollView scrollView;

	// Token: 0x04005C3B RID: 23611
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiEvent_SlotChangedEventHandler handleSlotChangedDelegate;

	// Token: 0x04005C3C RID: 23612
	[PublicizedFrom(EAccessModifier.Private)]
	public bool bAwakeCalled;

	// Token: 0x04005C3D RID: 23613
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ContainerStandardControls.MatchesFiltersDelegate matchesFiltersFunc;

	// Token: 0x04005C3E RID: 23614
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isOver;

	// Token: 0x04005C3F RID: 23615
	[PublicizedFrom(EAccessModifier.Private)]
	public bool lastClicked;
}
