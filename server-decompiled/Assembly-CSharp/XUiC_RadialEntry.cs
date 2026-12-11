using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02001029 RID: 4137
[Preserve]
public class XUiC_RadialEntry : XUiController
{
	// Token: 0x0600820C RID: 33292 RVA: 0x00318E90 File Offset: 0x00317090
	public override void Init()
	{
		base.Init();
		XUiController childById = base.GetChildById("icon");
		XUiController childById2 = base.GetChildById("background");
		XUiController childById3 = base.GetChildById("text");
		this.icon = childById.ViewComponent as XUiV_Sprite;
		this.background = childById2.ViewComponent as XUiV_Sprite;
		if (childById3 != null)
		{
			this.text = childById3.ViewComponent as XUiV_Label;
		}
		if (this.background != null)
		{
			this.backgroundColor = this.background.Color;
		}
	}

	// Token: 0x0600820D RID: 33293 RVA: 0x00318F16 File Offset: 0x00317116
	public void SetHighlighted(bool _highlighted)
	{
		this.background.Color = (_highlighted ? this.highlightColor : this.backgroundColor);
	}

	// Token: 0x0600820E RID: 33294 RVA: 0x00318F34 File Offset: 0x00317134
	public void SetSprite(string _sprite, Color _color)
	{
		this.icon.SpriteName = _sprite;
		this.icon.Color = _color;
	}

	// Token: 0x0600820F RID: 33295 RVA: 0x00318F4E File Offset: 0x0031714E
	public void SetText(string _text)
	{
		if (this.text != null)
		{
			this.text.Text = _text;
			this.text.IsVisible = _text != "";
		}
	}

	// Token: 0x06008210 RID: 33296 RVA: 0x00318F7A File Offset: 0x0031717A
	public void SetAtlas(string _atlas)
	{
		this.icon.UIAtlas = _atlas;
	}

	// Token: 0x06008211 RID: 33297 RVA: 0x00318F88 File Offset: 0x00317188
	public void ResetScale()
	{
		this.SetScale(1f, true);
	}

	// Token: 0x06008212 RID: 33298 RVA: 0x00318F98 File Offset: 0x00317198
	public void SetScale(float _scale, bool _instant = false)
	{
		float num = (_instant ? 0f : 0.15f);
		TweenScale.Begin(this.viewComponent.UiTransform.gameObject, num, Vector3.one * _scale);
	}

	// Token: 0x06008213 RID: 33299 RVA: 0x00318FD8 File Offset: 0x003171D8
	public override bool ParseAttribute(string _name, string _value)
	{
		bool flag = base.ParseAttribute(_name, _value);
		if (!flag && _name.EqualsCaseInsensitive("highlight_color"))
		{
			this.highlightColor = StringParsers.ParseColor32(_value);
			return true;
		}
		return flag;
	}

	// Token: 0x0400607D RID: 24701
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Sprite icon;

	// Token: 0x0400607E RID: 24702
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Sprite background;

	// Token: 0x0400607F RID: 24703
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Label text;

	// Token: 0x04006080 RID: 24704
	[PublicizedFrom(EAccessModifier.Private)]
	public Color backgroundColor;

	// Token: 0x04006081 RID: 24705
	[PublicizedFrom(EAccessModifier.Private)]
	public Color highlightColor;

	// Token: 0x04006082 RID: 24706
	public string SelectionText;

	// Token: 0x04006083 RID: 24707
	public int MenuItemIndex;

	// Token: 0x04006084 RID: 24708
	public int CommandIndex;
}
