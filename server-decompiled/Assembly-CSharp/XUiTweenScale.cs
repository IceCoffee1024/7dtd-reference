using System;
using UnityEngine;

// Token: 0x02001177 RID: 4471
public class XUiTweenScale : XUiTweenAbs
{
	// Token: 0x17001076 RID: 4214
	// (get) Token: 0x06008CF9 RID: 36089 RVA: 0x0035B90C File Offset: 0x00359B0C
	// (set) Token: 0x06008CFA RID: 36090 RVA: 0x0035B914 File Offset: 0x00359B14
	[XuiXmlAttribute("start", false)]
	public Vector3 Start
	{
		get
		{
			return this.start;
		}
		set
		{
			this.start = value;
			if (this.tween != null)
			{
				this.tween.from = this.start;
			}
		}
	}

	// Token: 0x17001077 RID: 4215
	// (get) Token: 0x06008CFB RID: 36091 RVA: 0x0035B93C File Offset: 0x00359B3C
	// (set) Token: 0x06008CFC RID: 36092 RVA: 0x0035B944 File Offset: 0x00359B44
	[XuiXmlAttribute("end", false)]
	public Vector3 End
	{
		get
		{
			return this.end;
		}
		set
		{
			this.end = value;
			if (this.tween != null)
			{
				this.tween.to = this.end;
			}
		}
	}

	// Token: 0x06008CFD RID: 36093 RVA: 0x0035B96C File Offset: 0x00359B6C
	[XuiXmlAttribute("play_to", false)]
	public void AttributePlayToEnd(Vector3 _value)
	{
		if (this.tween == null)
		{
			return;
		}
		if ((double)(this.tween.to - _value).sqrMagnitude < 0.1)
		{
			return;
		}
		base.Enabled = true;
		this.tween.tweenFactor = 0f;
		this.tween.SetStartToCurrentValue();
		this.End = _value;
		this.tween.PlayForward();
	}

	// Token: 0x06008CFE RID: 36094 RVA: 0x0035B9E2 File Offset: 0x00359BE2
	public XUiTweenScale(XUiView _targetView)
		: base(_targetView)
	{
	}

	// Token: 0x06008CFF RID: 36095 RVA: 0x0035BA10 File Offset: 0x00359C10
	public override void CreateTween(GameObject _uiGameObject)
	{
		this.tween = _uiGameObject.AddMissingComponent<TweenScale>();
		this.tween.from = this.start;
		this.tween.to = this.end;
		base.setCommonTweenValues(this.tween);
	}

	// Token: 0x0400681E RID: 26654
	[PublicizedFrom(EAccessModifier.Private)]
	public TweenScale tween;

	// Token: 0x0400681F RID: 26655
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 start = Vector3.one;

	// Token: 0x04006820 RID: 26656
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 end = new Vector3(1.25f, 1.25f, 1f);
}
