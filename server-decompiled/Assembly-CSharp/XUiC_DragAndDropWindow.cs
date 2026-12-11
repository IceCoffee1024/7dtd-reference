using System;
using Audio;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000F47 RID: 3911
[Preserve]
public class XUiC_DragAndDropWindow : XUiController
{
	// Token: 0x17000E63 RID: 3683
	// (get) Token: 0x06007A23 RID: 31267 RVA: 0x002E4274 File Offset: 0x002E2474
	public EntityPlayerLocal entityPlayer
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUi xui = this.xui;
			if (xui == null)
			{
				return null;
			}
			LocalPlayerUI playerUI = xui.playerUI;
			if (playerUI == null)
			{
				return null;
			}
			return playerUI.entityPlayer;
		}
	}

	// Token: 0x06007A24 RID: 31268 RVA: 0x002E4292 File Offset: 0x002E2492
	[PublicizedFrom(EAccessModifier.Internal)]
	public void DropCurrentItem()
	{
		this.xui.PlayerInventory.DropItem(this.CurrentStack);
		this.SetCurrentStack(ItemStack.Empty, true);
	}

	// Token: 0x06007A25 RID: 31269 RVA: 0x002E42B8 File Offset: 0x002E24B8
	[PublicizedFrom(EAccessModifier.Internal)]
	public void DropCurrentItem(int _count)
	{
		if (_count < this.CurrentStack.count)
		{
			ItemStack currentStack = this.CurrentStack;
			currentStack.count = _count;
			this.grid.ChangeCount(0, -_count);
			this.xui.PlayerInventory.DropItem(currentStack);
			return;
		}
		this.DropCurrentItem();
	}

	// Token: 0x17000E64 RID: 3684
	// (get) Token: 0x06007A26 RID: 31270 RVA: 0x002E4308 File Offset: 0x002E2508
	public ItemStack CurrentStack
	{
		get
		{
			return this.grid[0].Clone();
		}
	}

	// Token: 0x06007A27 RID: 31271 RVA: 0x002E431B File Offset: 0x002E251B
	public bool IsEmpty()
	{
		return this.grid[0].IsEmpty();
	}

	// Token: 0x06007A28 RID: 31272 RVA: 0x002E432E File Offset: 0x002E252E
	public void SetCurrentStack(ItemStack stack, bool playPickupSound = true)
	{
		this.lastItemStack = this.CurrentStack;
		this.grid.SetItem(0, stack);
		if (!this.IsEmpty() && playPickupSound)
		{
			this.ItemStackControl.PlayPickupSound(null);
		}
	}

	// Token: 0x06007A29 RID: 31273 RVA: 0x002E4362 File Offset: 0x002E2562
	[PublicizedFrom(EAccessModifier.Private)]
	public void onStackChanged(int _index)
	{
		this.ItemStackControl.ItemStack = this.CurrentStack;
		if (this.entityPlayer != null)
		{
			this.entityPlayer.DragAndDropItem = this.CurrentStack;
			base.RefreshBindings();
		}
	}

	// Token: 0x17000E65 RID: 3685
	// (get) Token: 0x06007A2A RID: 31274 RVA: 0x002E439A File Offset: 0x002E259A
	public ItemStack LastStack
	{
		get
		{
			return this.lastItemStack;
		}
	}

	// Token: 0x06007A2B RID: 31275 RVA: 0x002E43A4 File Offset: 0x002E25A4
	public override void Init()
	{
		base.Init();
		this.ItemStackControl = base.GetChildByType<XUiC_ItemStack>();
		this.ItemStackControl.IsDragAndDrop = true;
		this.ItemStackControl.ItemStack = ItemStack.Empty;
		this.grid.SlotChanged += this.onStackChanged;
		this.xui.DragAndDropWindow = this;
	}

	// Token: 0x06007A2C RID: 31276 RVA: 0x002E4402 File Offset: 0x002E2602
	public override void Cleanup()
	{
		base.Cleanup();
		this.grid.SlotChanged -= this.onStackChanged;
		this.xui.DragAndDropWindow = null;
	}

	// Token: 0x06007A2D RID: 31277 RVA: 0x002E4430 File Offset: 0x002E2630
	public override void Update(float _dt)
	{
		if (!this.InMenu)
		{
			this.PlaceItemBackInInventory();
		}
		if (!this.IsEmpty())
		{
			base.ViewComponent.Position = this.xui.GetMouseXUiPosition() + this.PositionOffset;
		}
		base.RefreshBindings();
		base.Update(_dt);
	}

	// Token: 0x06007A2E RID: 31278 RVA: 0x002E4484 File Offset: 0x002E2684
	public override void OnOpen()
	{
		base.OnOpen();
		if (this.entityPlayer != null)
		{
			ItemStack dragAndDropItem = this.entityPlayer.DragAndDropItem;
			if (dragAndDropItem != null && !dragAndDropItem.IsEmpty())
			{
				this.SetCurrentStack(this.entityPlayer.DragAndDropItem, true);
				this.PlaceItemBackInInventory();
			}
		}
	}

	// Token: 0x06007A2F RID: 31279 RVA: 0x002E44D6 File Offset: 0x002E26D6
	public override void OnClose()
	{
		base.OnClose();
		this.PlaceItemBackInInventory();
	}

	// Token: 0x06007A30 RID: 31280 RVA: 0x002E44E4 File Offset: 0x002E26E4
	public void PlaceItemBackInInventory()
	{
		if (!this.IsEmpty())
		{
			if (this.xui.PlayerInventory.AddItem(this.CurrentStack))
			{
				Manager.PlayXUiSound(this.placeSound, 0.75f);
				this.SetCurrentStack(ItemStack.Empty, true);
				return;
			}
			this.xui.PlayerInventory.DropItem(this.CurrentStack);
			this.SetCurrentStack(ItemStack.Empty, true);
		}
	}

	// Token: 0x06007A31 RID: 31281 RVA: 0x002E4550 File Offset: 0x002E2750
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		if (_bindingName == "hasItemStack")
		{
			_value = (!this.IsEmpty()).ToString();
			return true;
		}
		return base.GetBindingValueInternal(ref _value, _bindingName);
	}

	// Token: 0x06007A32 RID: 31282 RVA: 0x002E4588 File Offset: 0x002E2788
	public override bool ParseAttribute(string _name, string _value)
	{
		if (_name == "position_offset")
		{
			this.PositionOffset = StringParsers.ParseVector2i(_value, ',');
			return true;
		}
		if (!(_name == "place_sound"))
		{
			return base.ParseAttribute(_name, _value);
		}
		this.xui.LoadData<AudioClip>(_value, delegate(AudioClip _o)
		{
			this.placeSound = _o;
		});
		return true;
	}

	// Token: 0x04005A7F RID: 23167
	public XUiC_ItemStack ItemStackControl;

	// Token: 0x04005A80 RID: 23168
	[PublicizedFrom(EAccessModifier.Private)]
	public AudioClip placeSound;

	// Token: 0x04005A81 RID: 23169
	public Vector2i PositionOffset = new Vector2i(0, 0);

	// Token: 0x04005A82 RID: 23170
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly ItemStackGrid grid = ItemStackGrid.Create(new Vector2i(1, 1), XUiC_ItemStack.StackLocationTypes.None, false, false, null);

	// Token: 0x04005A83 RID: 23171
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack lastItemStack = new ItemStack(new ItemValue(0, false), 0);

	// Token: 0x04005A84 RID: 23172
	public bool InMenu;

	// Token: 0x04005A85 RID: 23173
	public XUiC_ItemStack.StackLocationTypes PickUpType;
}
