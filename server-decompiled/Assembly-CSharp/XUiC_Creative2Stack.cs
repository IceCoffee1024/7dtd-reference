using System;
using UnityEngine.Scripting;

// Token: 0x02000F31 RID: 3889
[Preserve]
public class XUiC_Creative2Stack : XUiC_ItemStack
{
	// Token: 0x06007969 RID: 31081 RVA: 0x002E0E6D File Offset: 0x002DF06D
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void setItemStack(ItemStack _stack)
	{
		this.itemStack = _stack;
	}

	// Token: 0x0600796A RID: 31082 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void HandleDropOne()
	{
	}

	// Token: 0x0600796B RID: 31083 RVA: 0x002E0E76 File Offset: 0x002DF076
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void HandleClickComplete()
	{
		this.lastClicked = false;
	}

	// Token: 0x0600796C RID: 31084 RVA: 0x002E0E7F File Offset: 0x002DF07F
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SwapItem()
	{
		this.xui.DragAndDropWindow.SetCurrentStack(this.itemStack.Clone(), true);
		this.xui.DragAndDropWindow.PickUpType = base.StackLocation;
		base.HandleSlotChangeEvent();
	}
}
