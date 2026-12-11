using System;
using UnityEngine;

// Token: 0x0200118B RID: 4491
public class XUiV_Sprite : XUiV_ImageBased
{
	// Token: 0x1700112C RID: 4396
	// (get) Token: 0x06008EF6 RID: 36598 RVA: 0x00360DBA File Offset: 0x0035EFBA
	public UISprite Sprite
	{
		get
		{
			return this.sprite;
		}
	}

	// Token: 0x1700112D RID: 4397
	// (get) Token: 0x06008EF7 RID: 36599 RVA: 0x00360DC2 File Offset: 0x0035EFC2
	// (set) Token: 0x06008EF8 RID: 36600 RVA: 0x00360DCA File Offset: 0x0035EFCA
	[XuiXmlAttribute("atlas", false)]
	public string UIAtlas
	{
		get
		{
			return this.uiAtlas;
		}
		set
		{
			if (this.uiAtlas == value)
			{
				return;
			}
			this.uiAtlas = value;
			this.uiAtlasChanged = true;
			base.SetDirty();
		}
	}

	// Token: 0x1700112E RID: 4398
	// (get) Token: 0x06008EF9 RID: 36601 RVA: 0x00360DEF File Offset: 0x0035EFEF
	// (set) Token: 0x06008EFA RID: 36602 RVA: 0x00360DF7 File Offset: 0x0035EFF7
	[XuiXmlAttribute("sprite", false)]
	public string SpriteName
	{
		get
		{
			return this.spriteName;
		}
		set
		{
			if (this.spriteName == value)
			{
				return;
			}
			this.spriteName = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700112F RID: 4399
	// (get) Token: 0x06008EFB RID: 36603 RVA: 0x00360E15 File Offset: 0x0035F015
	// (set) Token: 0x06008EFC RID: 36604 RVA: 0x00360E1D File Offset: 0x0035F01D
	[XuiXmlAttribute("color", false)]
	public Color Color
	{
		get
		{
			return this.color;
		}
		set
		{
			if (this.color == value)
			{
				return;
			}
			this.color = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001130 RID: 4400
	// (get) Token: 0x06008EFD RID: 36605 RVA: 0x00360E3B File Offset: 0x0035F03B
	// (set) Token: 0x06008EFE RID: 36606 RVA: 0x00360E43 File Offset: 0x0035F043
	[XuiXmlAttribute("filldirection", false)]
	public UIBasicSprite.FillDirection FillDirection
	{
		get
		{
			return this.fillDirection;
		}
		set
		{
			if (this.fillDirection == value)
			{
				return;
			}
			this.fillDirection = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001131 RID: 4401
	// (get) Token: 0x06008EFF RID: 36607 RVA: 0x00360E5C File Offset: 0x0035F05C
	// (set) Token: 0x06008F00 RID: 36608 RVA: 0x00360E64 File Offset: 0x0035F064
	[XuiXmlAttribute("fillspritepad", false)]
	public bool FillSpritePad
	{
		get
		{
			return this.fillSpritePad;
		}
		set
		{
			if (this.fillSpritePad == value)
			{
				return;
			}
			this.fillSpritePad = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001132 RID: 4402
	// (get) Token: 0x06008F01 RID: 36609 RVA: 0x00360E7D File Offset: 0x0035F07D
	// (set) Token: 0x06008F02 RID: 36610 RVA: 0x00360E85 File Offset: 0x0035F085
	[XuiXmlAttribute("fillinvert", false)]
	public bool FillInvert
	{
		get
		{
			return this.fillInvert;
		}
		set
		{
			if (this.fillInvert == value)
			{
				return;
			}
			this.fillInvert = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001133 RID: 4403
	// (get) Token: 0x06008F03 RID: 36611 RVA: 0x00360E9E File Offset: 0x0035F09E
	// (set) Token: 0x06008F04 RID: 36612 RVA: 0x00360EA6 File Offset: 0x0035F0A6
	[XuiXmlAttribute("fill", false)]
	public float Fill
	{
		get
		{
			return this.fillAmount;
		}
		set
		{
			if (Mathf.Approximately(this.fillAmount, value))
			{
				return;
			}
			if ((double)Math.Abs((value - this.fillAmount) / value) < 0.005)
			{
				return;
			}
			this.fillAmount = Mathf.Clamp01(value);
			base.SetDirty();
		}
	}

	// Token: 0x06008F05 RID: 36613 RVA: 0x00360EE5 File Offset: 0x0035F0E5
	public XUiV_Sprite(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	// Token: 0x06008F06 RID: 36614 RVA: 0x00360F10 File Offset: 0x0035F110
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void createComponents(GameObject _go)
	{
		_go.AddComponent<UISprite>();
	}

	// Token: 0x06008F07 RID: 36615 RVA: 0x00360F1C File Offset: 0x0035F11C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void captureComponents()
	{
		base.captureComponents();
		this.widget = (this.sprite = this.uiTransform.GetComponent<UISprite>());
	}

	// Token: 0x06008F08 RID: 36616 RVA: 0x00360F49 File Offset: 0x0035F149
	public override void InitView()
	{
		base.InitView();
		this.updateData();
	}

	// Token: 0x06008F09 RID: 36617 RVA: 0x00360F57 File Offset: 0x0035F157
	public override void SetDefaults(XUiController _parent)
	{
		base.SetDefaults(_parent);
		base.FillCenter = true;
		this.Type = UIBasicSprite.Type.Simple;
		this.FillDirection = UIBasicSprite.FillDirection.Horizontal;
	}

	// Token: 0x06008F0A RID: 36618 RVA: 0x00360F78 File Offset: 0x0035F178
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateData()
	{
		this.applyAtlasAndSprite(false);
		if (this.fillSpritePad)
		{
			XUiUtils.ApplyFillPaddedSprite(this.sprite, this.spriteName);
		}
		this.sprite.fixedAspect = this.keepSourceAspectRatio;
		this.sprite.color = base.opacityModColor(this.color);
		if (this.gradientStart != null)
		{
			this.sprite.gradientTop = this.gradientStart.Value;
			this.sprite.applyGradient = true;
		}
		if (this.gradientEnd != null)
		{
			this.sprite.gradientBottom = this.gradientEnd.Value;
			this.sprite.applyGradient = true;
		}
		if (this.sprite.centerType != (this.fillCenter ? UIBasicSprite.AdvancedType.Sliced : UIBasicSprite.AdvancedType.Invisible))
		{
			this.sprite.centerType = (this.fillCenter ? UIBasicSprite.AdvancedType.Sliced : UIBasicSprite.AdvancedType.Invisible);
		}
		this.sprite.fillDirection = this.fillDirection;
		this.sprite.invert = this.fillInvert;
		if (!Mathf.Approximately(this.sprite.fillAmount, this.fillAmount))
		{
			this.sprite.fillAmount = this.fillAmount;
		}
		this.sprite.type = this.type;
		this.sprite.flip = this.flip;
		base.updateData();
	}

	// Token: 0x06008F0B RID: 36619 RVA: 0x003610CF File Offset: 0x0035F2CF
	public void SetSpriteImmediately(string _spriteName)
	{
		this.spriteName = _spriteName;
		this.applyAtlasAndSprite(true);
	}

	// Token: 0x06008F0C RID: 36620 RVA: 0x003610E0 File Offset: 0x0035F2E0
	public void SetColorImmediately(Color _color)
	{
		if (this.sprite != null)
		{
			this.sprite.color = _color;
		}
	}

	// Token: 0x06008F0D RID: 36621 RVA: 0x003610FC File Offset: 0x0035F2FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool applyAtlasAndSprite(bool _force = false)
	{
		if (this.sprite == null)
		{
			return false;
		}
		if (!_force && this.sprite.spriteName != null && this.sprite.spriteName == this.spriteName && this.sprite.atlas != null && !this.uiAtlasChanged)
		{
			return false;
		}
		this.uiAtlasChanged = false;
		this.sprite.atlas = this.xui.GetAtlasByName(this.UIAtlas, this.spriteName);
		this.sprite.spriteName = this.spriteName;
		return true;
	}

	// Token: 0x06008F0E RID: 36622 RVA: 0x00361193 File Offset: 0x0035F393
	[XuiXmlAttribute("gradient_start", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeGradientStart(Color _value)
	{
		this.gradientStart = new Color?(_value);
	}

	// Token: 0x06008F0F RID: 36623 RVA: 0x003611A1 File Offset: 0x0035F3A1
	[XuiXmlAttribute("gradient_end", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeGradientEnd(Color _value)
	{
		this.gradientEnd = new Color?(_value);
	}

	// Token: 0x040068F2 RID: 26866
	[PublicizedFrom(EAccessModifier.Private)]
	public string uiAtlas = string.Empty;

	// Token: 0x040068F3 RID: 26867
	[PublicizedFrom(EAccessModifier.Private)]
	public bool uiAtlasChanged;

	// Token: 0x040068F4 RID: 26868
	[PublicizedFrom(EAccessModifier.Protected)]
	public string spriteName = string.Empty;

	// Token: 0x040068F5 RID: 26869
	[PublicizedFrom(EAccessModifier.Protected)]
	public Color color = Color.white;

	// Token: 0x040068F6 RID: 26870
	[PublicizedFrom(EAccessModifier.Private)]
	public Color? gradientStart;

	// Token: 0x040068F7 RID: 26871
	[PublicizedFrom(EAccessModifier.Private)]
	public Color? gradientEnd;

	// Token: 0x040068F8 RID: 26872
	[PublicizedFrom(EAccessModifier.Protected)]
	public UIBasicSprite.FillDirection fillDirection;

	// Token: 0x040068F9 RID: 26873
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool fillSpritePad;

	// Token: 0x040068FA RID: 26874
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool fillInvert;

	// Token: 0x040068FB RID: 26875
	[PublicizedFrom(EAccessModifier.Protected)]
	public float fillAmount;

	// Token: 0x040068FC RID: 26876
	[PublicizedFrom(EAccessModifier.Protected)]
	public UISprite sprite;
}
