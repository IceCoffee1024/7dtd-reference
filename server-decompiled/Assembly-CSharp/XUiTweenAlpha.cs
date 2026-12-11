using System;
using UnityEngine;

// Token: 0x02001171 RID: 4465
public class XUiTweenAlpha : XUiTweenAbs
{
	// Token: 0x1700106A RID: 4202
	// (get) Token: 0x06008CCF RID: 36047 RVA: 0x0035B1A9 File Offset: 0x003593A9
	// (set) Token: 0x06008CD0 RID: 36048 RVA: 0x0035B1B1 File Offset: 0x003593B1
	[XuiXmlAttribute("start", false)]
	public float Start
	{
		get
		{
			return this.start;
		}
		set
		{
			this.start = Mathf.Clamp01(value);
			if (this.tween != null)
			{
				this.tween.from = this.start;
			}
		}
	}

	// Token: 0x1700106B RID: 4203
	// (get) Token: 0x06008CD1 RID: 36049 RVA: 0x0035B1DE File Offset: 0x003593DE
	// (set) Token: 0x06008CD2 RID: 36050 RVA: 0x0035B1E6 File Offset: 0x003593E6
	[XuiXmlAttribute("end", false)]
	public float End
	{
		get
		{
			return this.end;
		}
		set
		{
			this.end = Mathf.Clamp01(value);
			if (this.tween != null)
			{
				this.tween.to = this.end;
			}
		}
	}

	// Token: 0x06008CD3 RID: 36051 RVA: 0x0035B214 File Offset: 0x00359414
	[XuiXmlAttribute("play_to", false)]
	public void AttributePlayToEnd(float _value)
	{
		if (this.tween == null)
		{
			return;
		}
		if ((double)Mathf.Abs(this.tween.to - _value) < 0.0001)
		{
			return;
		}
		base.Enabled = true;
		this.tween.tweenFactor = 0f;
		this.tween.SetStartToCurrentValue();
		this.End = _value;
		this.tween.PlayForward();
	}

	// Token: 0x06008CD4 RID: 36052 RVA: 0x0035B283 File Offset: 0x00359483
	public XUiTweenAlpha(XUiView _targetView)
		: base(_targetView)
	{
	}

	// Token: 0x06008CD5 RID: 36053 RVA: 0x0035B297 File Offset: 0x00359497
	public override void CreateTween(GameObject _uiGameObject)
	{
		this.tween = _uiGameObject.AddMissingComponent<TweenAlpha>();
		this.tween.from = this.start;
		this.tween.to = this.end;
		base.setCommonTweenValues(this.tween);
	}

	// Token: 0x0400680C RID: 26636
	[PublicizedFrom(EAccessModifier.Private)]
	public TweenAlpha tween;

	// Token: 0x0400680D RID: 26637
	[PublicizedFrom(EAccessModifier.Private)]
	public float start;

	// Token: 0x0400680E RID: 26638
	[PublicizedFrom(EAccessModifier.Private)]
	public float end = 1f;
}
