using System;
using System.Collections;
using System.Globalization;
using Audio;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000EE2 RID: 3810
[Preserve]
public class XUiC_BagContainer : XUiC_ItemStackGrid
{
	// Token: 0x17000E0D RID: 3597
	// (get) Token: 0x0600767C RID: 30332 RVA: 0x002CBABE File Offset: 0x002C9CBE
	// (set) Token: 0x0600767D RID: 30333 RVA: 0x002CBAC6 File Offset: 0x002C9CC6
	public Bag Bag
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000E0E RID: 3598
	// (get) Token: 0x0600767E RID: 30334 RVA: 0x002CBACF File Offset: 0x002C9CCF
	[XuiXmlBinding("gridDimensions")]
	public Vector2i GridDimensions
	{
		get
		{
			if (this.grid == null)
			{
				return Vector2i.one;
			}
			return new Vector2i(this.grid.Columns, this.grid.Rows);
		}
	}

	// Token: 0x17000E0F RID: 3599
	// (get) Token: 0x0600767F RID: 30335 RVA: 0x002CBAFA File Offset: 0x002C9CFA
	// (set) Token: 0x06007680 RID: 30336 RVA: 0x002CBB02 File Offset: 0x002C9D02
	public Vector2i GridCellSize
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000E10 RID: 3600
	// (get) Token: 0x06007681 RID: 30337 RVA: 0x00081DC8 File Offset: 0x0007FFC8
	public override XUiC_ItemStack.StackLocationTypes StackLocation
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return XUiC_ItemStack.StackLocationTypes.Vehicle;
		}
	}

	// Token: 0x06007682 RID: 30338 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateBackend(ItemStack[] _stackList)
	{
	}

	// Token: 0x06007683 RID: 30339 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SetStacks(ItemStack[] _stackList)
	{
	}

	// Token: 0x06007684 RID: 30340 RVA: 0x002CBB0C File Offset: 0x002C9D0C
	public override void Init()
	{
		base.Init();
		this.window = (XUiV_Window)this.viewComponent;
		this.grid = (XUiV_Grid)base.GetChildById("queue").ViewComponent;
		this.GridCellSize = new Vector2i(this.grid.CellWidth, this.grid.CellHeight);
		this.grid.OnSizeChanged += delegate(Vector2Int _, Vector2 _)
		{
			base.RefreshBindings();
		};
		this.standardControls = base.GetChildByType<XUiC_ContainerStandardControls>();
		if (this.standardControls != null)
		{
			this.standardControls.GetLockedSlotsFromStorage = () => this.Bag.LockedSlots;
			this.standardControls.SetLockedSlotsToStorage = delegate(PackedBoolArray _slots)
			{
				Bag bag = this.Bag;
				if (((bag != null) ? bag.LockedSlots : null) != null)
				{
					this.Bag.LockedSlots.CopyFrom(_slots);
					Action action = this.onBagModified;
					if (action == null)
					{
						return;
					}
					action();
				}
			};
			this.standardControls.ApplyLockedSlotStates = new Action<PackedBoolArray>(this.ApplyLockedSlotStates);
			this.standardControls.UpdateLockedSlotStates = new Action<XUiC_ContainerStandardControls>(this.UpdateLockedSlots);
			this.standardControls.LockModeToggled = delegate(bool _)
			{
				this.IsDirty = true;
			};
			this.standardControls.SearchFiltersChanged = delegate(XUiC_ContainerStandardControls.MatchesFiltersDelegate filter)
			{
				base.MatchesFiltersFunc = filter;
			};
			this.standardControls.SortPressed = new Action<PackedBoolArray>(this.btnSort_OnPress);
			this.standardControls.MoveAllowed = delegate(out XUiController _parentWindow, out XUiC_ItemStackGrid _grid, out IInventory _inventory)
			{
				_parentWindow = this;
				_grid = this;
				_inventory = this.xui.PlayerInventory;
				return true;
			};
			this.standardControls.MoveAllDone = delegate(bool _allMoved, bool _anyMoved)
			{
				if (_anyMoved)
				{
					Manager.BroadcastPlayByLocalPlayer(XUiM_Player.GetPlayer().position, "UseActions/takeall1");
				}
				if (_allMoved)
				{
					ThreadManager.StartCoroutine(this.closeInventoryLater());
				}
			};
		}
	}

	// Token: 0x06007685 RID: 30341 RVA: 0x002CBC69 File Offset: 0x002C9E69
	[PublicizedFrom(EAccessModifier.Private)]
	public void btnSort_OnPress(PackedBoolArray _ignoredSlots)
	{
		if (this.Bag == null)
		{
			return;
		}
		this.Bag.ItemGrid.Sort();
	}

	// Token: 0x06007686 RID: 30342 RVA: 0x002CBC84 File Offset: 0x002C9E84
	public void SetBag(Bag _bag, LootContainer _lootContainer, string _containerName, Action _onModified = null)
	{
		if (_bag == null || _lootContainer == null)
		{
			return;
		}
		this.Bag = _bag;
		this.containerName = _containerName;
		this.onBagModified = _onModified;
		this.grid.Columns = _lootContainer.size.x;
		this.grid.Rows = _lootContainer.size.y;
		ItemStackGrid itemGrid = _bag.ItemGrid;
		int num = Mathf.CeilToInt((float)itemGrid.Length / (float)this.grid.Columns);
		Vector2i vector2i = new Vector2i(this.grid.Columns * this.GridCellSize.x, num * this.GridCellSize.y);
		this.windowWidth = vector2i.x + this.windowGridWidthDifference;
		XUiC_ItemInfoWindow childByType = this.xui.GetChildByType<XUiC_ItemInfoWindow>();
		int length = itemGrid.Length;
		for (int i = 0; i < this.itemControllers.Length; i++)
		{
			XUiC_ItemStack xuiC_ItemStack = this.itemControllers[i];
			xuiC_ItemStack.SlotNumber = i;
			xuiC_ItemStack.SlotChangedEvent -= this.HandleBagSlotChangedEvent;
			xuiC_ItemStack.InfoWindow = childByType;
			xuiC_ItemStack.StackLocation = XUiC_ItemStack.StackLocationTypes.LootContainer;
			xuiC_ItemStack.UnlockStack();
			if (i < length)
			{
				xuiC_ItemStack.ForceSetItemStack(itemGrid[i]);
				xuiC_ItemStack.SlotChangedEvent += this.HandleBagSlotChangedEvent;
			}
			else
			{
				xuiC_ItemStack.ItemStack = ItemStack.Empty;
			}
		}
		base.RefreshBindings();
	}

	// Token: 0x06007687 RID: 30343 RVA: 0x002CBDE4 File Offset: 0x002C9FE4
	public override void Update(float _dt)
	{
		if (GameManager.Instance == null || GameManager.Instance.World == null)
		{
			return;
		}
		if (this.IsDirty)
		{
			base.ViewComponent.IsVisible = this.Bag != null;
			base.RefreshBindings();
			this.IsDirty = false;
		}
		base.Update(_dt);
		if (this.windowGroup.isShowing)
		{
			if (!this.xui.playerUI.playerInput.PermanentActions.Activate.IsPressed)
			{
				this.wasReleased = true;
			}
			if (this.wasReleased && !this.xui.playerUI.windowManager.IsInputActive())
			{
				if (this.xui.playerUI.playerInput.PermanentActions.Activate.IsPressed)
				{
					this.activeKeyDown = true;
				}
				if (this.xui.playerUI.playerInput.PermanentActions.Activate.WasReleased && this.activeKeyDown)
				{
					this.activeKeyDown = false;
					this.OnClose();
					this.xui.playerUI.windowManager.CloseAllOpenModalWindows(null, false);
				}
			}
			if (!this.isClosing && base.ViewComponent != null && base.ViewComponent.IsVisible && this.Bag != null && (PlatformManager.NativePlatform.Input.CurrentInputStyle != PlayerInputManager.InputStyle.Keyboard || !this.xui.playerUI.windowManager.IsInputActive()) && (this.xui.playerUI.playerInput.GUIActions.LeftStick.WasPressed || this.xui.playerUI.playerInput.PermanentActions.Reload.WasPressed))
			{
				this.standardControls.MoveAll();
			}
		}
	}

	// Token: 0x06007688 RID: 30344 RVA: 0x002CBFAC File Offset: 0x002CA1AC
	public void HandleBagSlotChangedEvent(int _slotNumber, ItemStack _stack)
	{
		if (this.Bag == null)
		{
			return;
		}
		this.Bag.SetSlot(_slotNumber, _stack);
		base.updateSearch();
	}

	// Token: 0x06007689 RID: 30345 RVA: 0x002CBFCC File Offset: 0x002CA1CC
	public void OnBagItemChangedInternal()
	{
		if (this.Bag == null)
		{
			return;
		}
		for (int i = 0; i < this.Bag.SlotCount; i++)
		{
			this.SetItemInSlot(i, this.Bag.ItemGrid[i]);
		}
		Action action = this.onBagModified;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600768A RID: 30346 RVA: 0x002CC020 File Offset: 0x002CA220
	public void SetItemInSlot(int _i, ItemStack _stack)
	{
		if (_i >= this.itemControllers.Length)
		{
			return;
		}
		XUiC_ItemStack xuiC_ItemStack = this.itemControllers[_i];
		xuiC_ItemStack.SlotChangedEvent -= this.HandleBagSlotChangedEvent;
		xuiC_ItemStack.ItemStack = _stack;
		xuiC_ItemStack.SlotChangedEvent += this.HandleBagSlotChangedEvent;
	}

	// Token: 0x0600768B RID: 30347 RVA: 0x002CC060 File Offset: 0x002CA260
	public override void OnOpen()
	{
		base.OnOpen();
		this.wasReleased = false;
		this.activeKeyDown = false;
		this.IsDirty = true;
		if (this.Bag != null)
		{
			this.Bag.OnBackpackItemsChangedInternal += this.OnBagItemChangedInternal;
			this.Bag.ItemGrid.SlotChanged += this.OnItemGridSlotChanged;
		}
	}

	// Token: 0x0600768C RID: 30348 RVA: 0x002CC0C4 File Offset: 0x002CA2C4
	public override void OnClose()
	{
		base.OnClose();
		if (this.Bag != null)
		{
			this.Bag.OnBackpackItemsChangedInternal -= this.OnBagItemChangedInternal;
			this.Bag.ItemGrid.SlotChanged -= this.OnItemGridSlotChanged;
		}
		this.Bag = null;
		this.onBagModified = null;
	}

	// Token: 0x0600768D RID: 30349 RVA: 0x002CC120 File Offset: 0x002CA320
	[PublicizedFrom(EAccessModifier.Protected)]
	public IEnumerator closeInventoryLater()
	{
		this.isClosing = true;
		yield return null;
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		this.isClosing = false;
		yield break;
	}

	// Token: 0x0600768E RID: 30350 RVA: 0x002CC12F File Offset: 0x002CA32F
	public bool AddItem(ItemStack _itemStack)
	{
		if (this.Bag == null)
		{
			return false;
		}
		this.Bag.TryStackItem(0, _itemStack);
		return _itemStack.count > 0 && this.Bag.AddItem(_itemStack);
	}

	// Token: 0x0600768F RID: 30351 RVA: 0x002CC160 File Offset: 0x002CA360
	public override bool ParseAttribute(string _name, string _value)
	{
		if (_name == "window_grid_width_difference")
		{
			this.windowGridWidthDifference = StringParsers.ParseSInt32(_value, 0, -1, NumberStyles.Integer);
			return true;
		}
		return base.ParseAttribute(_name, _value);
	}

	// Token: 0x06007690 RID: 30352 RVA: 0x002CC188 File Offset: 0x002CA388
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(_bindingName);
		if (num <= 775821220U)
		{
			if (num != 58930246U)
			{
				if (num != 610671175U)
				{
					if (num == 775821220U)
					{
						if (_bindingName == "lootcontainer_name")
						{
							_value = ((!string.IsNullOrEmpty(this.containerName)) ? this.containerName : Localization.Get("xuiStorage", false, null));
							return true;
						}
					}
				}
				else if (_bindingName == "windowWidth")
				{
					_value = this.windowWidth.ToString();
					return true;
				}
			}
			else if (_bindingName == "container_slots")
			{
				Bag bag = this.Bag;
				_value = ((bag != null) ? bag.SlotCount : 0).ToString();
				return true;
			}
		}
		else if (num <= 1899514017U)
		{
			if (num != 1249315359U)
			{
				if (num == 1899514017U)
				{
					if (_bindingName == "hasslotlocks")
					{
						XUiC_ContainerStandardControls xuiC_ContainerStandardControls = this.standardControls;
						_value = (((xuiC_ContainerStandardControls != null) ? xuiC_ContainerStandardControls.LockedSlots : null) != null).ToString();
						return true;
					}
				}
			}
			else if (_bindingName == "buttons_visible")
			{
				_value = (this.windowWidth >= 450).ToString();
				return true;
			}
		}
		else if (num != 2305669482U)
		{
			if (num == 4041168338U)
			{
				if (_bindingName == "take_all_tooltip")
				{
					_value = string.Format(Localization.Get("xuiLootTakeAllTooltip", false, null), "[action:permanent:Reload:emptystring:KeyboardWithAngleBrackets]");
					return true;
				}
			}
		}
		else if (_bindingName == "userlockmode")
		{
			XUiC_ContainerStandardControls xuiC_ContainerStandardControls2 = this.standardControls;
			_value = (xuiC_ContainerStandardControls2 != null && xuiC_ContainerStandardControls2.UserLockMode).ToString();
			return true;
		}
		return base.GetBindingValueInternal(ref _value, _bindingName);
	}

	// Token: 0x06007691 RID: 30353 RVA: 0x002CC35C File Offset: 0x002CA55C
	[PublicizedFrom(EAccessModifier.Private)]
	public void ApplyLockedSlotStates(PackedBoolArray _lockedSlots)
	{
		XUiC_ItemStack[] itemStackControllers = this.GetItemStackControllers();
		for (int i = 0; i < itemStackControllers.Length; i++)
		{
			itemStackControllers[i].UserLockedSlot = _lockedSlots != null && i < _lockedSlots.Length && _lockedSlots[i];
		}
	}

	// Token: 0x06007692 RID: 30354 RVA: 0x002CC39C File Offset: 0x002CA59C
	[PublicizedFrom(EAccessModifier.Private)]
	public void UpdateLockedSlots(XUiC_ContainerStandardControls _csc)
	{
		if (_csc == null || this.Bag == null)
		{
			return;
		}
		int slotCount = this.Bag.SlotCount;
		PackedBoolArray packedBoolArray = _csc.LockedSlots ?? new PackedBoolArray(slotCount);
		if (packedBoolArray.Length != slotCount)
		{
			packedBoolArray.Length = slotCount;
		}
		XUiC_ItemStack[] itemStackControllers = this.GetItemStackControllers();
		int num = 0;
		while (num < itemStackControllers.Length && num < packedBoolArray.Length)
		{
			packedBoolArray[num] = itemStackControllers[num].UserLockedSlot;
			num++;
		}
		_csc.LockedSlots = packedBoolArray;
	}

	// Token: 0x06007693 RID: 30355 RVA: 0x002CC416 File Offset: 0x002CA616
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnItemGridSlotChanged(int _slotNumber)
	{
		this.GetItemStackControllers()[_slotNumber].UserLockedSlot = this.Bag.ItemGrid.IsSlotLocked(_slotNumber);
		base.updateSearch();
	}

	// Token: 0x06007694 RID: 30356 RVA: 0x002CC43C File Offset: 0x002CA63C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void dropItemToGrid(ItemStack _dropStack)
	{
		base.dropItemToGrid(_dropStack);
		if (this.Bag == null || !this.Bag.CanStack(_dropStack))
		{
			return;
		}
		if (this.AddItem(_dropStack))
		{
			_dropStack.count = 0;
		}
	}

	// Token: 0x040057CD RID: 22477
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isClosing;

	// Token: 0x040057CE RID: 22478
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Window window;

	// Token: 0x040057CF RID: 22479
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Grid grid;

	// Token: 0x040057D0 RID: 22480
	[PublicizedFrom(EAccessModifier.Private)]
	public bool userLockMode;

	// Token: 0x040057D1 RID: 22481
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ContainerStandardControls standardControls;

	// Token: 0x040057D3 RID: 22483
	[PublicizedFrom(EAccessModifier.Private)]
	public string containerName;

	// Token: 0x040057D4 RID: 22484
	[PublicizedFrom(EAccessModifier.Private)]
	public Action onBagModified;

	// Token: 0x040057D6 RID: 22486
	[PublicizedFrom(EAccessModifier.Private)]
	public int windowWidth;

	// Token: 0x040057D7 RID: 22487
	[PublicizedFrom(EAccessModifier.Private)]
	public int windowGridWidthDifference;

	// Token: 0x040057D8 RID: 22488
	[PublicizedFrom(EAccessModifier.Private)]
	public bool activeKeyDown;

	// Token: 0x040057D9 RID: 22489
	[PublicizedFrom(EAccessModifier.Private)]
	public bool wasReleased;
}
