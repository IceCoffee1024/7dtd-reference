using System;
using UnityEngine.Scripting;

// Token: 0x020010F9 RID: 4345
[Preserve]
public class XUiC_WorkstationToolGrid : XUiC_WorkstationGrid
{
	// Token: 0x140000E1 RID: 225
	// (add) Token: 0x06008A0B RID: 35339 RVA: 0x0034CC5C File Offset: 0x0034AE5C
	// (remove) Token: 0x06008A0C RID: 35340 RVA: 0x0034CC94 File Offset: 0x0034AE94
	public event XuiEvent_WorkstationItemsChanged OnWorkstationToolsChanged;

	// Token: 0x06008A0D RID: 35341 RVA: 0x0034CCCC File Offset: 0x0034AECC
	public override void Init()
	{
		base.Init();
		string[] array = this.requiredTools.Split(',', StringSplitOptions.None);
		for (int i = 0; i < this.itemControllers.Length; i++)
		{
			if (i < array.Length)
			{
				((XUiC_RequiredItemStack)this.itemControllers[i]).SetAllowedItemClassSingle(array[i]);
				((XUiC_RequiredItemStack)this.itemControllers[i]).RequiredItemOnly = this.requiredToolsOnly;
			}
			else
			{
				((XUiC_RequiredItemStack)this.itemControllers[i]).ClearAllowedItemClasses();
				((XUiC_RequiredItemStack)this.itemControllers[i]).RequiredItemOnly = false;
			}
		}
	}

	// Token: 0x06008A0E RID: 35342 RVA: 0x0034CD5C File Offset: 0x0034AF5C
	public override bool HasRequirement(Recipe recipe)
	{
		if (recipe == null)
		{
			return false;
		}
		if (recipe.craftingToolType == 0)
		{
			return true;
		}
		ItemStack[] slots = this.GetSlots();
		for (int i = 0; i < slots.Length; i++)
		{
			if (slots[i].itemValue.type == recipe.craftingToolType)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06008A0F RID: 35343 RVA: 0x0034CDA8 File Offset: 0x0034AFA8
	public void SetToolLocks(bool locked)
	{
		if (locked != this.isLocked)
		{
			this.isLocked = locked;
			for (int i = 0; i < this.itemControllers.Length; i++)
			{
				this.itemControllers[i].ToolLock = locked;
			}
		}
	}

	// Token: 0x06008A10 RID: 35344 RVA: 0x0034CDE6 File Offset: 0x0034AFE6
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateBackend(ItemStack[] stackList)
	{
		base.UpdateBackend(stackList);
		this.workstationData.SetToolStacks(stackList);
		this.windowGroup.Controller.SetAllChildrenDirty();
	}

	// Token: 0x06008A11 RID: 35345 RVA: 0x0034CE0C File Offset: 0x0034B00C
	public override bool ParseAttribute(string name, string value)
	{
		bool flag = base.ParseAttribute(name, value);
		if (!flag)
		{
			if (!(name == "required_tools"))
			{
				if (!(name == "required_tools_only"))
				{
					return false;
				}
				this.requiredToolsOnly = StringParsers.ParseBool(value, 0, -1, true);
			}
			else
			{
				this.requiredTools = value;
			}
			return true;
		}
		return flag;
	}

	// Token: 0x06008A12 RID: 35346 RVA: 0x0034CE60 File Offset: 0x0034B060
	public bool TryAddTool(ItemClass newItemClass, ItemStack newItemStack)
	{
		if (!this.requiredToolsOnly || this.isLocked)
		{
			return false;
		}
		XUiC_ItemStack[] itemControllers = this.itemControllers;
		for (int i = 0; i < itemControllers.Length; i++)
		{
			((XUiC_RequiredItemStack)itemControllers[i]).TryStack(newItemStack, -1);
			if (newItemStack.count == 0)
			{
				return true;
			}
		}
		return newItemStack.count == 0;
	}

	// Token: 0x06008A13 RID: 35347 RVA: 0x0034CEB7 File Offset: 0x0034B0B7
	public override void HandleSlotChangedEvent(int slotNumber, ItemStack stack)
	{
		base.HandleSlotChangedEvent(slotNumber, stack);
		if (this.OnWorkstationToolsChanged != null)
		{
			this.OnWorkstationToolsChanged();
		}
	}

	// Token: 0x06008A14 RID: 35348 RVA: 0x0034CED4 File Offset: 0x0034B0D4
	public override void OnOpen()
	{
		base.OnOpen();
		this.xui.CurrentWorkstationToolGrid = this;
	}

	// Token: 0x06008A15 RID: 35349 RVA: 0x0034CEE8 File Offset: 0x0034B0E8
	public override void OnClose()
	{
		base.OnClose();
		this.xui.CurrentWorkstationToolGrid = null;
	}

	// Token: 0x040066A4 RID: 26276
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isLocked;

	// Token: 0x040066A5 RID: 26277
	[PublicizedFrom(EAccessModifier.Private)]
	public string requiredTools = "";

	// Token: 0x040066A6 RID: 26278
	[PublicizedFrom(EAccessModifier.Private)]
	public bool requiredToolsOnly;
}
