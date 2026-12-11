using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000F0E RID: 3854
[Preserve]
public class XUiC_CollectedItem : XUiController
{
	// Token: 0x17000E36 RID: 3638
	// (get) Token: 0x06007847 RID: 30791 RVA: 0x002D89C6 File Offset: 0x002D6BC6
	// (set) Token: 0x06007848 RID: 30792 RVA: 0x002D89CE File Offset: 0x002D6BCE
	public ItemStack ItemStack
	{
		get
		{
			return this.itemStack;
		}
		set
		{
			this.itemStack = value;
			this.itemClass = this.itemStack.itemValue.ItemClass;
			base.RefreshBindings();
		}
	}

	// Token: 0x06007849 RID: 30793 RVA: 0x002D89F4 File Offset: 0x002D6BF4
	public override void Init()
	{
		base.Init();
		TweenColor tweenColor = base.ViewComponent.UiTransform.gameObject.AddComponent<TweenColor>();
		tweenColor.enabled = false;
		tweenColor.from = Color.white;
		tweenColor.to = new Color(1f, 1f, 1f, 0f);
		tweenColor.duration = 0.8f;
		base.ViewComponent.IsVisible = false;
	}

	// Token: 0x0600784A RID: 30794 RVA: 0x002D8A63 File Offset: 0x002D6C63
	public override void Update(float _dt)
	{
		base.Update(_dt);
	}

	// Token: 0x0600784B RID: 30795 RVA: 0x002D8A6C File Offset: 0x002D6C6C
	public void ShowItem()
	{
		TweenColor component = base.ViewComponent.UiTransform.gameObject.GetComponent<TweenColor>();
		component.from = Color.white;
		component.to = Color.white;
		component.duration = 0.1f;
		component.enabled = true;
	}

	// Token: 0x0600784C RID: 30796 RVA: 0x002D8AAC File Offset: 0x002D6CAC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		if (bindingName == "itemicon")
		{
			value = ((this.itemClass != null) ? this.itemClass.GetIconName() : "");
			return true;
		}
		if (bindingName == "itemiconcolor")
		{
			Color32 color = Color.white;
			if (this.itemStack != null && this.itemStack.itemValue.type != 0)
			{
				color = this.itemClass.GetIconTint(this.itemStack.itemValue);
			}
			value = this.itemiconcolorFormatter.Format(color);
			return true;
		}
		if (bindingName == "itemcount")
		{
			value = "";
			if (this.ItemStack != null && this.itemStack.itemValue.type != 0)
			{
				value = ((this.ItemStack.count > 0) ? this.itemcountFormatter.Format(this.ItemStack.count) : "0");
			}
			return true;
		}
		if (bindingName == "itembackground")
		{
			value = "menu_empty";
			if (this.itemClass != null && this.itemStack.itemValue.type != 0)
			{
				value = "ui_game_popup";
			}
			return true;
		}
		if (!(bindingName == "itembackgroundcolor"))
		{
			return base.GetBindingValueInternal(ref value, bindingName);
		}
		value = "255, 255, 255, 0";
		if (this.itemClass != null && this.itemStack.itemValue.type != 0)
		{
			value = "255, 255, 255, 255";
		}
		return true;
	}

	// Token: 0x0400592E RID: 22830
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemStack itemStack = ItemStack.Empty;

	// Token: 0x0400592F RID: 22831
	[PublicizedFrom(EAccessModifier.Private)]
	public ItemClass itemClass;

	// Token: 0x04005930 RID: 22832
	public GameObject Item;

	// Token: 0x04005931 RID: 22833
	public float TimeAdded;

	// Token: 0x04005932 RID: 22834
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatterXuiRgbaColor itemiconcolorFormatter = new CachedStringFormatterXuiRgbaColor();

	// Token: 0x04005933 RID: 22835
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatter<int> itemcountFormatter = new CachedStringFormatter<int>((int _i) => "+" + _i.ToString());
}
