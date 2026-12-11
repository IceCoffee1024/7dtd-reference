using System;
using UnityEngine.Scripting;

// Token: 0x02000F84 RID: 3972
[Preserve]
public class XUiC_ItemStackSlotGrid : XUiController
{
	// Token: 0x17000EDB RID: 3803
	// (get) Token: 0x06007CA8 RID: 31912 RVA: 0x002F4736 File Offset: 0x002F2936
	public ItemStackGrid Source
	{
		get
		{
			return this.source;
		}
	}

	// Token: 0x06007CA9 RID: 31913 RVA: 0x002F4740 File Offset: 0x002F2940
	public override void Init()
	{
		base.Init();
		this.itemControllers = base.GetChildrenByType<XUiC_ItemStackSlot>(null);
		for (int i = 0; i < this.itemControllers.Length; i++)
		{
			this.itemControllers[i].Bind(this, i);
		}
	}

	// Token: 0x06007CAA RID: 31914 RVA: 0x002F4784 File Offset: 0x002F2984
	public void SetSource(ItemStackGrid _source)
	{
		if (this.source != null)
		{
			this.source.SlotChanged -= this.OnSlotChanged;
		}
		this.source = _source;
		if (this.source == null)
		{
			return;
		}
		if (this.source.Length != this.itemControllers.Length)
		{
			Log.Error(string.Format("[{0}] Length mismatch: Source has {1} slots, expected {2}.", "XUiC_ItemStackSlotGrid", this.source.Length, this.itemControllers.Length));
			return;
		}
		this.source.SlotChanged += this.OnSlotChanged;
	}

	// Token: 0x06007CAB RID: 31915 RVA: 0x002F481E File Offset: 0x002F2A1E
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnSlotChanged(int _index)
	{
		this.itemControllers[_index].IsDirty = true;
	}

	// Token: 0x06007CAC RID: 31916 RVA: 0x002F4830 File Offset: 0x002F2A30
	public void OnCellSelected(int _index)
	{
		if (this.source == null)
		{
			return;
		}
		ItemStack currentStack = this.xui.DragAndDropWindow.CurrentStack;
		if (!currentStack.IsEmpty())
		{
			ItemStack itemStack = this.source[_index].Clone();
			this.source.SetItem(_index, currentStack.Clone());
			this.xui.DragAndDropWindow.SetCurrentStack(itemStack, true);
			return;
		}
		ItemStack itemStack2 = this.source[_index];
		if (itemStack2.IsEmpty())
		{
			return;
		}
		this.xui.DragAndDropWindow.SetCurrentStack(itemStack2.Clone(), true);
		this.source.SetItem(_index, ItemStack.Empty);
	}

	// Token: 0x06007CAD RID: 31917 RVA: 0x002F48D4 File Offset: 0x002F2AD4
	public void MoveToPreferred(int _index)
	{
		if (this.source == null || this.source.IsLocked(_index))
		{
			return;
		}
		ItemStack itemStack = this.source[_index].Clone();
		if (itemStack.IsEmpty())
		{
			return;
		}
		IInventory playerInventory = this.xui.PlayerInventory;
		playerInventory.TryStackItem(0, itemStack);
		if (itemStack.count > 0 && playerInventory.AddItem(itemStack))
		{
			itemStack = ItemStack.Empty;
		}
		this.source.SetItem(_index, (itemStack.count > 0) ? itemStack : ItemStack.Empty);
	}

	// Token: 0x06007CAE RID: 31918 RVA: 0x002F495D File Offset: 0x002F2B5D
	public override void OnClose()
	{
		base.OnClose();
		if (this.source != null)
		{
			this.source.SlotChanged -= this.OnSlotChanged;
		}
	}

	// Token: 0x06007CAF RID: 31919 RVA: 0x002F4984 File Offset: 0x002F2B84
	public XUiC_ItemStackSlot[] GetItemStackControllers()
	{
		return this.itemControllers;
	}

	// Token: 0x04005C4E RID: 23630
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_ItemStackSlot[] itemControllers;

	// Token: 0x04005C4F RID: 23631
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStackGrid source;
}
