using System;
using UnityEngine.Scripting;

// Token: 0x02000FC3 RID: 4035
[Preserve]
public class XUiC_PartList : XUiC_ItemStackGrid
{
	// Token: 0x06007EE3 RID: 32483 RVA: 0x003045B4 File Offset: 0x003027B4
	public override void Init()
	{
		base.Init();
		foreach (XUiC_ItemStack xuiC_ItemStack in this.itemControllers)
		{
			xuiC_ItemStack.ViewComponent.IsNavigatable = false;
			xuiC_ItemStack.StackLocation = XUiC_ItemStack.StackLocationTypes.Part;
		}
	}

	// Token: 0x06007EE4 RID: 32484 RVA: 0x0001FF22 File Offset: 0x0001E122
	public override ItemStack[] GetSlots()
	{
		return null;
	}

	// Token: 0x06007EE5 RID: 32485 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateBackend(ItemStack[] stackList)
	{
	}

	// Token: 0x06007EE6 RID: 32486 RVA: 0x003045F4 File Offset: 0x003027F4
	public void SetPart(ItemValue part, int index)
	{
		XUiC_ItemStack xuiC_ItemStack = this.itemControllers[index];
		if (part != null && !part.IsEmpty())
		{
			ItemStack itemStack = new ItemStack(part.Clone(), 1);
			xuiC_ItemStack.ItemStack = itemStack;
			xuiC_ItemStack.GreyedOut = false;
		}
		else
		{
			xuiC_ItemStack.ItemStack = ItemStack.Empty;
			xuiC_ItemStack.GreyedOut = false;
		}
		this.itemControllers[index].ViewComponent.EventOnPress = false;
		this.itemControllers[index].ViewComponent.EventOnHover = false;
	}

	// Token: 0x06007EE7 RID: 32487 RVA: 0x0030466C File Offset: 0x0030286C
	public void SetAmmoSlot(ItemValue ammo, int count)
	{
		int num = 5;
		int num2 = ((count < 1) ? 1 : count);
		if (ammo != null && !ammo.IsEmpty())
		{
			ItemStack itemStack = new ItemStack(ammo, num2);
			this.itemControllers[num].ItemStack = itemStack;
			this.itemControllers[num].GreyedOut = count == 0;
			return;
		}
		this.itemControllers[num].ItemStack = ItemStack.Empty;
		this.itemControllers[num].GreyedOut = false;
	}

	// Token: 0x06007EE8 RID: 32488 RVA: 0x003046D7 File Offset: 0x003028D7
	[PublicizedFrom(EAccessModifier.Internal)]
	public void SetMainItem(ItemStack itemStack)
	{
		this.itemClass = itemStack.itemValue.ItemClass;
	}

	// Token: 0x04005E19 RID: 24089
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemClass itemClass;
}
