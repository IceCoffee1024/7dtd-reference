using System;
using UnityEngine.Scripting;

// Token: 0x02000F9D RID: 3997
[Preserve]
public class XUiC_LootContainer : XUiC_ItemStackGrid, ITileEntityChangedListener
{
	// Token: 0x17000EE0 RID: 3808
	// (get) Token: 0x06007D99 RID: 32153 RVA: 0x002FACD5 File Offset: 0x002F8ED5
	// (set) Token: 0x06007D9A RID: 32154 RVA: 0x002FACDD File Offset: 0x002F8EDD
	public Vector2i GridCellSize
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x06007D9B RID: 32155 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateBackend(ItemStack[] _stackList)
	{
	}

	// Token: 0x06007D9C RID: 32156 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SetStacks(ItemStack[] _stackList)
	{
	}

	// Token: 0x06007D9D RID: 32157 RVA: 0x002FACE8 File Offset: 0x002F8EE8
	public void SetSlots(TEFeatureStorage _lootContainer)
	{
		this.localTileEntity = _lootContainer;
		XUiC_ItemInfoWindow childByType = this.xui.GetChildByType<XUiC_ItemInfoWindow>();
		this.grid.Columns = _lootContainer.ItemGrid.ContainerSize.x;
		this.grid.Rows = _lootContainer.ItemGrid.ContainerSize.y;
		int length = this.localTileEntity.ItemGrid.Length;
		for (int i = 0; i < this.itemControllers.Length; i++)
		{
			XUiC_ItemStack xuiC_ItemStack = this.itemControllers[i];
			xuiC_ItemStack.InfoWindow = childByType;
			xuiC_ItemStack.SlotNumber = i;
			xuiC_ItemStack.SlotChangedEvent -= this.HandleLootSlotChangedEvent;
			xuiC_ItemStack.InfoWindow = childByType;
			xuiC_ItemStack.StackLocation = XUiC_ItemStack.StackLocationTypes.LootContainer;
			if (i < length)
			{
				xuiC_ItemStack.ForceSetItemStack(this.localTileEntity.ItemGrid[i].Clone());
				xuiC_ItemStack.SlotChangedEvent += this.HandleLootSlotChangedEvent;
			}
			else
			{
				xuiC_ItemStack.ItemStack = ItemStack.Empty;
			}
		}
		this.windowGroup.Controller.SetAllChildrenDirty();
	}

	// Token: 0x06007D9E RID: 32158 RVA: 0x002FADEB File Offset: 0x002F8FEB
	public override void Init()
	{
		base.Init();
		this.GridCellSize = new Vector2i(this.grid.CellWidth, this.grid.CellHeight);
	}

	// Token: 0x06007D9F RID: 32159 RVA: 0x002FAE14 File Offset: 0x002F9014
	public void HandleLootSlotChangedEvent(int _slotNumber, ItemStack _stack)
	{
		this.localTileEntity.UpdateSlot(_slotNumber, _stack);
		this.localTileEntity.SetModified();
		base.updateSearch();
	}

	// Token: 0x06007DA0 RID: 32160 RVA: 0x002FAE34 File Offset: 0x002F9034
	public void OnTileEntityChanged(ITileEntity _te)
	{
		ItemStackGrid itemGrid = this.localTileEntity.ItemGrid;
		for (int i = 0; i < itemGrid.Length; i++)
		{
			XUiC_ItemStack xuiC_ItemStack = this.itemControllers[i];
			xuiC_ItemStack.SlotChangedEvent -= this.HandleLootSlotChangedEvent;
			xuiC_ItemStack.ItemStack = itemGrid[i];
			xuiC_ItemStack.SlotChangedEvent += this.HandleLootSlotChangedEvent;
		}
		base.updateSearch();
	}

	// Token: 0x06007DA1 RID: 32161 RVA: 0x002FAE9C File Offset: 0x002F909C
	public override void OnOpen()
	{
		base.OnOpen();
		if (!this.localTileEntity.listeners.Contains(this))
		{
			this.localTileEntity.listeners.Add(this);
		}
		this.xui.LootContainer = this.localTileEntity;
		this.localTileEntity.Destroyed += this.LocalTileEntity_Destroyed;
	}

	// Token: 0x06007DA2 RID: 32162 RVA: 0x002FAEFC File Offset: 0x002F90FC
	[PublicizedFrom(EAccessModifier.Private)]
	public void LocalTileEntity_Destroyed(ITileEntity _te)
	{
		if (GameManager.Instance != null)
		{
			if (_te == this.localTileEntity)
			{
				this.xui.playerUI.windowManager.Close(XUiC_LootWindowGroup.ID);
				return;
			}
			_te.Destroyed -= this.LocalTileEntity_Destroyed;
		}
	}

	// Token: 0x06007DA3 RID: 32163 RVA: 0x002FAF4C File Offset: 0x002F914C
	public override void OnClose()
	{
		base.OnClose();
		this.xui.LootContainer = null;
		if (this.localTileEntity != null)
		{
			this.localTileEntity.Destroyed -= this.LocalTileEntity_Destroyed;
			if (this.localTileEntity.listeners.Contains(this))
			{
				this.localTileEntity.listeners.Remove(this);
			}
			QuestEventManager.Current.ClosedContainer(this.localTileEntity.ToWorldPos(), this.localTileEntity);
			this.localTileEntity = null;
		}
	}

	// Token: 0x06007DA4 RID: 32164 RVA: 0x002FAFD1 File Offset: 0x002F91D1
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void dropItemToGrid(ItemStack _dropStack)
	{
		base.dropItemToGrid(_dropStack);
		if (XUiM_LootContainer.AddItem(_dropStack, this.xui))
		{
			_dropStack.count = 0;
		}
	}

	// Token: 0x04005D25 RID: 23845
	[PublicizedFrom(EAccessModifier.Private)]
	public TEFeatureStorage localTileEntity;

	// Token: 0x04005D26 RID: 23846
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_Grid grid;
}
