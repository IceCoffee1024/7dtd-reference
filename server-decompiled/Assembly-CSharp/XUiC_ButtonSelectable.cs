using System;
using UnityEngine.Scripting;

// Token: 0x02000E89 RID: 3721
[Preserve]
public class XUiC_ButtonSelectable : XUiC_Button
{
	// Token: 0x140000A4 RID: 164
	// (add) Token: 0x06007233 RID: 29235 RVA: 0x002C0044 File Offset: 0x002BE244
	// (remove) Token: 0x06007234 RID: 29236 RVA: 0x002C007C File Offset: 0x002BE27C
	public event XUiC_ButtonSelectable.ButtonSelectedDelegate OnButtonSelected;

	// Token: 0x17000D1F RID: 3359
	// (get) Token: 0x06007235 RID: 29237 RVA: 0x002C00B1 File Offset: 0x002BE2B1
	// (set) Token: 0x06007236 RID: 29238 RVA: 0x002C00B9 File Offset: 0x002BE2B9
	[XuiXmlBinding("btn_selected")]
	[XuiXmlAttribute("selected", false)]
	public bool IsSelected
	{
		get
		{
			return this.selected;
		}
		set
		{
			if (this.selected == value)
			{
				return;
			}
			this.selected = value;
			this.IsDirty = true;
			XUiC_ButtonSelectable.ButtonSelectedDelegate onButtonSelected = this.OnButtonSelected;
			if (onButtonSelected == null)
			{
				return;
			}
			onButtonSelected(this, this.selected);
		}
	}

	// Token: 0x17000D20 RID: 3360
	// (get) Token: 0x06007237 RID: 29239 RVA: 0x002C00EA File Offset: 0x002BE2EA
	// (set) Token: 0x06007238 RID: 29240 RVA: 0x002C00F2 File Offset: 0x002BE2F2
	[XuiXmlAttribute("deselect_on_disable", false)]
	public bool DeselectOnDisable
	{
		get
		{
			return this.deselectOnDisable;
		}
		set
		{
			if (this.deselectOnDisable == value)
			{
				return;
			}
			this.deselectOnDisable = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000D21 RID: 3361
	// (get) Token: 0x06007239 RID: 29241 RVA: 0x002C010C File Offset: 0x002BE30C
	// (set) Token: 0x0600723A RID: 29242 RVA: 0x002C0114 File Offset: 0x002BE314
	[XuiXmlAttribute("auto_toggle_selected", false)]
	public bool AutoToggleSelected { get; set; } = true;

	// Token: 0x0600723B RID: 29243 RVA: 0x002C011D File Offset: 0x002BE31D
	[XuiBindEvent("OnEnabled", null)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void Event_OnEnabled(XUiController _sender, bool _enabled)
	{
		if (!_enabled && this.deselectOnDisable)
		{
			this.IsSelected = false;
		}
	}

	// Token: 0x0600723C RID: 29244 RVA: 0x002C0131 File Offset: 0x002BE331
	public override void Pressed(int _mouseButton)
	{
		if (this.AutoToggleSelected)
		{
			this.IsSelected = !this.IsSelected;
		}
		base.Pressed(_mouseButton);
	}

	// Token: 0x04005644 RID: 22084
	[PublicizedFrom(EAccessModifier.Private)]
	public bool selected;

	// Token: 0x04005645 RID: 22085
	[PublicizedFrom(EAccessModifier.Private)]
	public bool deselectOnDisable;

	// Token: 0x02000E8A RID: 3722
	// (Invoke) Token: 0x0600723F RID: 29247
	public delegate void ButtonSelectedDelegate(XUiC_ButtonSelectable _sender, bool _isSelected);
}
