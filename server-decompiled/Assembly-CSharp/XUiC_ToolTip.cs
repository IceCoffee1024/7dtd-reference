using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020010AD RID: 4269
[Preserve]
public class XUiC_ToolTip : XUiController
{
	// Token: 0x17000FEE RID: 4078
	// (get) Token: 0x06008751 RID: 34641 RVA: 0x0033B9CD File Offset: 0x00339BCD
	// (set) Token: 0x06008752 RID: 34642 RVA: 0x0033B9D8 File Offset: 0x00339BD8
	public string ToolTip
	{
		get
		{
			return this.tooltip;
		}
		set
		{
			if (this.tooltip == value)
			{
				return;
			}
			this.tooltipOld = this.tooltip;
			if (value == null)
			{
				this.tooltip = "";
			}
			else if (value.Length > 0 && value[value.Length - 1] == '\n')
			{
				this.tooltip = value.Substring(0, value.Length - 1);
			}
			else
			{
				this.tooltip = value;
			}
			if (this.tooltip == "")
			{
				this.show = false;
				return;
			}
			base.ViewComponent.Position = this.xui.GetMouseXUiPosition() + this.PositionOffset;
			this.showDelay = Time.unscaledTime + this.ShowDelaySec;
		}
	}

	// Token: 0x06008753 RID: 34643 RVA: 0x0033BA96 File Offset: 0x00339C96
	public override void Init()
	{
		base.Init();
		this.xui.ToolTipWindow = this;
		this.border = (XUiV_Sprite)base.GetChildById("sprBackgroundBorder").ViewComponent;
	}

	// Token: 0x06008754 RID: 34644 RVA: 0x0033BAC5 File Offset: 0x00339CC5
	public override void Cleanup()
	{
		base.Cleanup();
		this.xui.ToolTipWindow = null;
	}

	// Token: 0x06008755 RID: 34645 RVA: 0x0033BADC File Offset: 0x00339CDC
	public override void Update(float _dt)
	{
		base.RefreshBindings();
		if (this.tooltip != "")
		{
			if (Time.unscaledTime > this.showDelay)
			{
				this.show = true;
			}
			Vector2i vector2i = this.xui.GetXUiScreenSize() / 2;
			if ((base.ViewComponent.Position + this.border.Size).x > vector2i.x)
			{
				base.ViewComponent.Position -= new Vector2i(this.border.Size.x, 0);
			}
			if ((base.ViewComponent.Position - this.border.Size).y < -vector2i.y)
			{
				base.ViewComponent.Position += new Vector2i(20, 20 + this.border.Size.y);
			}
		}
		base.Update(_dt);
	}

	// Token: 0x06008756 RID: 34646 RVA: 0x0033BBE0 File Offset: 0x00339DE0
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		if (_bindingName == "screen_width")
		{
			_value = this.xui.GetXUiScreenSize().x.ToString();
			return true;
		}
		if (_bindingName == "text")
		{
			_value = ((this.tooltip.Length > 0) ? this.tooltip : this.tooltipOld);
			return true;
		}
		if (!(_bindingName == "show"))
		{
			return base.GetBindingValueInternal(ref _value, _bindingName);
		}
		_value = (this.show && GameManager.Instance.isAnyCursorWindowOpen(null)).ToString();
		return true;
	}

	// Token: 0x06008757 RID: 34647 RVA: 0x0033BC7C File Offset: 0x00339E7C
	public override bool ParseAttribute(string _name, string _value)
	{
		if (_name == "show_delay")
		{
			this.ShowDelaySec = (float)StringParsers.ParseSInt32(_value, 0, -1, NumberStyles.Integer);
			return true;
		}
		if (!(_name == "position_offset"))
		{
			return base.ParseAttribute(_name, _value);
		}
		this.PositionOffset = StringParsers.ParseVector2i(_value, ',');
		return true;
	}

	// Token: 0x0400648B RID: 25739
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Sprite border;

	// Token: 0x0400648C RID: 25740
	[PublicizedFrom(EAccessModifier.Private)]
	public string tooltip = "";

	// Token: 0x0400648D RID: 25741
	[PublicizedFrom(EAccessModifier.Private)]
	public string tooltipOld = "";

	// Token: 0x0400648E RID: 25742
	public float ShowDelaySec = 0.3f;

	// Token: 0x0400648F RID: 25743
	public Vector2i PositionOffset = new Vector2i(0, -36);

	// Token: 0x04006490 RID: 25744
	[PublicizedFrom(EAccessModifier.Private)]
	public float showDelay;

	// Token: 0x04006491 RID: 25745
	[PublicizedFrom(EAccessModifier.Private)]
	public bool show;
}
