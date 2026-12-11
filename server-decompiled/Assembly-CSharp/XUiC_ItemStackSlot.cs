using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000F83 RID: 3971
[Preserve]
public class XUiC_ItemStackSlot : XUiC_SelectableEntry, IItemStackController
{
	// Token: 0x17000EB8 RID: 3768
	// (get) Token: 0x06007C6F RID: 31855 RVA: 0x002F3F1B File Offset: 0x002F211B
	public XUiC_ItemStackSlotGrid Grid
	{
		get
		{
			return this.grid;
		}
	}

	// Token: 0x17000EB9 RID: 3769
	// (get) Token: 0x06007C70 RID: 31856 RVA: 0x002F3F23 File Offset: 0x002F2123
	public ItemStackGrid Source
	{
		get
		{
			return this.grid.Source;
		}
	}

	// Token: 0x17000EBA RID: 3770
	// (get) Token: 0x06007C71 RID: 31857 RVA: 0x002F3F30 File Offset: 0x002F2130
	// (set) Token: 0x06007C72 RID: 31858 RVA: 0x002F3F38 File Offset: 0x002F2138
	public int Index
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000EBB RID: 3771
	// (get) Token: 0x06007C73 RID: 31859 RVA: 0x002F3F41 File Offset: 0x002F2141
	// (set) Token: 0x06007C74 RID: 31860 RVA: 0x002F3F49 File Offset: 0x002F2149
	public bool PrefixId
	{
		get; [PublicizedFrom(EAccessModifier.Protected)]
		set;
	}

	// Token: 0x17000EBC RID: 3772
	// (get) Token: 0x06007C75 RID: 31861 RVA: 0x002F3F52 File Offset: 0x002F2152
	public ItemStack ItemStack
	{
		get
		{
			if (this.Source == null)
			{
				return ItemStack.Empty;
			}
			return this.Source[this.Index];
		}
	}

	// Token: 0x17000EBD RID: 3773
	// (get) Token: 0x06007C76 RID: 31862 RVA: 0x002F3F73 File Offset: 0x002F2173
	// (set) Token: 0x06007C77 RID: 31863 RVA: 0x002F3F7B File Offset: 0x002F217B
	public ItemStack IItemStackController.ItemStack
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.ItemStack;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			ItemStackGrid source = this.Source;
			if (source == null)
			{
				return;
			}
			source.SetItem(this.Index, value);
		}
	}

	// Token: 0x17000EBE RID: 3774
	// (get) Token: 0x06007C78 RID: 31864 RVA: 0x002F3F94 File Offset: 0x002F2194
	public int SlotNumber
	{
		get
		{
			return this.Index;
		}
	}

	// Token: 0x17000EBF RID: 3775
	// (get) Token: 0x06007C79 RID: 31865 RVA: 0x002F3F9C File Offset: 0x002F219C
	public XUiC_ItemStack.StackLocationTypes StackLocation
	{
		get
		{
			if (this.Source == null)
			{
				return XUiC_ItemStack.StackLocationTypes.None;
			}
			return this.Source.StackLocation;
		}
	}

	// Token: 0x17000EC0 RID: 3776
	// (get) Token: 0x06007C7A RID: 31866 RVA: 0x002F3FB3 File Offset: 0x002F21B3
	// (set) Token: 0x06007C7B RID: 31867 RVA: 0x002F3FBB File Offset: 0x002F21BB
	public XUiC_ItemInfoWindow InfoWindow { get; set; }

	// Token: 0x17000EC1 RID: 3777
	// (get) Token: 0x06007C7C RID: 31868 RVA: 0x002F05A9 File Offset: 0x002EE7A9
	public XUi IItemStackController.xui
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.xui;
		}
	}

	// Token: 0x17000EC2 RID: 3778
	// (get) Token: 0x06007C7D RID: 31869 RVA: 0x0012BD11 File Offset: 0x00129F11
	public XUiController IItemStackController.Controller
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this;
		}
	}

	// Token: 0x06007C7E RID: 31870 RVA: 0x0008ACDD File Offset: 0x00088EDD
	public void ForceRefreshItemStack()
	{
		this.IsDirty = true;
	}

	// Token: 0x06007C7F RID: 31871 RVA: 0x002F3FC4 File Offset: 0x002F21C4
	public void HandleMoveToPreferredLocation()
	{
		XUiC_ItemStackSlotGrid xuiC_ItemStackSlotGrid = this.grid;
		if (xuiC_ItemStackSlotGrid == null)
		{
			return;
		}
		xuiC_ItemStackSlotGrid.MoveToPreferred(this.Index);
	}

	// Token: 0x06007C80 RID: 31872 RVA: 0x002F3FDC File Offset: 0x002F21DC
	public void Bind(XUiC_ItemStackSlotGrid _grid, int _index)
	{
		this.grid = _grid;
		this.Index = _index;
		this.IsDirty = true;
	}

	// Token: 0x17000EC3 RID: 3779
	// (get) Token: 0x06007C81 RID: 31873 RVA: 0x002F3FF3 File Offset: 0x002F21F3
	[XuiXmlBinding("itemicon")]
	public string ItemIcon
	{
		get
		{
			return this.itemIcon(this.ItemStack);
		}
	}

	// Token: 0x17000EC4 RID: 3780
	// (get) Token: 0x06007C82 RID: 31874 RVA: 0x002F4001 File Offset: 0x002F2201
	[XuiXmlBinding("iconcolor")]
	public Color IconColor
	{
		get
		{
			return this.iconColor(this.ItemStack);
		}
	}

	// Token: 0x17000EC5 RID: 3781
	// (get) Token: 0x06007C83 RID: 31875 RVA: 0x002F400F File Offset: 0x002F220F
	[XuiXmlBinding("showicon")]
	public bool ShowIcon
	{
		get
		{
			return this.itemIcon(this.ItemStack) != "";
		}
	}

	// Token: 0x17000EC6 RID: 3782
	// (get) Token: 0x06007C84 RID: 31876 RVA: 0x002F4027 File Offset: 0x002F2227
	[XuiXmlBinding("tooltip")]
	public string Tooltip
	{
		get
		{
			return this.itemName(this.ItemStack, this.PrefixId);
		}
	}

	// Token: 0x17000EC7 RID: 3783
	// (get) Token: 0x06007C85 RID: 31877 RVA: 0x002F403B File Offset: 0x002F223B
	[XuiXmlBinding("itemcount")]
	public string ItemCount
	{
		get
		{
			return this.itemCount(this.ItemStack, this.showDurability(this.ItemStack));
		}
	}

	// Token: 0x17000EC8 RID: 3784
	// (get) Token: 0x06007C86 RID: 31878 RVA: 0x002F4055 File Offset: 0x002F2255
	[XuiXmlBinding("hasdurability")]
	public bool HasDurability
	{
		get
		{
			return this.showDurability(this.ItemStack);
		}
	}

	// Token: 0x17000EC9 RID: 3785
	// (get) Token: 0x06007C87 RID: 31879 RVA: 0x002F4063 File Offset: 0x002F2263
	[XuiXmlBinding("haspermadurability")]
	public bool HasPermaDurability
	{
		get
		{
			return this.hasPermaDurability(this.ItemStack, this.showDurability(this.ItemStack));
		}
	}

	// Token: 0x17000ECA RID: 3786
	// (get) Token: 0x06007C88 RID: 31880 RVA: 0x002F407D File Offset: 0x002F227D
	[XuiXmlBinding("durabilitycolor")]
	public Color DurabilityColor
	{
		get
		{
			return this.durabilityColor(this.ItemStack);
		}
	}

	// Token: 0x17000ECB RID: 3787
	// (get) Token: 0x06007C89 RID: 31881 RVA: 0x002F408B File Offset: 0x002F228B
	[XuiXmlBinding("durabilityfill")]
	public float DurabilityFill
	{
		get
		{
			return this.durabilityFill(this.ItemStack);
		}
	}

	// Token: 0x17000ECC RID: 3788
	// (get) Token: 0x06007C8A RID: 31882 RVA: 0x002F4099 File Offset: 0x002F2299
	[XuiXmlBinding("removeddurabilityfill")]
	public float RemovedDurabilityFill
	{
		get
		{
			return this.removedDurabilityFill(this.ItemStack);
		}
	}

	// Token: 0x17000ECD RID: 3789
	// (get) Token: 0x06007C8B RID: 31883 RVA: 0x002F40A7 File Offset: 0x002F22A7
	[XuiXmlBinding("itemtypeicon")]
	public string ItemTypeIcon
	{
		get
		{
			return this.itemTypeIcon(this.ItemStack, this.xui.playerUI.entityPlayer);
		}
	}

	// Token: 0x17000ECE RID: 3790
	// (get) Token: 0x06007C8C RID: 31884 RVA: 0x002F40C5 File Offset: 0x002F22C5
	[XuiXmlBinding("hasitemtypeicon")]
	public bool HasItemTypeIcon
	{
		get
		{
			return this.hasItemTypeIcon(this.ItemStack);
		}
	}

	// Token: 0x17000ECF RID: 3791
	// (get) Token: 0x06007C8D RID: 31885 RVA: 0x002F40D3 File Offset: 0x002F22D3
	[XuiXmlBinding("itemtypeicontint")]
	public Color ItemTypeIconTint
	{
		get
		{
			return XUiBindingHelper.GetItemTypeIconTintColor(this.xui, this.ItemStack);
		}
	}

	// Token: 0x17000ED0 RID: 3792
	// (get) Token: 0x06007C8E RID: 31886 RVA: 0x002F40EB File Offset: 0x002F22EB
	[XuiXmlBinding("userlockedslot")]
	public bool UserLockedSlot
	{
		get
		{
			return this.Source != null && this.Source.IsLocked(this.Index);
		}
	}

	// Token: 0x17000ED1 RID: 3793
	// (get) Token: 0x06007C8F RID: 31887 RVA: 0x00010C96 File Offset: 0x0000EE96
	[XuiXmlBinding("isfavorite")]
	public bool IsFavorite
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000ED2 RID: 3794
	// (get) Token: 0x06007C90 RID: 31888 RVA: 0x00010C96 File Offset: 0x0000EE96
	[XuiXmlBinding("isQuickSwap")]
	public bool IsQuickSwap
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000ED3 RID: 3795
	// (get) Token: 0x06007C91 RID: 31889 RVA: 0x00010C96 File Offset: 0x0000EE96
	[XuiXmlBinding("islocked")]
	public bool IsLocked
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000ED4 RID: 3796
	// (get) Token: 0x06007C92 RID: 31890 RVA: 0x00010C96 File Offset: 0x0000EE96
	[XuiXmlBinding("ishovered")]
	public bool IsHovered
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000ED5 RID: 3797
	// (get) Token: 0x06007C93 RID: 31891 RVA: 0x002F4108 File Offset: 0x002F2308
	[XuiXmlBinding("selectionbordercolor")]
	public Color SelectionBorderColor
	{
		get
		{
			return this.borderColor();
		}
	}

	// Token: 0x17000ED6 RID: 3798
	// (get) Token: 0x06007C94 RID: 31892 RVA: 0x002F4115 File Offset: 0x002F2315
	[XuiXmlBinding("backgroundcolor")]
	public Color BackgroundColor
	{
		get
		{
			return this.backgroundColor;
		}
	}

	// Token: 0x17000ED7 RID: 3799
	// (get) Token: 0x06007C95 RID: 31893 RVA: 0x00032197 File Offset: 0x00030397
	[XuiXmlBinding("locktypeicon")]
	public string LockTypeIcon
	{
		get
		{
			return "";
		}
	}

	// Token: 0x17000ED8 RID: 3800
	// (get) Token: 0x06007C96 RID: 31894 RVA: 0x00010C96 File Offset: 0x0000EE96
	[XuiXmlBinding("isassemblelocked")]
	public bool IsAssembleLocked
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000ED9 RID: 3801
	// (get) Token: 0x06007C97 RID: 31895 RVA: 0x00032197 File Offset: 0x00030397
	[XuiXmlBinding("stacklockicon")]
	public string StackLockIcon
	{
		get
		{
			return "";
		}
	}

	// Token: 0x17000EDA RID: 3802
	// (get) Token: 0x06007C98 RID: 31896 RVA: 0x000BDC8F File Offset: 0x000BBE8F
	[XuiXmlBinding("stacklockcolor")]
	public Color StackLockColor
	{
		get
		{
			return Color.white;
		}
	}

	// Token: 0x06007C99 RID: 31897 RVA: 0x002F4122 File Offset: 0x002F2322
	[PublicizedFrom(EAccessModifier.Private)]
	public Color32 borderColor()
	{
		if (base.IsSelected)
		{
			return this.selectColor;
		}
		if (this.isOver)
		{
			return this.highlightColor;
		}
		return this.backgroundColor;
	}

	// Token: 0x06007C9A RID: 31898 RVA: 0x002F4148 File Offset: 0x002F2348
	[PublicizedFrom(EAccessModifier.Private)]
	public string itemIcon(ItemStack _stack)
	{
		if (_stack.IsEmpty())
		{
			return "";
		}
		ItemClass itemClassOrMissing = _stack.itemValue.ItemClassOrMissing;
		ItemClassBlock itemClassBlock = itemClassOrMissing as ItemClassBlock;
		Block block = ((itemClassBlock != null) ? itemClassBlock.GetBlock() : null);
		if (block == null)
		{
			return _stack.itemValue.GetPropertyOverride(ItemClass.PropCustomIcon, itemClassOrMissing.GetIconName());
		}
		if (!block.SelectAlternates)
		{
			return _stack.itemValue.GetPropertyOverride(ItemClass.PropCustomIcon, itemClassOrMissing.GetIconName());
		}
		return block.GetAltBlockValue(_stack.itemValue.Meta).Block.GetIconName();
	}

	// Token: 0x06007C9B RID: 31899 RVA: 0x002F41DC File Offset: 0x002F23DC
	[PublicizedFrom(EAccessModifier.Private)]
	public Color iconColor(ItemStack _stack)
	{
		ItemValue itemValue = _stack.itemValue;
		ItemClass itemClass = ((itemValue != null) ? itemValue.ItemClassOrMissing : null);
		if (itemClass == null)
		{
			return new Color(1f, 1f, 1f, 0f);
		}
		return itemClass.GetIconTint(_stack.itemValue);
	}

	// Token: 0x06007C9C RID: 31900 RVA: 0x002F4228 File Offset: 0x002F2428
	[PublicizedFrom(EAccessModifier.Private)]
	public string itemName(ItemStack _stack, bool _prefixId)
	{
		if (_stack.IsEmpty())
		{
			return "";
		}
		ItemClass itemClassOrMissing = _stack.itemValue.ItemClassOrMissing;
		string text = itemClassOrMissing.GetLocalizedItemName();
		if (itemClassOrMissing.IsBlock())
		{
			text = Block.list[_stack.itemValue.type].GetLocalizedBlockName(_stack.itemValue);
		}
		if (!_prefixId)
		{
			return text;
		}
		int itemOrBlockId = _stack.itemValue.GetItemOrBlockId();
		return string.Format("{0}\n({1}) {2}", text, itemOrBlockId, itemClassOrMissing.Name);
	}

	// Token: 0x06007C9D RID: 31901 RVA: 0x002F42A4 File Offset: 0x002F24A4
	[PublicizedFrom(EAccessModifier.Private)]
	public bool showDurability(ItemStack _stack)
	{
		bool? flag;
		if (_stack == null)
		{
			flag = null;
		}
		else
		{
			ItemValue itemValue = _stack.itemValue;
			if (itemValue == null)
			{
				flag = null;
			}
			else
			{
				ItemClass itemClass = itemValue.ItemClass;
				flag = ((itemClass != null) ? new bool?(itemClass.ShowQualityBar) : null);
			}
		}
		bool? flag2 = flag;
		return flag2.GetValueOrDefault();
	}

	// Token: 0x06007C9E RID: 31902 RVA: 0x002F42FC File Offset: 0x002F24FC
	[PublicizedFrom(EAccessModifier.Private)]
	public string itemCount(ItemStack _stack, bool _showDurability)
	{
		if (_stack.IsEmpty())
		{
			return "";
		}
		if (_showDurability)
		{
			if (_stack.itemValue.Quality > 0)
			{
				return this.itemcountFormatter.Format((int)_stack.itemValue.Quality);
			}
			if (!_stack.itemValue.IsMod)
			{
				return "";
			}
			return "*";
		}
		else
		{
			if (_stack.itemValue.ItemClassOrMissing.MaxCount != 1)
			{
				return this.itemcountFormatter.Format(_stack.count);
			}
			return "";
		}
	}

	// Token: 0x06007C9F RID: 31903 RVA: 0x002F4382 File Offset: 0x002F2582
	[PublicizedFrom(EAccessModifier.Private)]
	public bool hasPermaDurability(ItemStack _stack, bool _showDurability)
	{
		return _showDurability && ((_stack != null) ? _stack.itemValue : null) != null && EntityPlayerLocal.PermaDegrationOn && _stack.itemValue.MaxDurabilityModifier < 1f;
	}

	// Token: 0x06007CA0 RID: 31904 RVA: 0x002F43B0 File Offset: 0x002F25B0
	[PublicizedFrom(EAccessModifier.Private)]
	public Color durabilityColor(ItemStack _stack)
	{
		return QualityInfo.GetQualityColor((int)((_stack != null) ? _stack.itemValue.Quality : 0));
	}

	// Token: 0x06007CA1 RID: 31905 RVA: 0x002F43C8 File Offset: 0x002F25C8
	[PublicizedFrom(EAccessModifier.Private)]
	public float durabilityFill(ItemStack _stack)
	{
		if (((_stack != null) ? _stack.itemValue : null) != null)
		{
			return ((_stack.itemValue.MaxUseTimes == 0) ? 1f : ((float)_stack.itemValue.MaxUseTimes - _stack.itemValue.UseTimes)) / (float)_stack.itemValue.MaxUseTimesUI;
		}
		return 0f;
	}

	// Token: 0x06007CA2 RID: 31906 RVA: 0x002F4422 File Offset: 0x002F2622
	[PublicizedFrom(EAccessModifier.Private)]
	public float removedDurabilityFill(ItemStack _stack)
	{
		if (((_stack != null) ? _stack.itemValue : null) == null)
		{
			return 1f;
		}
		return _stack.itemValue.MaxDurabilityModifier;
	}

	// Token: 0x06007CA3 RID: 31907 RVA: 0x002F4444 File Offset: 0x002F2644
	[PublicizedFrom(EAccessModifier.Private)]
	public string itemTypeIcon(ItemStack _stack, EntityPlayerLocal _player)
	{
		if (_stack.IsEmpty())
		{
			return "";
		}
		ItemClass itemClassOrMissing = _stack.itemValue.ItemClassOrMissing;
		if (itemClassOrMissing == null)
		{
			return "";
		}
		if (itemClassOrMissing.IsBlock() && _stack.itemValue.TextureFullArray.IsDefault)
		{
			return Block.list[_stack.itemValue.type].ItemTypeIcon;
		}
		if (itemClassOrMissing.AltItemTypeIcon != null && itemClassOrMissing.Unlocks != "" && XUiM_ItemStack.CheckKnown(_player, itemClassOrMissing, _stack.itemValue))
		{
			return itemClassOrMissing.AltItemTypeIcon;
		}
		return itemClassOrMissing.ItemTypeIcon;
	}

	// Token: 0x06007CA4 RID: 31908 RVA: 0x002F44E0 File Offset: 0x002F26E0
	[PublicizedFrom(EAccessModifier.Private)]
	public bool hasItemTypeIcon(ItemStack _stack)
	{
		if (_stack.IsEmpty())
		{
			return false;
		}
		ItemClass itemClassOrMissing = _stack.itemValue.ItemClassOrMissing;
		if (itemClassOrMissing == null)
		{
			return false;
		}
		if (!itemClassOrMissing.IsBlock())
		{
			return itemClassOrMissing.ItemTypeIcon != "";
		}
		return Block.list[_stack.itemValue.type].ItemTypeIcon != "";
	}

	// Token: 0x06007CA5 RID: 31909 RVA: 0x002F4541 File Offset: 0x002F2741
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnHovered(bool _isOver)
	{
		this.isOver = _isOver;
		this.IsDirty = true;
		base.OnHovered(_isOver);
	}

	// Token: 0x06007CA6 RID: 31910 RVA: 0x002F4558 File Offset: 0x002F2758
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (base.WindowGroup.isShowing && this.isOver && base.ViewComponent.UiTransformIsHovered && base.ViewComponent.EventOnPress)
		{
			CursorControllerAbs cursorController = this.xui.playerUI.CursorController;
			if (InputUtils.ShiftKeyPressed)
			{
				if (cursorController.GetMouseButtonUp(UICamera.MouseButton.LeftButton))
				{
					this.grid.MoveToPreferred(this.Index);
				}
				this.lastClicked = false;
				base.handleDirtyUpdateDefault();
				return;
			}
			ItemStack currentStack = this.xui.DragAndDropWindow.CurrentStack;
			if (cursorController.GetMouseButton(UICamera.MouseButton.LeftButton))
			{
				Vector3 vector = cursorController.GetScreenPosition();
				if (currentStack.IsEmpty() && !this.ItemStack.IsEmpty())
				{
					if (!this.lastClicked)
					{
						this.startMousePos = vector;
					}
					else if ((vector - this.startMousePos).magnitude > 4f)
					{
						this.grid.OnCellSelected(this.Index);
					}
				}
				if (cursorController.GetMouseButtonDown(UICamera.MouseButton.LeftButton))
				{
					this.lastClicked = true;
				}
			}
			else if (cursorController.GetMouseButtonUp(UICamera.MouseButton.LeftButton))
			{
				if (!currentStack.IsEmpty() && this.lastClicked)
				{
					this.grid.OnCellSelected(this.Index);
				}
				this.lastClicked = false;
				base.IsSelected = false;
			}
			else
			{
				this.lastClicked = false;
			}
		}
		else
		{
			this.lastClicked = false;
		}
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x04005C42 RID: 23618
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_ItemStackSlotGrid grid;

	// Token: 0x04005C46 RID: 23622
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatterInt itemcountFormatter = new CachedStringFormatterInt();

	// Token: 0x04005C47 RID: 23623
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Color32 selectColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	// Token: 0x04005C48 RID: 23624
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Color32 highlightColor = new Color32(222, 206, 163, byte.MaxValue);

	// Token: 0x04005C49 RID: 23625
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Color32 backgroundColor = new Color32(96, 96, 96, byte.MaxValue);

	// Token: 0x04005C4A RID: 23626
	[PublicizedFrom(EAccessModifier.Private)]
	public const int PickupSnapDistance = 4;

	// Token: 0x04005C4B RID: 23627
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isOver;

	// Token: 0x04005C4C RID: 23628
	[PublicizedFrom(EAccessModifier.Private)]
	public bool lastClicked;

	// Token: 0x04005C4D RID: 23629
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 startMousePos;
}
