using System;
using GUI_2;
using UnityEngine.Scripting;

// Token: 0x02000EDF RID: 3807
[Preserve]
public class XUiC_Backpack : XUiC_ItemStackGrid
{
	// Token: 0x17000E0B RID: 3595
	// (get) Token: 0x06007659 RID: 30297 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override XUiC_ItemStack.StackLocationTypes StackLocation
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return XUiC_ItemStack.StackLocationTypes.Backpack;
		}
	}

	// Token: 0x17000E0C RID: 3596
	// (get) Token: 0x0600765A RID: 30298 RVA: 0x002CB131 File Offset: 0x002C9331
	// (set) Token: 0x0600765B RID: 30299 RVA: 0x002CB139 File Offset: 0x002C9339
	[XuiXmlBinding("container_slots")]
	public int BackpackSlots
	{
		get
		{
			return this.backpackSlots;
		}
		set
		{
			if (this.backpackSlots == value)
			{
				return;
			}
			this.backpackSlots = value;
			this.RefreshBackpackSlots();
		}
	}

	// Token: 0x0600765C RID: 30300 RVA: 0x002CB152 File Offset: 0x002C9352
	public void RefreshBackpackSlots()
	{
		this.SetStacks(this.GetSlots());
		this.IsDirty = true;
	}

	// Token: 0x0600765D RID: 30301 RVA: 0x002CB167 File Offset: 0x002C9367
	[PublicizedFrom(EAccessModifier.Protected)]
	public void PlayerInventory_OnBackpackItemsChanged()
	{
		this.RefreshBackpackSlots();
		base.updateSearch();
	}

	// Token: 0x0600765E RID: 30302 RVA: 0x002CB175 File Offset: 0x002C9375
	public override ItemStack[] GetSlots()
	{
		return this.xui.PlayerInventory.GetBackpackItemStacks();
	}

	// Token: 0x0600765F RID: 30303 RVA: 0x002CB188 File Offset: 0x002C9388
	[PublicizedFrom(EAccessModifier.Protected)]
	public override ItemStack[] getUISlots()
	{
		ItemStack[] array = new ItemStack[this.BackpackSlots];
		for (int i = 0; i < this.BackpackSlots; i++)
		{
			array[i] = ((i < this.itemControllers.Length) ? this.itemControllers[i].ItemStack.Clone() : ItemStack.Empty);
		}
		return array;
	}

	// Token: 0x06007660 RID: 30304 RVA: 0x002CB1DA File Offset: 0x002C93DA
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateBackend(ItemStack[] stackList)
	{
		this.xui.PlayerInventory.SetBackpackItemStacks(stackList);
	}

	// Token: 0x06007661 RID: 30305 RVA: 0x002CB1F0 File Offset: 0x002C93F0
	public override void OnOpen()
	{
		base.OnOpen();
		this.wasHoldingItem = !this.xui.DragAndDropWindow.CurrentStack.IsEmpty();
		this.UpdateCallouts(this.wasHoldingItem);
		this.xui.CalloutWindow.EnableCallouts(XUiC_GamepadCalloutWindow.CalloutType.Menu, 0f);
		if (EffectManager.GetValue(PassiveEffects.ShuffledBackpack, null, 0f, this.xui.playerUI.entityPlayer, null, default(FastTags<TagGroup.Global>), true, true, true, true, true, 1, true, false) > 0f)
		{
			ItemStack[] slots = this.GetSlots();
			GameRandom rand = this.xui.playerUI.entityPlayer.rand;
			for (int i = 0; i < slots.Length * 2; i++)
			{
				int num = rand.RandomRange(slots.Length);
				int num2 = rand.RandomRange(slots.Length);
				if (!this.itemControllers[num].StackLock && !this.itemControllers[num2].StackLock)
				{
					ItemStack itemStack = slots[num];
					slots[num] = slots[num2];
					slots[num2] = itemStack;
				}
			}
			this.SetStacks(slots);
		}
		else
		{
			this.SetStacks(this.GetSlots());
		}
		this.xui.PlayerInventory.OnBackpackItemsChanged += this.PlayerInventory_OnBackpackItemsChanged;
	}

	// Token: 0x06007662 RID: 30306 RVA: 0x002CB327 File Offset: 0x002C9527
	public override void OnClose()
	{
		base.OnClose();
		this.xui.CalloutWindow.DisableCallouts(XUiC_GamepadCalloutWindow.CalloutType.Menu);
		this.xui.PlayerInventory.OnBackpackItemsChanged -= this.PlayerInventory_OnBackpackItemsChanged;
	}

	// Token: 0x06007663 RID: 30307 RVA: 0x002CB35C File Offset: 0x002C955C
	public override void Update(float _dt)
	{
		base.Update(_dt);
		this.xui.playerUI.entityPlayer.AimingGun = false;
		if (base.ViewComponent.IsVisible)
		{
			bool flag = !this.xui.DragAndDropWindow.CurrentStack.IsEmpty();
			if (flag != this.wasHoldingItem)
			{
				this.wasHoldingItem = flag;
				this.UpdateCallouts(flag);
			}
		}
		if (this.maxSlotCount != this.xui.playerUI.entityPlayer.CarryCapacity)
		{
			this.RefreshBackpackSlots();
		}
	}

	// Token: 0x06007664 RID: 30308 RVA: 0x002CB3E8 File Offset: 0x002C95E8
	[PublicizedFrom(EAccessModifier.Private)]
	public void UpdateCallouts(bool _holdingItem)
	{
		string text = string.Format(Localization.Get("igcoItemActions", false, null), InControlExtensions.GetBlankDPadSourceString());
		XUiC_GamepadCalloutWindow calloutWindow = this.xui.CalloutWindow;
		if (calloutWindow != null)
		{
			calloutWindow.ClearCallouts(XUiC_GamepadCalloutWindow.CalloutType.Menu);
			if (!_holdingItem)
			{
				calloutWindow.AddCallout(UIUtils.ButtonIcon.FaceButtonNorth, "igcoInspect", XUiC_GamepadCalloutWindow.CalloutType.Menu);
				calloutWindow.AddCallout(UIUtils.ButtonIcon.FaceButtonNorth, text, XUiC_GamepadCalloutWindow.CalloutType.Menu);
				calloutWindow.AddCallout(UIUtils.ButtonIcon.FaceButtonSouth, "igcoSelect", XUiC_GamepadCalloutWindow.CalloutType.Menu);
			}
			calloutWindow.AddCallout(UIUtils.ButtonIcon.FaceButtonEast, "igcoExit", XUiC_GamepadCalloutWindow.CalloutType.Menu);
		}
	}

	// Token: 0x06007665 RID: 30309 RVA: 0x002CB458 File Offset: 0x002C9658
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SetStacks(ItemStack[] stackList)
	{
		if (stackList == null)
		{
			return;
		}
		this.maxSlotCount = this.xui.playerUI.entityPlayer.CarryCapacity;
		this.BackpackSlots = this.xui.PlayerInventory.Backpack.SlotCount;
		if (this.BackpackSlots > this.itemControllers.Length)
		{
			Log.Warning(string.Format("[XUi] Current backpack size ({0}) exceeds backpack window's stack slot count ({1})", this.BackpackSlots, this.itemControllers.Length));
		}
		XUiC_ItemInfoWindow childByType = this.xui.GetChildByType<XUiC_ItemInfoWindow>();
		for (int i = 0; i < this.itemControllers.Length; i++)
		{
			XUiC_ItemStack xuiC_ItemStack = this.itemControllers[i];
			xuiC_ItemStack.SlotChangedEvent -= this.handleSlotChangedDelegate;
			xuiC_ItemStack.ItemStack = ((i < stackList.Length) ? stackList[i].Clone() : ItemStack.Empty);
			xuiC_ItemStack.SlotChangedEvent += this.handleSlotChangedDelegate;
			xuiC_ItemStack.SlotNumber = i;
			xuiC_ItemStack.InfoWindow = childByType;
			xuiC_ItemStack.StackLocation = this.StackLocation;
			xuiC_ItemStack.AttributeLock = i >= this.maxSlotCount;
		}
	}

	// Token: 0x06007666 RID: 30310 RVA: 0x002CB55B File Offset: 0x002C975B
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void dropItemToGrid(ItemStack _dropStack)
	{
		base.dropItemToGrid(_dropStack);
		if (this.xui.PlayerInventory.AddItemToBackpack(_dropStack))
		{
			_dropStack.count = 0;
		}
	}

	// Token: 0x040057C2 RID: 22466
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool wasHoldingItem;

	// Token: 0x040057C3 RID: 22467
	[PublicizedFrom(EAccessModifier.Private)]
	public int maxSlotCount;

	// Token: 0x040057C4 RID: 22468
	[PublicizedFrom(EAccessModifier.Private)]
	public int backpackSlots;
}
