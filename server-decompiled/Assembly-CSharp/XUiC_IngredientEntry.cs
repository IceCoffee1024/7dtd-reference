using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000F6A RID: 3946
[Preserve]
public class XUiC_IngredientEntry : XUiController
{
	// Token: 0x17000E7E RID: 3710
	// (get) Token: 0x06007B57 RID: 31575 RVA: 0x002EBE12 File Offset: 0x002EA012
	// (set) Token: 0x06007B58 RID: 31576 RVA: 0x002EBE1A File Offset: 0x002EA01A
	public Recipe Recipe { get; set; }

	// Token: 0x17000E7F RID: 3711
	// (get) Token: 0x06007B59 RID: 31577 RVA: 0x002EBE23 File Offset: 0x002EA023
	// (set) Token: 0x06007B5A RID: 31578 RVA: 0x002EBE2C File Offset: 0x002EA02C
	public ItemStack Ingredient
	{
		get
		{
			return this.ingredient;
		}
		set
		{
			this.ingredient = value;
			if (this.ingredient != null)
			{
				this.materialBased = ((XUiC_IngredientList)this.parent).Recipe.materialBasedRecipe;
				if (this.ingredient.itemValue.ItemClass != null)
				{
					this.material = this.ingredient.itemValue.ItemClass.MadeOfMaterial.ForgeCategory;
					if (this.material == null)
					{
						this.material = "";
					}
				}
			}
			this.IsDirty = true;
		}
	}

	// Token: 0x06007B5B RID: 31579 RVA: 0x002EBEB0 File Offset: 0x002EA0B0
	public override void Init()
	{
		base.Init();
		XUiController childById = base.GetChildById("icon");
		if (childById != null)
		{
			this.icoItem = childById.ViewComponent as XUiV_Sprite;
		}
		XUiController xuiController = base.GetChildById("name");
		if (xuiController != null)
		{
			this.lblName = xuiController.ViewComponent as XUiV_Label;
		}
		xuiController = base.GetChildById("havecount");
		if (xuiController != null)
		{
			this.lblHaveCount = xuiController.ViewComponent as XUiV_Label;
		}
		xuiController = base.GetChildById("needcount");
		if (xuiController != null)
		{
			this.lblNeedCount = xuiController.ViewComponent as XUiV_Label;
		}
		this.craftCountControl = this.windowGroup.Controller.GetChildByType<XUiC_RecipeCraftCount>();
		this.craftCountControl.OnCountChanged += this.HandleOnCountChanged;
		this.IsDirty = false;
	}

	// Token: 0x06007B5C RID: 31580 RVA: 0x002EBF78 File Offset: 0x002EA178
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		bool flag = this.ingredient != null;
		if (bindingName == "itemname")
		{
			string text = "";
			if (flag && this.materialBased)
			{
				if (Localization.Exists("lbl" + this.material, false))
				{
					text = Localization.Get("lbl" + this.material, false, null);
				}
				else
				{
					text = this.material.UppercaseFirst();
				}
			}
			value = (flag ? (this.materialBased ? text : this.ingredient.itemValue.ItemClass.GetLocalizedItemName()) : "");
			return true;
		}
		if (bindingName == "itemicon")
		{
			value = (flag ? this.ingredient.itemValue.ItemClass.GetIconName() : "");
			return true;
		}
		if (bindingName == "itemicontint")
		{
			Color32 color = Color.white;
			if (flag)
			{
				ItemClass itemClass = this.ingredient.itemValue.ItemClass;
				if (itemClass != null)
				{
					color = itemClass.GetIconTint(this.ingredient.itemValue);
				}
			}
			value = this.itemicontintcolorFormatter.Format(color);
			return true;
		}
		if (bindingName == "havecount")
		{
			XUiC_WorkstationMaterialInputGrid childByType = this.windowGroup.Controller.GetChildByType<XUiC_WorkstationMaterialInputGrid>();
			if (childByType != null)
			{
				if (this.materialBased)
				{
					value = (flag ? this.havecountFormatter.Format(childByType.GetWeight(this.material)) : "");
				}
				else
				{
					value = (flag ? this.havecountFormatter.Format(this.xui.PlayerInventory.GetItemCount(this.ingredient.itemValue)) : "");
				}
			}
			else
			{
				XUiC_WorkstationInputGrid childByType2 = this.windowGroup.Controller.GetChildByType<XUiC_WorkstationInputGrid>();
				if (childByType2 != null)
				{
					value = (flag ? this.havecountFormatter.Format(childByType2.GetItemCount(this.ingredient.itemValue)) : "");
				}
				else
				{
					value = (flag ? this.havecountFormatter.Format(this.xui.PlayerInventory.GetItemCount(this.ingredient.itemValue)) : "");
				}
			}
			return true;
		}
		if (bindingName == "needcount")
		{
			value = (flag ? this.needcountFormatter.Format(this.ingredient.count * this.craftCountControl.Count) : "");
			return true;
		}
		if (!(bindingName == "haveneedcount"))
		{
			return base.GetBindingValueInternal(ref value, bindingName);
		}
		string text2 = (flag ? this.needcountFormatter.Format(this.ingredient.count * this.craftCountControl.Count) : "");
		XUiC_WorkstationMaterialInputGrid childByType3 = this.windowGroup.Controller.GetChildByType<XUiC_WorkstationMaterialInputGrid>();
		if (childByType3 != null)
		{
			if (this.materialBased)
			{
				value = (flag ? (this.havecountFormatter.Format(childByType3.GetWeight(this.material)) + "/" + text2) : "");
			}
			else
			{
				value = (flag ? (this.havecountFormatter.Format(this.xui.PlayerInventory.GetItemCount(this.ingredient.itemValue)) + "/" + text2) : "");
			}
		}
		else
		{
			XUiC_WorkstationInputGrid childByType4 = this.windowGroup.Controller.GetChildByType<XUiC_WorkstationInputGrid>();
			if (childByType4 != null)
			{
				value = (flag ? (this.havecountFormatter.Format(childByType4.GetItemCount(this.ingredient.itemValue)) + "/" + text2) : "");
			}
			else
			{
				value = (flag ? (this.havecountFormatter.Format(this.xui.PlayerInventory.GetItemCount(this.ingredient.itemValue)) + "/" + text2) : "");
			}
		}
		return true;
	}

	// Token: 0x06007B5D RID: 31581 RVA: 0x0008ACDD File Offset: 0x00088EDD
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleOnCountChanged(XUiController _sender, OnCountChangedEventArgs _e)
	{
		this.IsDirty = true;
	}

	// Token: 0x06007B5E RID: 31582 RVA: 0x002EC356 File Offset: 0x002EA556
	public override void Update(float _dt)
	{
		if (this.IsDirty)
		{
			base.RefreshBindings();
			base.ViewComponent.IsVisible = true;
			this.IsDirty = false;
		}
		base.Update(_dt);
	}

	// Token: 0x04005B83 RID: 23427
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack ingredient;

	// Token: 0x04005B84 RID: 23428
	[PublicizedFrom(EAccessModifier.Private)]
	public bool materialBased;

	// Token: 0x04005B85 RID: 23429
	[PublicizedFrom(EAccessModifier.Private)]
	public string material = "";

	// Token: 0x04005B86 RID: 23430
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Sprite icoItem;

	// Token: 0x04005B87 RID: 23431
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Label lblName;

	// Token: 0x04005B88 RID: 23432
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Label lblHaveCount;

	// Token: 0x04005B89 RID: 23433
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Label lblNeedCount;

	// Token: 0x04005B8A RID: 23434
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_RecipeCraftCount craftCountControl;

	// Token: 0x04005B8C RID: 23436
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatterXuiRgbaColor itemicontintcolorFormatter = new CachedStringFormatterXuiRgbaColor();

	// Token: 0x04005B8D RID: 23437
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatterInt havecountFormatter = new CachedStringFormatterInt();

	// Token: 0x04005B8E RID: 23438
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatterInt needcountFormatter = new CachedStringFormatterInt();
}
