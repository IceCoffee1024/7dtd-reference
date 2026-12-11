using System;
using UnityEngine.Scripting;

// Token: 0x02000F32 RID: 3890
[Preserve]
public class XUiC_Creative2StackGrid : XUiC_ItemStackGrid
{
	// Token: 0x17000E53 RID: 3667
	// (get) Token: 0x0600796E RID: 31086 RVA: 0x002E0EC1 File Offset: 0x002DF0C1
	// (set) Token: 0x0600796F RID: 31087 RVA: 0x002E0EC9 File Offset: 0x002DF0C9
	public int Length
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000E54 RID: 3668
	// (get) Token: 0x06007970 RID: 31088 RVA: 0x002E0ED2 File Offset: 0x002DF0D2
	// (set) Token: 0x06007971 RID: 31089 RVA: 0x002E0EDA File Offset: 0x002DF0DA
	public int Page
	{
		get
		{
			return this.page;
		}
		set
		{
			this.page = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x06007972 RID: 31090 RVA: 0x002E0EEA File Offset: 0x002DF0EA
	public override void Init()
	{
		base.Init();
		this.Length = this.itemControllers.Length;
		this.IsDirty = false;
	}

	// Token: 0x06007973 RID: 31091 RVA: 0x002E0F07 File Offset: 0x002DF107
	public override ItemStack[] GetSlots()
	{
		return this.items;
	}

	// Token: 0x06007974 RID: 31092 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateBackend(ItemStack[] stackList)
	{
	}

	// Token: 0x06007975 RID: 31093 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void SetStacks(ItemStack[] stackList)
	{
	}

	// Token: 0x06007976 RID: 31094 RVA: 0x002E0F10 File Offset: 0x002DF110
	public void SetSlots(ItemStack[] stackList)
	{
		if (stackList == null)
		{
			return;
		}
		this.items = stackList;
		this.IsDirty = true;
		XUiC_ItemInfoWindow childByType = this.xui.GetChildByType<XUiC_ItemInfoWindow>();
		for (int i = 0; i < this.Length; i++)
		{
			XUiC_ItemStack xuiC_ItemStack = this.itemControllers[i];
			xuiC_ItemStack.InfoWindow = childByType;
			xuiC_ItemStack.StackLocation = XUiC_ItemStack.StackLocationTypes.Creative;
			this.itemControllers[i].ViewComponent.IsVisible = true;
		}
	}

	// Token: 0x06007977 RID: 31095 RVA: 0x002E0F74 File Offset: 0x002DF174
	public override void Update(float _dt)
	{
		if (!base.ViewComponent.IsVisible)
		{
			return;
		}
		if (GameManager.Instance == null && GameManager.Instance.World == null)
		{
			return;
		}
		if (this.IsDirty && this.xui.PlayerInventory != null)
		{
			for (int i = 0; i < this.Length; i++)
			{
				int num = i + this.Length * this.page;
				XUiC_ItemStack xuiC_ItemStack = this.itemControllers[i];
				if (xuiC_ItemStack != null)
				{
					if (num < this.items.Length)
					{
						xuiC_ItemStack.ItemStack = this.items[num];
					}
					else
					{
						xuiC_ItemStack.ItemStack = ItemStack.Empty;
						if (xuiC_ItemStack.IsSelected)
						{
							xuiC_ItemStack.IsSelected = false;
						}
					}
				}
			}
			this.IsDirty = false;
		}
		base.Update(_dt);
	}

	// Token: 0x04005A08 RID: 23048
	[PublicizedFrom(EAccessModifier.Private)]
	public int page;
}
