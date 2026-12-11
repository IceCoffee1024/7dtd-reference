using System;
using UnityEngine;

// Token: 0x0200117D RID: 4477
public class XUiV_Button : XUiV_ImageBased
{
	// Token: 0x06008DD0 RID: 36304 RVA: 0x0035DF9C File Offset: 0x0035C19C
	public XUiV_Button(XUi _xui, string _id)
		: base(_xui, _id)
	{
		base.UseSelectionBox = false;
	}

	// Token: 0x170010CA RID: 4298
	// (get) Token: 0x06008DD1 RID: 36305 RVA: 0x0035E047 File Offset: 0x0035C247
	// (set) Token: 0x06008DD2 RID: 36306 RVA: 0x0035E04F File Offset: 0x0035C24F
	[XuiXmlAttribute("atlas", false)]
	public string UIAtlas
	{
		get
		{
			return this.uiAtlas;
		}
		set
		{
			this.uiAtlas = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010CB RID: 4299
	// (get) Token: 0x06008DD3 RID: 36307 RVA: 0x0035E05E File Offset: 0x0035C25E
	// (set) Token: 0x06008DD4 RID: 36308 RVA: 0x0035E066 File Offset: 0x0035C266
	public string DefaultSpriteName
	{
		get
		{
			return this.defaultSpriteName;
		}
		set
		{
			this.defaultSpriteName = value;
			base.SetDirty();
			this.updateCurrentSprite();
		}
	}

	// Token: 0x170010CC RID: 4300
	// (get) Token: 0x06008DD5 RID: 36309 RVA: 0x0035E07B File Offset: 0x0035C27B
	// (set) Token: 0x06008DD6 RID: 36310 RVA: 0x0035E083 File Offset: 0x0035C283
	public Color DefaultSpriteColor
	{
		get
		{
			return this.defaultSpriteColor;
		}
		set
		{
			this.defaultSpriteColor = value;
			base.SetDirty();
			this.updateCurrentSprite();
		}
	}

	// Token: 0x170010CD RID: 4301
	// (get) Token: 0x06008DD7 RID: 36311 RVA: 0x0035E098 File Offset: 0x0035C298
	// (set) Token: 0x06008DD8 RID: 36312 RVA: 0x0035E0B9 File Offset: 0x0035C2B9
	[XuiXmlAttribute("hoversprite", false)]
	public string HoverSpriteName
	{
		get
		{
			if (!(this.hoverSpriteName == ""))
			{
				return this.hoverSpriteName;
			}
			return this.defaultSpriteName;
		}
		set
		{
			this.hoverSpriteName = value;
			base.SetDirty();
			this.updateCurrentSprite();
		}
	}

	// Token: 0x170010CE RID: 4302
	// (get) Token: 0x06008DD9 RID: 36313 RVA: 0x0035E0CE File Offset: 0x0035C2CE
	// (set) Token: 0x06008DDA RID: 36314 RVA: 0x0035E0D6 File Offset: 0x0035C2D6
	[XuiXmlAttribute("hovercolor", false)]
	public Color HoverSpriteColor
	{
		get
		{
			return this.hoverSpriteColor;
		}
		set
		{
			this.hoverSpriteColor = value;
			base.SetDirty();
			this.updateCurrentSprite();
		}
	}

	// Token: 0x170010CF RID: 4303
	// (get) Token: 0x06008DDB RID: 36315 RVA: 0x0035E0EB File Offset: 0x0035C2EB
	// (set) Token: 0x06008DDC RID: 36316 RVA: 0x0035E10C File Offset: 0x0035C30C
	[XuiXmlAttribute("selectedsprite", false)]
	public string SelectedSpriteName
	{
		get
		{
			if (!(this.selectedSpriteName == ""))
			{
				return this.selectedSpriteName;
			}
			return this.defaultSpriteName;
		}
		set
		{
			this.selectedSpriteName = value;
			base.SetDirty();
			this.updateCurrentSprite();
		}
	}

	// Token: 0x170010D0 RID: 4304
	// (get) Token: 0x06008DDD RID: 36317 RVA: 0x0035E121 File Offset: 0x0035C321
	// (set) Token: 0x06008DDE RID: 36318 RVA: 0x0035E129 File Offset: 0x0035C329
	[XuiXmlAttribute("selectedcolor", false)]
	public Color SelectedSpriteColor
	{
		get
		{
			return this.selectedSpriteColor;
		}
		set
		{
			this.selectedSpriteColor = value;
			base.SetDirty();
			this.updateCurrentSprite();
		}
	}

	// Token: 0x170010D1 RID: 4305
	// (get) Token: 0x06008DDF RID: 36319 RVA: 0x0035E13E File Offset: 0x0035C33E
	// (set) Token: 0x06008DE0 RID: 36320 RVA: 0x0035E15F File Offset: 0x0035C35F
	[XuiXmlAttribute("disabledsprite", false)]
	public string DisabledSpriteName
	{
		get
		{
			if (!(this.disabledSpriteName == ""))
			{
				return this.disabledSpriteName;
			}
			return this.defaultSpriteName;
		}
		set
		{
			this.disabledSpriteName = value;
			base.SetDirty();
			this.updateCurrentSprite();
		}
	}

	// Token: 0x170010D2 RID: 4306
	// (get) Token: 0x06008DE1 RID: 36321 RVA: 0x0035E174 File Offset: 0x0035C374
	// (set) Token: 0x06008DE2 RID: 36322 RVA: 0x0035E17C File Offset: 0x0035C37C
	[XuiXmlAttribute("disabledcolor", false)]
	public Color DisabledSpriteColor
	{
		get
		{
			return this.disabledSpriteColor;
		}
		set
		{
			this.disabledSpriteColor = value;
			base.SetDirty();
			this.updateCurrentSprite();
		}
	}

	// Token: 0x170010D3 RID: 4307
	// (get) Token: 0x06008DE3 RID: 36323 RVA: 0x0035E191 File Offset: 0x0035C391
	// (set) Token: 0x06008DE4 RID: 36324 RVA: 0x0035E199 File Offset: 0x0035C399
	[XuiXmlAttribute("manualcolors", false)]
	public bool ManualColors
	{
		get
		{
			return this.manualColors;
		}
		set
		{
			if (value == this.manualColors)
			{
				return;
			}
			this.manualColors = value;
			base.SetDirty();
			this.updateCurrentSprite();
		}
	}

	// Token: 0x170010D4 RID: 4308
	// (get) Token: 0x06008DE5 RID: 36325 RVA: 0x0035E1B8 File Offset: 0x0035C3B8
	// (set) Token: 0x06008DE6 RID: 36326 RVA: 0x0035E1C0 File Offset: 0x0035C3C0
	public Color CurrentColor
	{
		get
		{
			return this.currentColor;
		}
		set
		{
			this.currentColor = value;
			base.SetDirty();
			this.colorDirty = true;
		}
	}

	// Token: 0x170010D5 RID: 4309
	// (get) Token: 0x06008DE7 RID: 36327 RVA: 0x0035E1D6 File Offset: 0x0035C3D6
	// (set) Token: 0x06008DE8 RID: 36328 RVA: 0x0035E1DE File Offset: 0x0035C3DE
	public string CurrentSpriteName
	{
		get
		{
			return this.currentSpriteName;
		}
		set
		{
			if (value == this.currentSpriteName)
			{
				return;
			}
			this.currentSpriteName = value;
			base.SetDirty();
			this.colorDirty = true;
		}
	}

	// Token: 0x170010D6 RID: 4310
	// (get) Token: 0x06008DE9 RID: 36329 RVA: 0x0035E203 File Offset: 0x0035C403
	// (set) Token: 0x06008DEA RID: 36330 RVA: 0x0035E20B File Offset: 0x0035C40B
	[XuiXmlAttribute("selected", false)]
	public bool Selected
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
			base.SetDirty();
			this.updateCurrentSprite();
		}
	}

	// Token: 0x170010D7 RID: 4311
	// (get) Token: 0x06008DEB RID: 36331 RVA: 0x0035E22A File Offset: 0x0035C42A
	// (set) Token: 0x06008DEC RID: 36332 RVA: 0x0035E232 File Offset: 0x0035C432
	[XuiXmlAttribute("hoverscale", false)]
	public float HoverScale
	{
		get
		{
			return this.hoverScale;
		}
		set
		{
			this.hoverScale = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010D8 RID: 4312
	// (set) Token: 0x06008DED RID: 36333 RVA: 0x0035E244 File Offset: 0x0035C444
	public override bool Enabled
	{
		set
		{
			bool enabled = this.enabled;
			base.Enabled = value;
			if (value != enabled)
			{
				this.updateCurrentSprite();
				if (!value)
				{
					TweenScale tweenScale = this.tweenScale;
					if (tweenScale != null)
					{
						tweenScale.PlayReverse();
					}
				}
				if (!this.gamepadSelectableSetFromAttributes)
				{
					base.IsNavigatable = value;
				}
			}
		}
	}

	// Token: 0x06008DEE RID: 36334 RVA: 0x0035E28C File Offset: 0x0035C48C
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateCurrentSprite()
	{
		if (!this.Enabled)
		{
			if (!this.manualColors)
			{
				this.CurrentColor = this.disabledSpriteColor;
			}
			this.CurrentSpriteName = this.DisabledSpriteName;
			return;
		}
		if (this.Selected)
		{
			if (!this.manualColors)
			{
				this.CurrentColor = this.selectedSpriteColor;
			}
			this.CurrentSpriteName = this.SelectedSpriteName;
			return;
		}
		if (!this.manualColors)
		{
			this.CurrentColor = (this.isOver ? this.hoverSpriteColor : this.defaultSpriteColor);
		}
		this.CurrentSpriteName = (this.isOver ? this.HoverSpriteName : this.DefaultSpriteName);
	}

	// Token: 0x06008DEF RID: 36335 RVA: 0x0035E32B File Offset: 0x0035C52B
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void createComponents(GameObject _go)
	{
		_go.AddComponent<UISprite>();
		_go.AddComponent<TweenScale>().enabled = false;
	}

	// Token: 0x06008DF0 RID: 36336 RVA: 0x0035E340 File Offset: 0x0035C540
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void captureComponents()
	{
		base.captureComponents();
		this.widget = (this.sprite = this.uiTransform.GetComponent<UISprite>());
		this.tweenScale = this.uiTransform.GetComponent<TweenScale>();
	}

	// Token: 0x06008DF1 RID: 36337 RVA: 0x0035E37E File Offset: 0x0035C57E
	public override void InitView()
	{
		base.EventOnPress = true;
		base.EventOnHover = true;
		base.InitView();
		this.updateData();
		this.Enabled = true;
	}

	// Token: 0x06008DF2 RID: 36338 RVA: 0x0035E3A1 File Offset: 0x0035C5A1
	public override void Update(float _dt)
	{
		if (this.isOver && !base.UiTransformIsHovered)
		{
			this.OnHover(false);
		}
		base.Update(_dt);
	}

	// Token: 0x06008DF3 RID: 36339 RVA: 0x0035E3C4 File Offset: 0x0035C5C4
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateData()
	{
		this.sprite.spriteName = this.currentSpriteName;
		this.sprite.atlas = this.xui.GetAtlasByName(this.uiAtlas, this.currentSpriteName);
		this.sprite.color = base.opacityModColor(this.currentColor);
		if (!Mathf.Approximately(this.hoverScale, 1f))
		{
			this.tweenScale.from = Vector3.one;
			this.tweenScale.to = Vector3.one * this.hoverScale;
			this.tweenScale.duration = this.hoverDuration;
		}
		this.sprite.centerType = UIBasicSprite.AdvancedType.Sliced;
		this.sprite.type = this.type;
		this.sprite.flip = this.flip;
		base.updateData();
	}

	// Token: 0x06008DF4 RID: 36340 RVA: 0x0035E49D File Offset: 0x0035C69D
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnHover(bool _isOver)
	{
		base.OnHover(_isOver);
		this.updateCurrentSprite();
		if (this.Enabled && !Mathf.Approximately(this.hoverScale, 1f))
		{
			this.tweenScale.Play(_isOver);
		}
	}

	// Token: 0x06008DF5 RID: 36341 RVA: 0x0035E4D2 File Offset: 0x0035C6D2
	public override void OnOpen()
	{
		base.OnOpen();
		this.updateCurrentSprite();
		this.uiTransform.localScale = Vector3.one;
	}

	// Token: 0x06008DF6 RID: 36342 RVA: 0x0035E4F0 File Offset: 0x0035C6F0
	[XuiXmlAttribute("sprite", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeSprite(string _value)
	{
		this.DefaultSpriteName = _value;
		this.CurrentSpriteName = _value;
	}

	// Token: 0x06008DF7 RID: 36343 RVA: 0x0035E500 File Offset: 0x0035C700
	[XuiXmlAttribute("defaultcolor", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeSprite(Color _value)
	{
		this.DefaultSpriteColor = _value;
		this.CurrentColor = this.defaultSpriteColor;
	}

	// Token: 0x0400687C RID: 26748
	[PublicizedFrom(EAccessModifier.Protected)]
	public string uiAtlas = string.Empty;

	// Token: 0x0400687D RID: 26749
	[PublicizedFrom(EAccessModifier.Protected)]
	public UISprite sprite;

	// Token: 0x0400687E RID: 26750
	[PublicizedFrom(EAccessModifier.Protected)]
	public string defaultSpriteName = string.Empty;

	// Token: 0x0400687F RID: 26751
	[PublicizedFrom(EAccessModifier.Protected)]
	public string hoverSpriteName = string.Empty;

	// Token: 0x04006880 RID: 26752
	[PublicizedFrom(EAccessModifier.Protected)]
	public string selectedSpriteName = string.Empty;

	// Token: 0x04006881 RID: 26753
	[PublicizedFrom(EAccessModifier.Protected)]
	public string disabledSpriteName = string.Empty;

	// Token: 0x04006882 RID: 26754
	[PublicizedFrom(EAccessModifier.Protected)]
	public Color defaultSpriteColor = Color.white;

	// Token: 0x04006883 RID: 26755
	[PublicizedFrom(EAccessModifier.Protected)]
	public Color hoverSpriteColor = Color.white;

	// Token: 0x04006884 RID: 26756
	[PublicizedFrom(EAccessModifier.Protected)]
	public Color selectedSpriteColor = Color.white;

	// Token: 0x04006885 RID: 26757
	[PublicizedFrom(EAccessModifier.Protected)]
	public Color disabledSpriteColor = Color.white;

	// Token: 0x04006886 RID: 26758
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool manualColors;

	// Token: 0x04006887 RID: 26759
	[PublicizedFrom(EAccessModifier.Protected)]
	public Color currentColor = Color.white;

	// Token: 0x04006888 RID: 26760
	[PublicizedFrom(EAccessModifier.Protected)]
	public string currentSpriteName = string.Empty;

	// Token: 0x04006889 RID: 26761
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool selected;

	// Token: 0x0400688A RID: 26762
	[PublicizedFrom(EAccessModifier.Private)]
	public bool lastVisible;

	// Token: 0x0400688B RID: 26763
	[PublicizedFrom(EAccessModifier.Private)]
	public bool colorDirty;

	// Token: 0x0400688C RID: 26764
	[PublicizedFrom(EAccessModifier.Private)]
	public float hoverScale = 1f;

	// Token: 0x0400688D RID: 26765
	[PublicizedFrom(EAccessModifier.Private)]
	public float hoverDuration = 0.25f;

	// Token: 0x0400688E RID: 26766
	[PublicizedFrom(EAccessModifier.Private)]
	public TweenScale tweenScale;
}
