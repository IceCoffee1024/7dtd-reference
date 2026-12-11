using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001186 RID: 4486
public abstract class XUiV_LabelBase : XUiView_WidgetBased
{
	// Token: 0x170010FC RID: 4348
	// (get) Token: 0x06008E67 RID: 36455 RVA: 0x0035F74D File Offset: 0x0035D94D
	// (set) Token: 0x06008E68 RID: 36456 RVA: 0x0035F755 File Offset: 0x0035D955
	public NGUIFont UIFont
	{
		get
		{
			return this.uiFont;
		}
		set
		{
			this.uiFont = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010FD RID: 4349
	// (get) Token: 0x06008E69 RID: 36457 RVA: 0x0035F764 File Offset: 0x0035D964
	// (set) Token: 0x06008E6A RID: 36458 RVA: 0x0035F76C File Offset: 0x0035D96C
	[XuiXmlAttribute("font_size", false)]
	public int FontSize
	{
		get
		{
			return this.fontSize;
		}
		set
		{
			this.fontSize = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010FE RID: 4350
	// (get) Token: 0x06008E6B RID: 36459 RVA: 0x0035F77B File Offset: 0x0035D97B
	// (set) Token: 0x06008E6C RID: 36460 RVA: 0x0035F783 File Offset: 0x0035D983
	[XuiXmlAttribute("spacing_x", false)]
	public int SpacingX
	{
		get
		{
			return this.spacingX;
		}
		set
		{
			if (value == this.spacingX)
			{
				return;
			}
			this.spacingX = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010FF RID: 4351
	// (get) Token: 0x06008E6D RID: 36461 RVA: 0x0035F79C File Offset: 0x0035D99C
	// (set) Token: 0x06008E6E RID: 36462 RVA: 0x0035F7A4 File Offset: 0x0035D9A4
	[XuiXmlAttribute("spacing_y", false)]
	public int SpacingY
	{
		get
		{
			return this.spacingY;
		}
		set
		{
			if (value == this.spacingY)
			{
				return;
			}
			this.spacingY = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001100 RID: 4352
	// (get) Token: 0x06008E6F RID: 36463 RVA: 0x0035F7BD File Offset: 0x0035D9BD
	// (set) Token: 0x06008E70 RID: 36464 RVA: 0x0035F7C5 File Offset: 0x0035D9C5
	[XuiXmlAttribute("effect", false)]
	public UILabel.Effect Effect
	{
		get
		{
			return this.effect;
		}
		set
		{
			this.effect = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001101 RID: 4353
	// (get) Token: 0x06008E71 RID: 36465 RVA: 0x0035F7D4 File Offset: 0x0035D9D4
	// (set) Token: 0x06008E72 RID: 36466 RVA: 0x0035F7DC File Offset: 0x0035D9DC
	[XuiXmlAttribute("effect_color", false)]
	public Color EffectColor
	{
		get
		{
			return this.effectColor;
		}
		set
		{
			this.effectColor = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001102 RID: 4354
	// (get) Token: 0x06008E73 RID: 36467 RVA: 0x0035F7EB File Offset: 0x0035D9EB
	// (set) Token: 0x06008E74 RID: 36468 RVA: 0x0035F7F3 File Offset: 0x0035D9F3
	[XuiXmlAttribute("effect_distance", false)]
	public Vector2 EffectDistance
	{
		get
		{
			return this.effectDistance;
		}
		set
		{
			this.effectDistance = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001103 RID: 4355
	// (get) Token: 0x06008E75 RID: 36469 RVA: 0x0035F802 File Offset: 0x0035DA02
	// (set) Token: 0x06008E76 RID: 36470 RVA: 0x0035F80A File Offset: 0x0035DA0A
	[XuiXmlAttribute("crispness", false)]
	public UILabel.Crispness Crispness
	{
		get
		{
			return this.crispness;
		}
		set
		{
			this.crispness = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001104 RID: 4356
	// (get) Token: 0x06008E77 RID: 36471 RVA: 0x0035F819 File Offset: 0x0035DA19
	// (set) Token: 0x06008E78 RID: 36472 RVA: 0x0035F821 File Offset: 0x0035DA21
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

	// Token: 0x17001105 RID: 4357
	// (get) Token: 0x06008E79 RID: 36473 RVA: 0x0035F83F File Offset: 0x0035DA3F
	// (set) Token: 0x06008E7A RID: 36474 RVA: 0x0035F84C File Offset: 0x0035DA4C
	public float Alpha
	{
		get
		{
			return this.color.a;
		}
		set
		{
			if (Mathf.Approximately(this.color.a, value))
			{
				return;
			}
			this.color.a = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001106 RID: 4358
	// (get) Token: 0x06008E7B RID: 36475 RVA: 0x0035F874 File Offset: 0x0035DA74
	// (set) Token: 0x06008E7C RID: 36476 RVA: 0x0035F87C File Offset: 0x0035DA7C
	[XuiXmlAttribute("justify", false)]
	public NGUIText.Alignment Alignment
	{
		get
		{
			return this.alignment;
		}
		set
		{
			if (this.alignment == value)
			{
				return;
			}
			this.alignment = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001107 RID: 4359
	// (get) Token: 0x06008E7D RID: 36477 RVA: 0x0035F895 File Offset: 0x0035DA95
	// (set) Token: 0x06008E7E RID: 36478 RVA: 0x0035F89D File Offset: 0x0035DA9D
	[XuiXmlAttribute("upper_case", false)]
	public bool UpperCase
	{
		get
		{
			return this.upperCase;
		}
		set
		{
			if (this.upperCase == value)
			{
				return;
			}
			this.upperCase = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001108 RID: 4360
	// (get) Token: 0x06008E7F RID: 36479 RVA: 0x0035F8B6 File Offset: 0x0035DAB6
	// (set) Token: 0x06008E80 RID: 36480 RVA: 0x0035F8BE File Offset: 0x0035DABE
	[XuiXmlAttribute("lower_case", false)]
	public bool LowerCase
	{
		get
		{
			return this.lowerCase;
		}
		set
		{
			if (this.lowerCase == value)
			{
				return;
			}
			this.lowerCase = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001109 RID: 4361
	// (get) Token: 0x06008E81 RID: 36481 RVA: 0x0035F8D7 File Offset: 0x0035DAD7
	// (set) Token: 0x06008E82 RID: 36482 RVA: 0x0035F8DF File Offset: 0x0035DADF
	[XuiXmlAttribute("support_bb_code", false)]
	public bool SupportBbCode
	{
		get
		{
			return this.supportBbCode;
		}
		set
		{
			if (this.supportBbCode == value)
			{
				return;
			}
			this.supportBbCode = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700110A RID: 4362
	// (get) Token: 0x06008E83 RID: 36483 RVA: 0x0035F8F8 File Offset: 0x0035DAF8
	public Vector2 PrintedSize
	{
		get
		{
			return this.label.printedSize;
		}
	}

	// Token: 0x06008E84 RID: 36484 RVA: 0x0035F905 File Offset: 0x0035DB05
	public XUiV_LabelBase(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	// Token: 0x06008E85 RID: 36485 RVA: 0x0035F932 File Offset: 0x0035DB32
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void createComponents(GameObject _go)
	{
		_go.AddComponent<UILabel>();
	}

	// Token: 0x06008E86 RID: 36486 RVA: 0x0035F93C File Offset: 0x0035DB3C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void captureComponents()
	{
		base.captureComponents();
		this.widget = (this.label = this.uiTransform.GetComponent<UILabel>());
	}

	// Token: 0x06008E87 RID: 36487 RVA: 0x0035F96C File Offset: 0x0035DB6C
	public override void InitView()
	{
		if (this.supportUrls)
		{
			base.EventOnPress = true;
			base.EventOnHover = true;
			this.controller.OnPress += delegate(XUiController _, int _)
			{
				LabelUrlUtils.HandleLabelUrlClick(this, this.label, this.supportedUrlTypes);
			};
		}
		base.InitView();
		this.label.symbolDepth = this.depth + 1;
		this.updateData();
	}

	// Token: 0x06008E88 RID: 36488 RVA: 0x0035F9C5 File Offset: 0x0035DBC5
	public override void SetDefaults(XUiController _parent)
	{
		base.SetDefaults(_parent);
		this.Alignment = NGUIText.Alignment.Left;
		this.FontSize = 16;
	}

	// Token: 0x06008E89 RID: 36489 RVA: 0x0035F9DD File Offset: 0x0035DBDD
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnHover(bool _isOver)
	{
		if (!this.supportUrls)
		{
			base.OnHover(_isOver);
			return;
		}
		if (!_isOver)
		{
			base.ToolTip = "";
			this.hadTooltipTextFromUrlHover = false;
		}
		else
		{
			this.updateUrlTooltip();
		}
		base.OnHover(_isOver);
	}

	// Token: 0x06008E8A RID: 36490 RVA: 0x0035FA14 File Offset: 0x0035DC14
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateUrlTooltip()
	{
		bool flag;
		string text;
		LabelUrlUtils.HandleLabelUrlHover(this, this.label, this.supportedUrlTypes, out flag, out text);
		if (!flag)
		{
			if (this.hadTooltipTextFromUrlHover)
			{
				base.ToolTip = "";
				this.hadTooltipTextFromUrlHover = false;
				return;
			}
		}
		else
		{
			if (!string.IsNullOrEmpty(text))
			{
				base.ToolTip = text;
				this.hadTooltipTextFromUrlHover = true;
				return;
			}
			if (this.hadTooltipTextFromUrlHover)
			{
				base.ToolTip = "";
				this.hadTooltipTextFromUrlHover = false;
			}
		}
	}

	// Token: 0x06008E8B RID: 36491 RVA: 0x0035FA86 File Offset: 0x0035DC86
	public override void Update(float _dt)
	{
		if (this.isOver)
		{
			this.updateUrlTooltip();
		}
		base.Update(_dt);
	}

	// Token: 0x06008E8C RID: 36492 RVA: 0x0035FAA0 File Offset: 0x0035DCA0
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateData()
	{
		if (this.uiFont != null)
		{
			this.label.font = this.uiFont;
		}
		this.label.fontSize = this.fontSize;
		this.label.supportEncoding = this.supportBbCode;
		this.label.color = this.color;
		this.label.alignment = this.alignment;
		this.label.keepCrispWhenShrunk = this.crispness;
		this.label.effectStyle = this.effect;
		this.label.effectColor = this.effectColor;
		this.label.effectDistance = this.effectDistance;
		this.label.spacingX = this.spacingX;
		this.label.spacingY = this.spacingY;
		base.updateData();
	}

	// Token: 0x06008E8D RID: 36493 RVA: 0x0035FB7C File Offset: 0x0035DD7C
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual string getFormattedText(string _text)
	{
		if (this.upperCase)
		{
			_text = _text.ToUpperWithUserLocale();
		}
		else if (this.lowerCase)
		{
			_text = _text.ToLowerWithUserLocale();
		}
		return _text;
	}

	// Token: 0x06008E8E RID: 36494 RVA: 0x0035FBA1 File Offset: 0x0035DDA1
	public void BindToUiInput(UIInput _input)
	{
		_input.label = this.label;
	}

	// Token: 0x06008E8F RID: 36495 RVA: 0x0035FBAF File Offset: 0x0035DDAF
	[XuiXmlAttribute("font_face", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeFontFace(string _value)
	{
		this.UIFont = this.xui.GetUIFontByName(_value, false);
		if (this.UIFont == null)
		{
			Log.Warning("[XUi] Label: Font not found: '" + _value + "', hierarchy: " + base.GetXuiHierarchy());
		}
	}

	// Token: 0x06008E90 RID: 36496 RVA: 0x0035FBF0 File Offset: 0x0035DDF0
	[XuiXmlAttribute("support_urls", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeSupportUrls(string _value)
	{
		if (_value.EqualsCaseInsensitive("false"))
		{
			this.supportUrls = false;
			return;
		}
		this.supportUrls = true;
		if (_value.EqualsCaseInsensitive("true"))
		{
			this.supportedUrlTypes = new HashSet<string> { "HTTP" };
			return;
		}
		this.supportedUrlTypes = new HashSet<string>(_value.Split(",", StringSplitOptions.None));
	}

	// Token: 0x040068BF RID: 26815
	[PublicizedFrom(EAccessModifier.Protected)]
	public UILabel label;

	// Token: 0x040068C0 RID: 26816
	[PublicizedFrom(EAccessModifier.Protected)]
	public NGUIFont uiFont;

	// Token: 0x040068C1 RID: 26817
	[PublicizedFrom(EAccessModifier.Protected)]
	public int fontSize;

	// Token: 0x040068C2 RID: 26818
	[PublicizedFrom(EAccessModifier.Protected)]
	public int spacingX = 1;

	// Token: 0x040068C3 RID: 26819
	[PublicizedFrom(EAccessModifier.Protected)]
	public int spacingY;

	// Token: 0x040068C4 RID: 26820
	[PublicizedFrom(EAccessModifier.Protected)]
	public UILabel.Effect effect;

	// Token: 0x040068C5 RID: 26821
	[PublicizedFrom(EAccessModifier.Protected)]
	public Color effectColor = new Color32(0, 0, 0, 80);

	// Token: 0x040068C6 RID: 26822
	[PublicizedFrom(EAccessModifier.Protected)]
	public Vector2 effectDistance;

	// Token: 0x040068C7 RID: 26823
	[PublicizedFrom(EAccessModifier.Protected)]
	public UILabel.Crispness crispness;

	// Token: 0x040068C8 RID: 26824
	[PublicizedFrom(EAccessModifier.Protected)]
	public Color color;

	// Token: 0x040068C9 RID: 26825
	[PublicizedFrom(EAccessModifier.Protected)]
	public NGUIText.Alignment alignment;

	// Token: 0x040068CA RID: 26826
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool upperCase;

	// Token: 0x040068CB RID: 26827
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool lowerCase;

	// Token: 0x040068CC RID: 26828
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool supportBbCode = true;

	// Token: 0x040068CD RID: 26829
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool supportUrls;

	// Token: 0x040068CE RID: 26830
	[PublicizedFrom(EAccessModifier.Protected)]
	public HashSet<string> supportedUrlTypes;

	// Token: 0x040068CF RID: 26831
	[PublicizedFrom(EAccessModifier.Private)]
	public bool hadTooltipTextFromUrlHover;
}
