using System;
using UnityEngine;

// Token: 0x02001173 RID: 4467
public class XUiTweenFill : XUiTweenAbs
{
	// Token: 0x1700106E RID: 4206
	// (get) Token: 0x06008CDD RID: 36061 RVA: 0x0035B443 File Offset: 0x00359643
	// (set) Token: 0x06008CDE RID: 36062 RVA: 0x0035B44B File Offset: 0x0035964B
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

	// Token: 0x1700106F RID: 4207
	// (get) Token: 0x06008CDF RID: 36063 RVA: 0x0035B478 File Offset: 0x00359678
	// (set) Token: 0x06008CE0 RID: 36064 RVA: 0x0035B480 File Offset: 0x00359680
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

	// Token: 0x06008CE1 RID: 36065 RVA: 0x0035B4B0 File Offset: 0x003596B0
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

	// Token: 0x06008CE2 RID: 36066 RVA: 0x0035B51F File Offset: 0x0035971F
	public XUiTweenFill(XUiView _targetView)
		: base(_targetView)
	{
	}

	// Token: 0x06008CE3 RID: 36067 RVA: 0x0035B533 File Offset: 0x00359733
	public override void CreateTween(GameObject _uiGameObject)
	{
		this.tween = _uiGameObject.AddMissingComponent<TweenFill>();
		this.tween.from = this.start;
		this.tween.to = this.end;
		base.setCommonTweenValues(this.tween);
	}

	// Token: 0x04006812 RID: 26642
	[PublicizedFrom(EAccessModifier.Private)]
	public TweenFill tween;

	// Token: 0x04006813 RID: 26643
	[PublicizedFrom(EAccessModifier.Private)]
	public float start;

	// Token: 0x04006814 RID: 26644
	[PublicizedFrom(EAccessModifier.Private)]
	public float end = 1f;
}
