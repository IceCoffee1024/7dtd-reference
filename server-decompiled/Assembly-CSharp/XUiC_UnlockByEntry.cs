using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020010D1 RID: 4305
[Preserve]
public class XUiC_UnlockByEntry : XUiController
{
	// Token: 0x17001024 RID: 4132
	// (get) Token: 0x060088F6 RID: 35062 RVA: 0x00347D7F File Offset: 0x00345F7F
	// (set) Token: 0x060088F7 RID: 35063 RVA: 0x00347D87 File Offset: 0x00345F87
	public Recipe Recipe { get; set; }

	// Token: 0x17001025 RID: 4133
	// (get) Token: 0x060088F8 RID: 35064 RVA: 0x00347D90 File Offset: 0x00345F90
	// (set) Token: 0x060088F9 RID: 35065 RVA: 0x00347D98 File Offset: 0x00345F98
	public RecipeUnlockData UnlockData
	{
		get
		{
			return this.unlockData;
		}
		set
		{
			this.unlockData = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x060088FA RID: 35066 RVA: 0x00347DA8 File Offset: 0x00345FA8
	public override void Init()
	{
		base.Init();
		this.IsDirty = false;
	}

	// Token: 0x060088FB RID: 35067 RVA: 0x00347DB8 File Offset: 0x00345FB8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		bool flag = this.UnlockData != null;
		if (bindingName == "name")
		{
			if (flag)
			{
				value = this.UnlockData.GetName();
			}
			else
			{
				value = "";
			}
			return true;
		}
		if (bindingName == "itemicon")
		{
			if (flag)
			{
				value = this.UnlockData.GetIcon();
			}
			else
			{
				value = "";
			}
			return true;
		}
		if (bindingName == "itemiconatlas")
		{
			if (flag)
			{
				value = this.UnlockData.GetIconAtlas();
			}
			else
			{
				value = "UIAtlas";
			}
			return true;
		}
		if (bindingName == "itemicontint")
		{
			Color32 color = Color.white;
			if (flag)
			{
				color = this.UnlockData.GetItemTint();
			}
			value = this.itemicontintcolorFormatter.Format(color);
			return true;
		}
		if (!(bindingName == "level"))
		{
			return base.GetBindingValueInternal(ref value, bindingName);
		}
		if (flag)
		{
			value = this.UnlockData.GetLevel(this.xui.playerUI.entityPlayer, this.Recipe.GetOutputItemClass().Name);
		}
		else
		{
			value = "";
		}
		return true;
	}

	// Token: 0x060088FC RID: 35068 RVA: 0x0008ACDD File Offset: 0x00088EDD
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleOnCountChanged(XUiController _sender, OnCountChangedEventArgs _e)
	{
		this.IsDirty = true;
	}

	// Token: 0x060088FD RID: 35069 RVA: 0x002EC356 File Offset: 0x002EA556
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

	// Token: 0x0400660E RID: 26126
	[PublicizedFrom(EAccessModifier.Private)]
	public RecipeUnlockData unlockData;

	// Token: 0x0400660F RID: 26127
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatterXuiRgbaColor itemicontintcolorFormatter = new CachedStringFormatterXuiRgbaColor();

	// Token: 0x04006610 RID: 26128
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatterInt havecountFormatter = new CachedStringFormatterInt();

	// Token: 0x04006611 RID: 26129
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly CachedStringFormatterInt needcountFormatter = new CachedStringFormatterInt();
}
