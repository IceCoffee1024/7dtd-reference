using System;
using System.Runtime.CompilerServices;
using UnityEngine.Scripting;

// Token: 0x02000F1F RID: 3871
[Preserve]
public class XUiC_ContainerStandardControls : XUiController
{
	// Token: 0x17000E40 RID: 3648
	// (get) Token: 0x060078C9 RID: 30921 RVA: 0x002DDF3F File Offset: 0x002DC13F
	// (set) Token: 0x060078CA RID: 30922 RVA: 0x002DDF52 File Offset: 0x002DC152
	public PackedBoolArray LockedSlots
	{
		get
		{
			Func<PackedBoolArray> getLockedSlotsFromStorage = this.GetLockedSlotsFromStorage;
			if (getLockedSlotsFromStorage == null)
			{
				return null;
			}
			return getLockedSlotsFromStorage();
		}
		set
		{
			Action<PackedBoolArray> setLockedSlotsToStorage = this.SetLockedSlotsToStorage;
			if (setLockedSlotsToStorage == null)
			{
				return;
			}
			setLockedSlotsToStorage(value);
		}
	}

	// Token: 0x17000E41 RID: 3649
	// (get) Token: 0x060078CB RID: 30923 RVA: 0x002DDF65 File Offset: 0x002DC165
	// (set) Token: 0x060078CC RID: 30924 RVA: 0x002DDF70 File Offset: 0x002DC170
	public bool UserLockMode
	{
		get
		{
			return this.userLockMode;
		}
		set
		{
			if (value == this.userLockMode)
			{
				return;
			}
			this.userLockMode = value;
			if (!this.userLockMode)
			{
				Action<XUiC_ContainerStandardControls> updateLockedSlotStates = this.UpdateLockedSlotStates;
				if (updateLockedSlotStates != null)
				{
					updateLockedSlotStates(this);
				}
			}
			if (this.btnToggleLockMode != null)
			{
				this.btnToggleLockMode.IsSelected = value;
			}
			base.WindowGroup.isEscClosable = !this.userLockMode;
			this.xui.playerUI.windowManager.GetModalWindow().isEscClosable = !this.userLockMode;
			this.IsDirty = true;
			Action<bool> lockModeToggled = this.LockModeToggled;
			if (lockModeToggled == null)
			{
				return;
			}
			lockModeToggled(this.userLockMode);
		}
	}

	// Token: 0x17000E42 RID: 3650
	// (get) Token: 0x060078CD RID: 30925 RVA: 0x002DE010 File Offset: 0x002DC210
	[XuiXmlBinding("filtering_active")]
	public bool FilteringActive
	{
		get
		{
			return this.FilterCategories || this.FilterTextSelected;
		}
	}

	// Token: 0x17000E43 RID: 3651
	// (get) Token: 0x060078CE RID: 30926 RVA: 0x002DE022 File Offset: 0x002DC222
	// (set) Token: 0x060078CF RID: 30927 RVA: 0x002DE044 File Offset: 0x002DC244
	[XuiXmlBinding("filter_categories")]
	public bool FilterCategories
	{
		get
		{
			if (this.filterCategories)
			{
				XUiC_ButtonSelectable xuiC_ButtonSelectable = this.btnFilterCategory;
				return xuiC_ButtonSelectable == null || xuiC_ButtonSelectable.ViewComponent.IsVisible;
			}
			return false;
		}
		set
		{
			if (this.filterCategories == value)
			{
				return;
			}
			if (value)
			{
				this.UserLockMode = false;
				this.FilterTextSelected = false;
			}
			this.filterCategories = value;
			if (this.btnFilterText != null)
			{
				this.btnFilterCategory.IsSelected = value;
			}
			this.triggerFilterChanged = true;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000E44 RID: 3652
	// (get) Token: 0x060078D0 RID: 30928 RVA: 0x002DE095 File Offset: 0x002DC295
	// (set) Token: 0x060078D1 RID: 30929 RVA: 0x002DE0B8 File Offset: 0x002DC2B8
	[XuiXmlBinding("filter_text_selected")]
	public bool FilterTextSelected
	{
		get
		{
			if (this.filterTextSelected)
			{
				XUiC_ButtonSelectable xuiC_ButtonSelectable = this.btnFilterText;
				return xuiC_ButtonSelectable == null || xuiC_ButtonSelectable.ViewComponent.IsVisible;
			}
			return false;
		}
		set
		{
			if (this.filterTextSelected == value)
			{
				return;
			}
			if (value)
			{
				this.UserLockMode = false;
				this.FilterCategories = false;
			}
			this.filterTextSelected = value;
			if (this.btnFilterText != null)
			{
				this.btnFilterText.IsSelected = value;
			}
			this.triggerFilterChanged = true;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000E45 RID: 3653
	// (get) Token: 0x060078D2 RID: 30930 RVA: 0x002DE109 File Offset: 0x002DC309
	// (set) Token: 0x060078D3 RID: 30931 RVA: 0x002DE11C File Offset: 0x002DC31C
	[XuiXmlBinding("filter_text")]
	public string FilterText
	{
		get
		{
			XUiC_TextInput xuiC_TextInput = this.txtFilterText;
			if (xuiC_TextInput == null)
			{
				return null;
			}
			return xuiC_TextInput.Text;
		}
		set
		{
			if (string.Equals(this.txtFilterText.Text, value, StringComparison.Ordinal))
			{
				return;
			}
			if (this.txtFilterText != null)
			{
				this.txtFilterText.Text = value;
			}
			this.triggerFilterChanged = true;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000E46 RID: 3654
	// (get) Token: 0x060078D4 RID: 30932 RVA: 0x002DE155 File Offset: 0x002DC355
	public string FilterCategory
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_CategoryList xuiC_CategoryList = this.categoryFiltersArea;
			if (xuiC_CategoryList == null)
			{
				return null;
			}
			XUiC_CategoryEntry currentCategory = xuiC_CategoryList.CurrentCategory;
			if (currentCategory == null)
			{
				return null;
			}
			return currentCategory.CategoryName;
		}
	}

	// Token: 0x060078D5 RID: 30933 RVA: 0x002DE174 File Offset: 0x002DC374
	public override void Init()
	{
		base.Init();
		XUiController xuiController = base.GetChildById("btnSort");
		if (xuiController != null)
		{
			xuiController.OnPress += delegate(XUiController _, int _)
			{
				this.Sort();
			};
		}
		xuiController = base.GetChildById("btnMoveAll");
		if (xuiController != null)
		{
			xuiController.OnPress += delegate(XUiController _, int _)
			{
				this.MoveAll();
			};
		}
		xuiController = base.GetChildById("btnMoveFillAndSmart");
		if (xuiController != null)
		{
			xuiController.OnPress += delegate(XUiController _, int _)
			{
				this.MoveFillAndSmart();
			};
		}
		xuiController = base.GetChildById("btnMoveFillStacks");
		if (xuiController != null)
		{
			xuiController.OnPress += delegate(XUiController _, int _)
			{
				this.MoveFillStacks();
			};
		}
		xuiController = base.GetChildById("btnMoveSmart");
		if (xuiController != null)
		{
			xuiController.OnPress += delegate(XUiController _, int _)
			{
				this.MoveSmart();
			};
		}
		XUiC_CategoryList xuiC_CategoryList = this.categoryFiltersArea;
		if (xuiC_CategoryList != null)
		{
			xuiC_CategoryList.SetupCategoriesDefinedForTraders();
		}
		XUiC_CategoryList xuiC_CategoryList2 = this.categoryFiltersArea;
		if (xuiC_CategoryList2 == null)
		{
			return;
		}
		xuiC_CategoryList2.SetCategoryToFirst();
	}

	// Token: 0x060078D6 RID: 30934 RVA: 0x002DE24E File Offset: 0x002DC44E
	public override void OnOpen()
	{
		base.OnOpen();
		Action<PackedBoolArray> applyLockedSlotStates = this.ApplyLockedSlotStates;
		if (applyLockedSlotStates != null)
		{
			applyLockedSlotStates(this.LockedSlots);
		}
		this.triggerFilterChanged = true;
	}

	// Token: 0x060078D7 RID: 30935 RVA: 0x002DE274 File Offset: 0x002DC474
	public override void OnClose()
	{
		base.OnClose();
		this.UserLockMode = false;
	}

	// Token: 0x060078D8 RID: 30936 RVA: 0x002DE283 File Offset: 0x002DC483
	public void Sort()
	{
		Action<XUiC_ContainerStandardControls> updateLockedSlotStates = this.UpdateLockedSlotStates;
		if (updateLockedSlotStates != null)
		{
			updateLockedSlotStates(this);
		}
		Action<PackedBoolArray> sortPressed = this.SortPressed;
		if (sortPressed == null)
		{
			return;
		}
		sortPressed(this.LockedSlots);
	}

	// Token: 0x060078D9 RID: 30937 RVA: 0x002DE2B0 File Offset: 0x002DC4B0
	public void MoveAll()
	{
		Action<XUiC_ContainerStandardControls> updateLockedSlotStates = this.UpdateLockedSlotStates;
		if (updateLockedSlotStates != null)
		{
			updateLockedSlotStates(this);
		}
		XUiController xuiController;
		XUiC_ItemStackGrid xuiC_ItemStackGrid;
		IInventory inventory;
		if (this.MoveAllowed(out xuiController, out xuiC_ItemStackGrid, out inventory))
		{
			ValueTuple<bool, bool> valueTuple = XUiM_LootContainer.StashItems(xuiController, xuiC_ItemStackGrid, inventory, 0, this.LockedSlots, XUiM_LootContainer.EItemMoveKind.All, this.MoveStartBottomRight);
			bool item = valueTuple.Item1;
			bool item2 = valueTuple.Item2;
			Action<bool, bool> moveAllDone = this.MoveAllDone;
			if (moveAllDone == null)
			{
				return;
			}
			moveAllDone(item, item2);
		}
	}

	// Token: 0x060078DA RID: 30938 RVA: 0x002DE31C File Offset: 0x002DC51C
	public void MoveFillAndSmart()
	{
		Action<XUiC_ContainerStandardControls> updateLockedSlotStates = this.UpdateLockedSlotStates;
		if (updateLockedSlotStates != null)
		{
			updateLockedSlotStates(this);
		}
		XUiController xuiController;
		XUiC_ItemStackGrid xuiC_ItemStackGrid;
		IInventory inventory;
		if (this.MoveAllowed(out xuiController, out xuiC_ItemStackGrid, out inventory))
		{
			XUiM_LootContainer.StashItems(xuiController, xuiC_ItemStackGrid, inventory, 0, this.LockedSlots, XUiM_LootContainer.EItemMoveKind.FillOnlyFirstCreateSecond, this.MoveStartBottomRight);
		}
	}

	// Token: 0x060078DB RID: 30939 RVA: 0x002DE368 File Offset: 0x002DC568
	public void MoveFillStacks()
	{
		Action<XUiC_ContainerStandardControls> updateLockedSlotStates = this.UpdateLockedSlotStates;
		if (updateLockedSlotStates != null)
		{
			updateLockedSlotStates(this);
		}
		XUiController xuiController;
		XUiC_ItemStackGrid xuiC_ItemStackGrid;
		IInventory inventory;
		if (this.MoveAllowed(out xuiController, out xuiC_ItemStackGrid, out inventory))
		{
			XUiM_LootContainer.StashItems(xuiController, xuiC_ItemStackGrid, inventory, 0, this.LockedSlots, XUiM_LootContainer.EItemMoveKind.FillOnly, this.MoveStartBottomRight);
		}
	}

	// Token: 0x060078DC RID: 30940 RVA: 0x002DE3B4 File Offset: 0x002DC5B4
	public void MoveSmart()
	{
		Action<XUiC_ContainerStandardControls> updateLockedSlotStates = this.UpdateLockedSlotStates;
		if (updateLockedSlotStates != null)
		{
			updateLockedSlotStates(this);
		}
		XUiController xuiController;
		XUiC_ItemStackGrid xuiC_ItemStackGrid;
		IInventory inventory;
		if (this.MoveAllowed(out xuiController, out xuiC_ItemStackGrid, out inventory))
		{
			XUiM_LootContainer.StashItems(xuiController, xuiC_ItemStackGrid, inventory, 0, this.LockedSlots, XUiM_LootContainer.EItemMoveKind.FillAndCreate, this.MoveStartBottomRight);
		}
	}

	// Token: 0x060078DD RID: 30941 RVA: 0x002DE3FD File Offset: 0x002DC5FD
	[XuiBindEvent("OnButtonSelected", "btnToggleLockMode")]
	public void btnToggleLockMode_Selected(XUiC_ButtonSelectable _sender, bool _isSelected)
	{
		this.UserLockMode = _isSelected;
	}

	// Token: 0x060078DE RID: 30942 RVA: 0x002DE406 File Offset: 0x002DC606
	[XuiBindEvent("OnButtonSelected", "btnFilterCategory")]
	public void btnFilterCategory_Selected(XUiC_ButtonSelectable _sender, bool _isSelected)
	{
		this.FilterCategories = _isSelected;
	}

	// Token: 0x060078DF RID: 30943 RVA: 0x002DE40F File Offset: 0x002DC60F
	[XuiBindEvent("OnButtonSelected", "btnFilterText")]
	public void btnFilterText_Selected(XUiC_ButtonSelectable _sender, bool _isSelected)
	{
		this.FilterTextSelected = _isSelected;
	}

	// Token: 0x060078E0 RID: 30944 RVA: 0x002DE418 File Offset: 0x002DC618
	[XuiBindEvent("OnChangeHandler", "txtFilterText")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void searchInputChanged(XUiController _sender, string _text, bool _changeFromCode)
	{
		this.triggerFilterChanged = true;
	}

	// Token: 0x060078E1 RID: 30945 RVA: 0x002DE418 File Offset: 0x002DC618
	[XuiBindEvent("CategoryChanged", "categoryFiltersArea")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void filterCategoryChanged(XUiC_CategoryEntry _categoryEntry)
	{
		this.triggerFilterChanged = true;
	}

	// Token: 0x060078E2 RID: 30946 RVA: 0x002DE424 File Offset: 0x002DC624
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ContainerStandardControls.MatchesFiltersDelegate GetActiveFilters()
	{
		if (!this.FilteringActive)
		{
			return null;
		}
		XUiC_ContainerStandardControls.MatchesFiltersDelegate matchesFiltersDelegate = null;
		string filterText = this.FilterText;
		if (this.FilterTextSelected && !string.IsNullOrEmpty(filterText))
		{
			matchesFiltersDelegate = XUiC_ContainerStandardControls.<GetActiveFilters>g__CombineDelegates|56_2(matchesFiltersDelegate, delegate(ItemStack stack)
			{
				if (stack.IsEmpty())
				{
					return false;
				}
				ItemClass itemClass = stack.itemValue.ItemClass;
				return itemClass.GetItemName().Contains(filterText, StringComparison.CurrentCultureIgnoreCase) || itemClass.GetLocalizedItemName().Contains(filterText, StringComparison.CurrentCultureIgnoreCase);
			});
		}
		string itemGroupName = this.FilterCategory;
		if (this.FilterCategories && !string.IsNullOrEmpty(itemGroupName))
		{
			matchesFiltersDelegate = XUiC_ContainerStandardControls.<GetActiveFilters>g__CombineDelegates|56_2(matchesFiltersDelegate, delegate(ItemStack stack)
			{
				if (stack.IsEmpty())
				{
					return false;
				}
				ItemClass itemClass2 = stack.itemValue.ItemClass;
				string[] array = itemClass2.Groups;
				if (itemClass2.IsBlock())
				{
					array = Block.list[stack.itemValue.type].GroupNames;
				}
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] != null && array[i].EqualsCaseInsensitive(itemGroupName))
					{
						return true;
					}
				}
				return false;
			});
		}
		return matchesFiltersDelegate;
	}

	// Token: 0x060078E3 RID: 30947 RVA: 0x002DE4AC File Offset: 0x002DC6AC
	public override bool ParseAttribute(string _name, string _value)
	{
		if (_name == "move_start_bottom_left")
		{
			this.MoveStartBottomRight = StringParsers.ParseBool(_value, 0, -1, true);
			return true;
		}
		return base.ParseAttribute(_name, _value);
	}

	// Token: 0x060078E4 RID: 30948 RVA: 0x002DE4D4 File Offset: 0x002DC6D4
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.UserLockMode)
		{
			PlayerActionsLocal playerInput = this.xui.playerUI.playerInput;
			if (playerInput.GUIActions.Cancel.WasPressed || playerInput.PermanentActions.Cancel.WasPressed)
			{
				this.UserLockMode = false;
			}
		}
		base.handleDirtyUpdateDefault();
		if (this.triggerFilterChanged)
		{
			this.triggerFilterChanged = false;
			XUiC_ContainerStandardControls.SearchFiltersChangedDelegate searchFiltersChanged = this.SearchFiltersChanged;
			if (searchFiltersChanged == null)
			{
				return;
			}
			searchFiltersChanged(this.GetActiveFilters());
		}
	}

	// Token: 0x060078EB RID: 30955 RVA: 0x002DE580 File Offset: 0x002DC780
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public static XUiC_ContainerStandardControls.MatchesFiltersDelegate <GetActiveFilters>g__CombineDelegates|56_2(XUiC_ContainerStandardControls.MatchesFiltersDelegate _old, XUiC_ContainerStandardControls.MatchesFiltersDelegate _new)
	{
		if (_old == null)
		{
			return _new;
		}
		return (ItemStack stack) => _old(stack) && _new(stack);
	}

	// Token: 0x04005992 RID: 22930
	public Func<PackedBoolArray> GetLockedSlotsFromStorage;

	// Token: 0x04005993 RID: 22931
	public Action<PackedBoolArray> SetLockedSlotsToStorage;

	// Token: 0x04005994 RID: 22932
	public Action<PackedBoolArray> ApplyLockedSlotStates;

	// Token: 0x04005995 RID: 22933
	public Action<XUiC_ContainerStandardControls> UpdateLockedSlotStates;

	// Token: 0x04005996 RID: 22934
	public Action<PackedBoolArray> SortPressed;

	// Token: 0x04005997 RID: 22935
	public Action<bool> LockModeToggled;

	// Token: 0x04005998 RID: 22936
	public XUiC_ContainerStandardControls.MoveAllowedDelegate MoveAllowed;

	// Token: 0x04005999 RID: 22937
	public Action<bool, bool> MoveAllDone;

	// Token: 0x0400599A RID: 22938
	public bool MoveStartBottomRight;

	// Token: 0x0400599B RID: 22939
	public XUiC_ContainerStandardControls.SearchFiltersChangedDelegate SearchFiltersChanged;

	// Token: 0x0400599C RID: 22940
	[XuiBindComponent("btnToggleLockMode", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_ButtonSelectable btnToggleLockMode;

	// Token: 0x0400599D RID: 22941
	[XuiBindComponent("btnFilterCategory", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_ButtonSelectable btnFilterCategory;

	// Token: 0x0400599E RID: 22942
	[XuiBindComponent("categoryFiltersArea", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_CategoryList categoryFiltersArea;

	// Token: 0x0400599F RID: 22943
	[XuiBindComponent("btnFilterText", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_ButtonSelectable btnFilterText;

	// Token: 0x040059A0 RID: 22944
	[XuiBindComponent("txtFilterText", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_TextInput txtFilterText;

	// Token: 0x040059A1 RID: 22945
	[PublicizedFrom(EAccessModifier.Private)]
	public bool userLockMode;

	// Token: 0x040059A2 RID: 22946
	[PublicizedFrom(EAccessModifier.Private)]
	public bool filterCategories;

	// Token: 0x040059A3 RID: 22947
	[PublicizedFrom(EAccessModifier.Private)]
	public bool filterTextSelected;

	// Token: 0x040059A4 RID: 22948
	[PublicizedFrom(EAccessModifier.Private)]
	public bool filteringActive;

	// Token: 0x040059A5 RID: 22949
	[PublicizedFrom(EAccessModifier.Private)]
	public bool triggerFilterChanged;

	// Token: 0x040059A6 RID: 22950
	[PublicizedFrom(EAccessModifier.Private)]
	public TweenColor lockModeButtonColorTweener;

	// Token: 0x02000F20 RID: 3872
	// (Invoke) Token: 0x060078ED RID: 30957
	public delegate bool MatchesFiltersDelegate(ItemStack _stack);

	// Token: 0x02000F21 RID: 3873
	// (Invoke) Token: 0x060078F1 RID: 30961
	public delegate void SearchFiltersChangedDelegate(XUiC_ContainerStandardControls.MatchesFiltersDelegate _newFiltersDelegate);

	// Token: 0x02000F22 RID: 3874
	// (Invoke) Token: 0x060078F5 RID: 30965
	public delegate bool MoveAllowedDelegate(out XUiController _parentWindow, out XUiC_ItemStackGrid _sourceGrid, out IInventory _destinationInventory);
}
