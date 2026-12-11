using System;
using UnityEngine;

// Token: 0x02001183 RID: 4483
public abstract class XUiV_ImageBased : XUiView_WidgetBased
{
	// Token: 0x170010E8 RID: 4328
	// (get) Token: 0x06008E2D RID: 36397 RVA: 0x0035F101 File Offset: 0x0035D301
	// (set) Token: 0x06008E2E RID: 36398 RVA: 0x0035F109 File Offset: 0x0035D309
	[XuiXmlAttribute("keepsourceaspectratio", false)]
	public bool KeepSourceAspectRatio
	{
		get
		{
			return this.keepSourceAspectRatio;
		}
		set
		{
			if (value == this.keepSourceAspectRatio)
			{
				return;
			}
			this.keepSourceAspectRatio = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010E9 RID: 4329
	// (get) Token: 0x06008E2F RID: 36399 RVA: 0x0035E529 File Offset: 0x0035C729
	// (set) Token: 0x06008E30 RID: 36400 RVA: 0x0035F122 File Offset: 0x0035D322
	[XuiXmlAttribute("type", false)]
	public virtual UIBasicSprite.Type Type
	{
		get
		{
			return this.type;
		}
		set
		{
			if (this.type == value)
			{
				return;
			}
			this.type = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010EA RID: 4330
	// (get) Token: 0x06008E31 RID: 36401 RVA: 0x0035F13B File Offset: 0x0035D33B
	// (set) Token: 0x06008E32 RID: 36402 RVA: 0x0035F143 File Offset: 0x0035D343
	[XuiXmlAttribute("fillcenter", false)]
	public bool FillCenter
	{
		get
		{
			return this.fillCenter;
		}
		set
		{
			if (this.fillCenter == value)
			{
				return;
			}
			this.fillCenter = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010EB RID: 4331
	// (get) Token: 0x06008E33 RID: 36403 RVA: 0x0035F15C File Offset: 0x0035D35C
	// (set) Token: 0x06008E34 RID: 36404 RVA: 0x0035F164 File Offset: 0x0035D364
	[XuiXmlAttribute("flip", false)]
	public UIBasicSprite.Flip Flip
	{
		get
		{
			return this.flip;
		}
		set
		{
			if (this.flip == value)
			{
				return;
			}
			this.flip = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010EC RID: 4332
	// (get) Token: 0x06008E35 RID: 36405 RVA: 0x0035F17D File Offset: 0x0035D37D
	// (set) Token: 0x06008E36 RID: 36406 RVA: 0x0035F185 File Offset: 0x0035D385
	[XuiXmlAttribute("globalopacitymod", false)]
	public float GlobalOpacityModifier
	{
		get
		{
			return this.globalOpacityModifier;
		}
		set
		{
			if (Mathf.Approximately(this.globalOpacityModifier, value))
			{
				return;
			}
			this.globalOpacityModifier = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010ED RID: 4333
	// (get) Token: 0x06008E37 RID: 36407 RVA: 0x0035F1A3 File Offset: 0x0035D3A3
	// (set) Token: 0x06008E38 RID: 36408 RVA: 0x0035F1AB File Offset: 0x0035D3AB
	[XuiXmlAttribute("foregroundlayer", false)]
	public bool ForegroundLayer
	{
		get
		{
			return this.foregroundLayer;
		}
		set
		{
			if (this.foregroundLayer == value)
			{
				return;
			}
			this.foregroundLayer = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010EE RID: 4334
	// (get) Token: 0x06008E39 RID: 36409 RVA: 0x0035F1C4 File Offset: 0x0035D3C4
	public float GlobalOpacitySetting
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (!this.foregroundLayer)
			{
				return this.xui.BackgroundGlobalOpacity;
			}
			return this.xui.ForegroundGlobalOpacity;
		}
	}

	// Token: 0x06008E3A RID: 36410 RVA: 0x0035F1E8 File Offset: 0x0035D3E8
	public override void Update(float _dt)
	{
		float globalOpacitySetting = this.GlobalOpacitySetting;
		if (!Mathf.Approximately(this.previousGlobalOpacity, globalOpacitySetting))
		{
			this.previousGlobalOpacity = globalOpacitySetting;
			base.SetDirty();
		}
		base.Update(_dt);
	}

	// Token: 0x06008E3B RID: 36411 RVA: 0x0035F220 File Offset: 0x0035D420
	[PublicizedFrom(EAccessModifier.Protected)]
	public Color opacityModColor(Color _origColor)
	{
		if (this.globalOpacityModifier == 0f)
		{
			return _origColor;
		}
		float globalOpacitySetting = this.GlobalOpacitySetting;
		if (globalOpacitySetting >= 0.999f)
		{
			return _origColor;
		}
		float num = Mathf.Clamp01(_origColor.a * this.globalOpacityModifier * globalOpacitySetting);
		return new Color(_origColor.r, _origColor.g, _origColor.b, num);
	}

	// Token: 0x06008E3C RID: 36412 RVA: 0x0035F27A File Offset: 0x0035D47A
	public XUiV_ImageBased(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	// Token: 0x06008E3D RID: 36413 RVA: 0x0035F28F File Offset: 0x0035D48F
	public override void SetDefaults(XUiController _parent)
	{
		base.SetDefaults(_parent);
		this.FillCenter = true;
		this.Type = UIBasicSprite.Type.Simple;
	}

	// Token: 0x040068A6 RID: 26790
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool keepSourceAspectRatio;

	// Token: 0x040068A7 RID: 26791
	[PublicizedFrom(EAccessModifier.Protected)]
	public UIBasicSprite.Type type;

	// Token: 0x040068A8 RID: 26792
	[PublicizedFrom(EAccessModifier.Protected)]
	public UIBasicSprite.Flip flip;

	// Token: 0x040068A9 RID: 26793
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool fillCenter;

	// Token: 0x040068AA RID: 26794
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool foregroundLayer;

	// Token: 0x040068AB RID: 26795
	[PublicizedFrom(EAccessModifier.Private)]
	public float globalOpacityModifier = 1f;

	// Token: 0x040068AC RID: 26796
	[PublicizedFrom(EAccessModifier.Private)]
	public float previousGlobalOpacity;
}
