using System;
using UnityEngine.Scripting;

// Token: 0x02000EEF RID: 3823
[Preserve]
public class XUiC_CategoryEntry : XUiController
{
	// Token: 0x17000E1F RID: 3615
	// (get) Token: 0x06007729 RID: 30505 RVA: 0x002CFFD8 File Offset: 0x002CE1D8
	// (set) Token: 0x0600772A RID: 30506 RVA: 0x002CFFE0 File Offset: 0x002CE1E0
	public XUiC_CategoryList CategoryList { get; set; }

	// Token: 0x17000E20 RID: 3616
	// (get) Token: 0x0600772B RID: 30507 RVA: 0x002CFFE9 File Offset: 0x002CE1E9
	// (set) Token: 0x0600772C RID: 30508 RVA: 0x002CFFF1 File Offset: 0x002CE1F1
	public string CategoryName
	{
		get
		{
			return this.categoryName;
		}
		set
		{
			this.categoryName = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000E21 RID: 3617
	// (get) Token: 0x0600772D RID: 30509 RVA: 0x002D0001 File Offset: 0x002CE201
	// (set) Token: 0x0600772E RID: 30510 RVA: 0x002D0009 File Offset: 0x002CE209
	public string CategoryDisplayName
	{
		get
		{
			return this.categoryDisplayName;
		}
		set
		{
			this.categoryDisplayName = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000E22 RID: 3618
	// (get) Token: 0x0600772F RID: 30511 RVA: 0x002D0019 File Offset: 0x002CE219
	// (set) Token: 0x06007730 RID: 30512 RVA: 0x002D0021 File Offset: 0x002CE221
	public string SpriteName
	{
		get
		{
			return this.spriteName;
		}
		set
		{
			this.spriteName = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000E23 RID: 3619
	// (get) Token: 0x06007731 RID: 30513 RVA: 0x002D0031 File Offset: 0x002CE231
	// (set) Token: 0x06007732 RID: 30514 RVA: 0x002D0039 File Offset: 0x002CE239
	public new bool Selected
	{
		get
		{
			return this.selected;
		}
		set
		{
			this.selected = value;
			this.button.Selected = this.selected;
		}
	}

	// Token: 0x06007733 RID: 30515 RVA: 0x002D0053 File Offset: 0x002CE253
	public override void Init()
	{
		base.Init();
		this.button = (XUiV_Button)base.ViewComponent;
		base.OnPress += this.XUiC_CategoryEntry_OnPress;
		this.IsDirty = true;
	}

	// Token: 0x06007734 RID: 30516 RVA: 0x002D0088 File Offset: 0x002CE288
	[PublicizedFrom(EAccessModifier.Private)]
	public void XUiC_CategoryEntry_OnPress(XUiController _sender, int _mouseButton)
	{
		if (this.spriteName != string.Empty)
		{
			if (this.CategoryList.CurrentCategory == this && this.CategoryList.AllowUnselect)
			{
				this.CategoryList.CurrentCategory = null;
			}
			else
			{
				this.CategoryList.CurrentCategory = this;
			}
			this.CategoryList.HandleCategoryChanged();
		}
	}

	// Token: 0x06007735 RID: 30517 RVA: 0x002D00E7 File Offset: 0x002CE2E7
	public void PlayButtonClickSound()
	{
		this.button.PlayClickSound();
	}

	// Token: 0x06007736 RID: 30518 RVA: 0x002D00F4 File Offset: 0x002CE2F4
	public override void Update(float _dt)
	{
		if (this.IsDirty)
		{
			base.ViewComponent.IsNavigatable = !string.IsNullOrEmpty(this.SpriteName);
			base.RefreshBindings();
			this.IsDirty = false;
		}
		base.Update(_dt);
	}

	// Token: 0x06007737 RID: 30519 RVA: 0x002D012B File Offset: 0x002CE32B
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		if (bindingName == "categoryicon")
		{
			value = this.spriteName;
			return true;
		}
		if (!(bindingName == "categorydisplayname"))
		{
			return base.GetBindingValueInternal(ref value, bindingName);
		}
		value = this.categoryDisplayName;
		return true;
	}

	// Token: 0x06007738 RID: 30520 RVA: 0x002D0168 File Offset: 0x002CE368
	public override bool ParseAttribute(string _name, string _value)
	{
		if (_name == "categoryname")
		{
			if (!string.IsNullOrEmpty(_value))
			{
				this.CategoryName = _value;
			}
			return true;
		}
		if (_name == "spritename")
		{
			if (!string.IsNullOrEmpty(_value))
			{
				this.SpriteName = _value;
			}
			return true;
		}
		if (_name == "displayname")
		{
			if (!string.IsNullOrEmpty(_value))
			{
				this.CategoryDisplayName = _value;
			}
			return true;
		}
		if (!(_name == "displayname_key"))
		{
			return base.ParseAttribute(_name, _value);
		}
		if (!string.IsNullOrEmpty(_value))
		{
			this.CategoryDisplayName = Localization.Get(_value, false, null);
		}
		return true;
	}

	// Token: 0x04005848 RID: 22600
	[PublicizedFrom(EAccessModifier.Private)]
	public string categoryName = "";

	// Token: 0x04005849 RID: 22601
	[PublicizedFrom(EAccessModifier.Private)]
	public string categoryDisplayName = "";

	// Token: 0x0400584A RID: 22602
	[PublicizedFrom(EAccessModifier.Private)]
	public string spriteName = "";

	// Token: 0x0400584B RID: 22603
	[PublicizedFrom(EAccessModifier.Private)]
	public bool selected;

	// Token: 0x0400584C RID: 22604
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Button button;
}
