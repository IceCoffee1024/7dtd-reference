using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000EC6 RID: 3782
[Preserve]
public class XUiC_ToggleButton : XUiController
{
	// Token: 0x140000BD RID: 189
	// (add) Token: 0x06007556 RID: 30038 RVA: 0x002C74B8 File Offset: 0x002C56B8
	// (remove) Token: 0x06007557 RID: 30039 RVA: 0x002C74F0 File Offset: 0x002C56F0
	public event XUiEvent_ToggleButtonValueChanged OnValueChanged;

	// Token: 0x17000DED RID: 3565
	// (get) Token: 0x06007558 RID: 30040 RVA: 0x002C7525 File Offset: 0x002C5725
	// (set) Token: 0x06007559 RID: 30041 RVA: 0x002C752D File Offset: 0x002C572D
	[XuiXmlAttribute("enabled_font_color", false)]
	public Color EnabledLabelColor { get; set; }

	// Token: 0x17000DEE RID: 3566
	// (get) Token: 0x0600755A RID: 30042 RVA: 0x002C7536 File Offset: 0x002C5736
	// (set) Token: 0x0600755B RID: 30043 RVA: 0x002C753E File Offset: 0x002C573E
	[XuiXmlAttribute("disabled_font_color", false)]
	public Color DisabledLabelColor { get; set; }

	// Token: 0x17000DEF RID: 3567
	// (get) Token: 0x0600755C RID: 30044 RVA: 0x002C7547 File Offset: 0x002C5747
	// (set) Token: 0x0600755D RID: 30045 RVA: 0x002C7564 File Offset: 0x002C5764
	public string Label
	{
		get
		{
			XUiV_Label xuiV_Label = this.label;
			return ((xuiV_Label != null) ? xuiV_Label.Text : null) ?? "";
		}
		set
		{
			if (this.label != null)
			{
				this.label.Text = value;
			}
		}
	}

	// Token: 0x17000DF0 RID: 3568
	// (get) Token: 0x0600755E RID: 30046 RVA: 0x002C757A File Offset: 0x002C577A
	// (set) Token: 0x0600755F RID: 30047 RVA: 0x002C7597 File Offset: 0x002C5797
	public string Tooltip
	{
		get
		{
			XUiV_Button xuiV_Button = this.button;
			return ((xuiV_Button != null) ? xuiV_Button.ToolTip : null) ?? "";
		}
		set
		{
			if (this.button != null)
			{
				this.button.ToolTip = value;
			}
		}
	}

	// Token: 0x17000DF1 RID: 3569
	// (get) Token: 0x06007560 RID: 30048 RVA: 0x002C75AD File Offset: 0x002C57AD
	// (set) Token: 0x06007561 RID: 30049 RVA: 0x002C75B5 File Offset: 0x002C57B5
	[XuiXmlAttribute("toggle_value", false)]
	[XuiXmlBinding("value")]
	public bool Value
	{
		get
		{
			return this.value;
		}
		set
		{
			if (value == this.value)
			{
				return;
			}
			this.value = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000DF2 RID: 3570
	// (get) Token: 0x06007562 RID: 30050 RVA: 0x002C75CF File Offset: 0x002C57CF
	// (set) Token: 0x06007563 RID: 30051 RVA: 0x002C75D8 File Offset: 0x002C57D8
	public bool Enabled
	{
		get
		{
			return this.isEnabled;
		}
		set
		{
			if (value == this.isEnabled && (this.button == null || value == this.button.Enabled))
			{
				return;
			}
			this.isEnabled = value;
			if (this.button != null)
			{
				this.button.Enabled = value;
			}
			if (this.label != null)
			{
				this.label.Color = (value ? this.EnabledLabelColor : this.DisabledLabelColor);
			}
			this.IsDirty = true;
		}
	}

	// Token: 0x06007564 RID: 30052 RVA: 0x002C764B File Offset: 0x002C584B
	public override void Init()
	{
		base.Init();
		this.button.Controller.OnPress += this.Btn_OnPress;
		if (this.label != null)
		{
			this.label.Color = this.EnabledLabelColor;
		}
	}

	// Token: 0x06007565 RID: 30053 RVA: 0x002C7688 File Offset: 0x002C5888
	[PublicizedFrom(EAccessModifier.Private)]
	public void Btn_OnPress(XUiController _sender, int _mouseButton)
	{
		if (!this.isEnabled)
		{
			return;
		}
		this.value = !this.value;
		this.IsDirty = true;
		XUiEvent_ToggleButtonValueChanged onValueChanged = this.OnValueChanged;
		if (onValueChanged == null)
		{
			return;
		}
		onValueChanged(this, this.value);
	}

	// Token: 0x06007566 RID: 30054 RVA: 0x00293A3B File Offset: 0x00291C3B
	public override void Update(float _dt)
	{
		base.Update(_dt);
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x04005750 RID: 22352
	[XuiBindComponent("btnLabel", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_Label label;

	// Token: 0x04005751 RID: 22353
	[XuiBindComponent("clickable", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_Button button;

	// Token: 0x04005752 RID: 22354
	[PublicizedFrom(EAccessModifier.Private)]
	public bool value;

	// Token: 0x04005753 RID: 22355
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isEnabled = true;

	// Token: 0x04005754 RID: 22356
	public string Tag;
}
