using System;
using System.Collections;
using System.Globalization;
using Audio;
using GUI_2;
using Platform;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000F9E RID: 3998
[Preserve]
public class XUiC_LootWindow : XUiController
{
	// Token: 0x17000EE1 RID: 3809
	// (get) Token: 0x06007DA6 RID: 32166 RVA: 0x002FAFEF File Offset: 0x002F91EF
	public int ContainerSlotsCount
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.containerSlotsSize.x * this.containerSlotsSize.y;
		}
	}

	// Token: 0x06007DA7 RID: 32167 RVA: 0x002FB008 File Offset: 0x002F9208
	public override void Init()
	{
		base.Init();
		this.lootContainer = base.GetChildByType<XUiC_LootContainer>();
		this.standardControls = base.GetChildByType<XUiC_ContainerStandardControls>();
		if (this.standardControls != null)
		{
			this.standardControls.GetLockedSlotsFromStorage = delegate
			{
				TEFeatureStorage tefeatureStorage = this.te;
				if (tefeatureStorage == null)
				{
					return null;
				}
				return tefeatureStorage.ItemGrid.SlotLocks;
			};
			this.standardControls.SetLockedSlotsToStorage = delegate(PackedBoolArray _slots)
			{
				TEFeatureStorage tefeatureStorage2 = this.te;
				if (((tefeatureStorage2 != null) ? tefeatureStorage2.ItemGrid.SlotLocks : null) != null)
				{
					this.te.ItemGrid.SlotLocks.CopyFrom(_slots);
					this.te.SetModified();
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
				this.lootContainer.MatchesFiltersFunc = filter;
			};
			this.standardControls.SortPressed = delegate(PackedBoolArray _)
			{
				this.te.ItemGrid.Sort();
				this.te.Parent.NotifyListeners();
			};
			this.standardControls.MoveAllowed = delegate(out XUiController _parentWindow, out XUiC_ItemStackGrid _grid, out IInventory _inventory)
			{
				_parentWindow = this;
				_grid = this.lootContainer;
				_inventory = this.xui.PlayerInventory;
				return true;
			};
			this.standardControls.MoveAllDone = delegate(bool _allMoved, bool _anyMoved)
			{
				if (_anyMoved)
				{
					Manager.BroadcastPlayByLocalPlayer(this.te.ToWorldPos().ToVector3() + Vector3.one * 0.5f, "UseActions/takeall1");
				}
				if (_allMoved)
				{
					ThreadManager.StartCoroutine(this.closeInventoryLater());
				}
			};
		}
		base.registerForInputStyleChanges();
	}

	// Token: 0x06007DA8 RID: 32168 RVA: 0x002FB114 File Offset: 0x002F9314
	public override void Update(float _dt)
	{
		base.Update(_dt);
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
				this.xui.playerUI.windowManager.CloseAllOpenModalWindows(null, false);
			}
		}
		if (this.te != null)
		{
			Vector3 vector = this.te.ToWorldCenterPos();
			if (vector != Vector3.zero)
			{
				float num = Constants.cCollectItemDistance + 30f;
				float sqrMagnitude = (this.xui.playerUI.entityPlayer.position - vector).sqrMagnitude;
				if (sqrMagnitude > num * num)
				{
					Log.Out("Loot Window closed at distance {0}", new object[] { Mathf.Sqrt(sqrMagnitude) });
					this.xui.playerUI.windowManager.CloseAllOpenModalWindows(null, false);
				}
			}
		}
		if (!this.isClosing && base.ViewComponent != null && base.ViewComponent.IsVisible && (PlatformManager.NativePlatform.Input.CurrentInputStyle != PlayerInputManager.InputStyle.Keyboard || !this.xui.playerUI.windowManager.IsInputActive()) && (this.xui.playerUI.playerInput.GUIActions.LeftStick.WasPressed || this.xui.playerUI.playerInput.PermanentActions.Reload.WasPressed))
		{
			this.standardControls.MoveAll();
		}
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x06007DA9 RID: 32169 RVA: 0x002FB314 File Offset: 0x002F9514
	public void SetTileEntityChest(string _lootContainerName, TEFeatureStorage _te, bool _playOpenSound = true)
	{
		this.te = _te;
		this.lootContainerName = _lootContainerName;
		this.playOpenSound = _playOpenSound;
		if (this.te == null)
		{
			return;
		}
		this.containerSlotsSize = this.te.ItemGrid.ContainerSize;
		Vector2i vector2i = new Vector2i(this.containerSlotsSize.x * this.lootContainer.GridCellSize.x, this.containerSlotsSize.y * this.lootContainer.GridCellSize.y);
		this.windowWidth = vector2i.x + this.windowGridWidthDifference;
		this.lootContainer.SetSlots(this.te);
		ITileEntitySignable selfOrFeature = _te.GetSelfOrFeature<ITileEntitySignable>();
		if (selfOrFeature != null)
		{
			GeneratedTextManager.GetDisplayText(selfOrFeature.GetAuthoredText(), delegate(string _containerName)
			{
				if (!string.IsNullOrEmpty(_containerName))
				{
					this.lootContainerName = _containerName;
				}
			}, true, true, GeneratedTextManager.TextFilteringMode.FilterWithSafeString, GeneratedTextManager.BbCodeSupportMode.SupportedAndAddEscapes);
		}
	}

	// Token: 0x06007DAA RID: 32170 RVA: 0x002FB3E0 File Offset: 0x002F95E0
	public override void OnOpen()
	{
		base.OnOpen();
		this.isClosing = false;
		this.xui.CalloutWindow.ClearCallouts(XUiC_GamepadCalloutWindow.CalloutType.MenuLoot);
		this.xui.CalloutWindow.AddCallout(UIUtils.ButtonIcon.LeftStickButton, "igcoLootAll", XUiC_GamepadCalloutWindow.CalloutType.MenuLoot);
		this.xui.CalloutWindow.AddCallout(UIUtils.ButtonIcon.FaceButtonNorth, "igcoInspect", XUiC_GamepadCalloutWindow.CalloutType.MenuLoot);
		this.xui.CalloutWindow.AddCallout(UIUtils.ButtonIcon.FaceButtonEast, "igcoExit", XUiC_GamepadCalloutWindow.CalloutType.MenuLoot);
		this.xui.CalloutWindow.EnableCallouts(XUiC_GamepadCalloutWindow.CalloutType.MenuLoot, 0f);
		this.lootContainer.SelectCursorElement(true, false);
		if (this.playOpenSound)
		{
			LootContainer lootContainer = LootContainer.GetLootContainer(this.te.lootListName, true);
			this.playSound((lootContainer != null) ? lootContainer.soundOpen : null);
		}
	}

	// Token: 0x06007DAB RID: 32171 RVA: 0x002FB4A0 File Offset: 0x002F96A0
	public override void OnClose()
	{
		this.wasReleased = false;
		this.activeKeyDown = false;
		EntityPlayerLocal entityPlayer = this.xui.playerUI.entityPlayer;
		entityPlayer.MinEventContext.TileEntity = this.te;
		entityPlayer.MinEventContext.BlockValue = this.te.blockValue;
		entityPlayer.FireEvent(MinEventTypes.onSelfCloseLootContainer, true);
		if (this.te == null)
		{
			return;
		}
		LootContainer lootContainer = LootContainer.GetLootContainer(this.te.lootListName, true);
		this.playSound((lootContainer != null) ? lootContainer.soundClose : null);
		if (this.standardControls != null)
		{
			this.standardControls.UserLockMode = false;
		}
		this.SetTileEntityChest("", null, true);
		this.xui.CalloutWindow.ClearCallouts(XUiC_GamepadCalloutWindow.CalloutType.MenuLoot);
		this.xui.CalloutWindow.DisableCallouts(XUiC_GamepadCalloutWindow.CalloutType.MenuLoot);
		base.OnClose();
	}

	// Token: 0x06007DAC RID: 32172 RVA: 0x002FB570 File Offset: 0x002F9770
	[PublicizedFrom(EAccessModifier.Private)]
	public void playSound(string _soundName)
	{
		if (_soundName == null)
		{
			return;
		}
		Manager.BroadcastPlayByLocalPlayer(this.te.ToWorldPos().ToVector3() + Vector3.one * 0.5f, _soundName);
	}

	// Token: 0x06007DAD RID: 32173 RVA: 0x002FB5AE File Offset: 0x002F97AE
	public PreferenceTracker GetPreferenceTrackerFromTileEntity()
	{
		TEFeatureStorage tefeatureStorage = this.te;
		if (tefeatureStorage == null)
		{
			return null;
		}
		return tefeatureStorage.ItemGrid.Preferences;
	}

	// Token: 0x06007DAE RID: 32174 RVA: 0x002FB5C6 File Offset: 0x002F97C6
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator closeInventoryLater()
	{
		this.isClosing = true;
		yield return null;
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		this.isClosing = false;
		yield break;
	}

	// Token: 0x06007DAF RID: 32175 RVA: 0x002FB5D5 File Offset: 0x002F97D5
	public override bool ParseAttribute(string _name, string _value)
	{
		if (_name == "window_grid_width_difference")
		{
			this.windowGridWidthDifference = StringParsers.ParseSInt32(_value, 0, -1, NumberStyles.Integer);
			return true;
		}
		return base.ParseAttribute(_name, _value);
	}

	// Token: 0x06007DB0 RID: 32176 RVA: 0x002FB600 File Offset: 0x002F9800
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		if (_bindingName == "windowWidth")
		{
			_value = this.windowWidth.ToString();
			return true;
		}
		if (_bindingName == "lootcontainer_name")
		{
			_value = ((!string.IsNullOrEmpty(this.lootContainerName)) ? this.lootContainerName : Localization.Get("xuiLoot", false, null));
			return true;
		}
		if (_bindingName == "take_all_tooltip")
		{
			if (base.CurrentInputStyle == PlayerInputManager.InputStyle.Keyboard)
			{
				_value = string.Format(Localization.Get("xuiLootTakeAllTooltip", false, null), "[action:permanent:Reload:emptystring:KeyboardWithAngleBrackets]");
			}
			else
			{
				_value = string.Format(Localization.Get("xuiLootTakeAllTooltip", false, null), this.xui.playerUI.playerInput.GUIActions.LeftStick.GetBindingString(true, PlatformManager.NativePlatform.Input.CurrentControllerInputStyle, XUiUtils.EmptyBindingStyle.LocalizedNone, XUiUtils.DisplayStyle.Plain, false, null));
			}
			return true;
		}
		if (_bindingName == "buttons_visible")
		{
			_value = (this.windowWidth >= 450).ToString();
			return true;
		}
		if (_bindingName == "container_slots")
		{
			_value = this.ContainerSlotsCount.ToString();
			return true;
		}
		if (!(_bindingName == "hasslotlocks"))
		{
			return base.GetBindingValueInternal(ref _value, _bindingName);
		}
		TEFeatureStorage tefeatureStorage = this.te;
		_value = (((tefeatureStorage != null) ? tefeatureStorage.ItemGrid.SlotLocks : null) != null).ToString();
		return true;
	}

	// Token: 0x17000EE2 RID: 3810
	// (get) Token: 0x06007DB1 RID: 32177 RVA: 0x002FB764 File Offset: 0x002F9964
	[XuiXmlBinding("gridDimensions")]
	public Vector2i GridDimensions
	{
		get
		{
			return this.containerSlotsSize;
		}
	}

	// Token: 0x06007DB2 RID: 32178 RVA: 0x002FB76C File Offset: 0x002F996C
	[XuiXmlBinding("userlockmode")]
	[PublicizedFrom(EAccessModifier.Private)]
	public bool bindingUserLockMode()
	{
		XUiC_ContainerStandardControls xuiC_ContainerStandardControls = this.standardControls;
		return xuiC_ContainerStandardControls != null && xuiC_ContainerStandardControls.UserLockMode;
	}

	// Token: 0x06007DB3 RID: 32179 RVA: 0x002FB77F File Offset: 0x002F997F
	[XuiXmlBinding("container_slots")]
	[PublicizedFrom(EAccessModifier.Private)]
	public int bindingContainerSlots()
	{
		return this.ContainerSlotsCount;
	}

	// Token: 0x06007DB4 RID: 32180 RVA: 0x002FB788 File Offset: 0x002F9988
	[PublicizedFrom(EAccessModifier.Private)]
	public void ApplyLockedSlotStates(PackedBoolArray _lockedSlots)
	{
		XUiC_ItemStack[] itemStackControllers = this.lootContainer.GetItemStackControllers();
		for (int i = 0; i < itemStackControllers.Length; i++)
		{
			itemStackControllers[i].UserLockedSlot = _lockedSlots != null && i < _lockedSlots.Length && _lockedSlots[i];
		}
	}

	// Token: 0x06007DB5 RID: 32181 RVA: 0x002FB7D0 File Offset: 0x002F99D0
	[PublicizedFrom(EAccessModifier.Private)]
	public void UpdateLockedSlots(XUiC_ContainerStandardControls _csc)
	{
		if (_csc != null)
		{
			TEFeatureStorage tefeatureStorage = this.te;
			if (((tefeatureStorage != null) ? tefeatureStorage.ItemGrid.SlotLocks : null) != null)
			{
				int containerSlotsCount = this.ContainerSlotsCount;
				PackedBoolArray packedBoolArray = _csc.LockedSlots ?? new PackedBoolArray(containerSlotsCount);
				if (packedBoolArray.Length != containerSlotsCount)
				{
					packedBoolArray.Length = containerSlotsCount;
				}
				XUiC_ItemStack[] itemStackControllers = this.lootContainer.GetItemStackControllers();
				int num = 0;
				while (num < itemStackControllers.Length && num < packedBoolArray.Length)
				{
					packedBoolArray[num] = itemStackControllers[num].UserLockedSlot;
					num++;
				}
				_csc.LockedSlots = packedBoolArray;
				return;
			}
		}
	}

	// Token: 0x04005D28 RID: 23848
	[PublicizedFrom(EAccessModifier.Private)]
	public TEFeatureStorage te;

	// Token: 0x04005D29 RID: 23849
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_LootContainer lootContainer;

	// Token: 0x04005D2A RID: 23850
	[PublicizedFrom(EAccessModifier.Private)]
	public bool userLockMode;

	// Token: 0x04005D2B RID: 23851
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ContainerStandardControls standardControls;

	// Token: 0x04005D2C RID: 23852
	[PublicizedFrom(EAccessModifier.Private)]
	public string lootContainerName;

	// Token: 0x04005D2D RID: 23853
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2i containerSlotsSize;

	// Token: 0x04005D2E RID: 23854
	[PublicizedFrom(EAccessModifier.Private)]
	public int windowWidth;

	// Token: 0x04005D2F RID: 23855
	[PublicizedFrom(EAccessModifier.Private)]
	public int windowGridWidthDifference;

	// Token: 0x04005D30 RID: 23856
	[PublicizedFrom(EAccessModifier.Private)]
	public bool playOpenSound;

	// Token: 0x04005D31 RID: 23857
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isClosing;

	// Token: 0x04005D32 RID: 23858
	[PublicizedFrom(EAccessModifier.Private)]
	public bool activeKeyDown;

	// Token: 0x04005D33 RID: 23859
	[PublicizedFrom(EAccessModifier.Private)]
	public bool wasReleased;
}
