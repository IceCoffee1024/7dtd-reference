using System;
using UnityEngine;

// Token: 0x02001172 RID: 4466
public class XUiTweenColor : XUiTweenAbs
{
	// Token: 0x1700106C RID: 4204
	// (get) Token: 0x06008CD6 RID: 36054 RVA: 0x0035B2D3 File Offset: 0x003594D3
	// (set) Token: 0x06008CD7 RID: 36055 RVA: 0x0035B2DB File Offset: 0x003594DB
	[XuiXmlAttribute("start", false)]
	public Color Start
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

	// Token: 0x1700106D RID: 4205
	// (get) Token: 0x06008CD8 RID: 36056 RVA: 0x0035B303 File Offset: 0x00359503
	// (set) Token: 0x06008CD9 RID: 36057 RVA: 0x0035B30B File Offset: 0x0035950B
	[XuiXmlAttribute("end", false)]
	public Color End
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

	// Token: 0x06008CDA RID: 36058 RVA: 0x0035B334 File Offset: 0x00359534
	[XuiXmlAttribute("play_to", false)]
	public void AttributePlayToEnd(Color _value)
	{
		if (this.tween == null)
		{
			return;
		}
		Color to = this.tween.to;
		if ((double)(Mathf.Abs(to.r - _value.r) + Mathf.Abs(to.g - _value.g) + Mathf.Abs(to.b - _value.b) + Mathf.Abs(to.a - _value.a)) < 0.002)
		{
			return;
		}
		base.Enabled = true;
		this.tween.tweenFactor = 0f;
		this.tween.SetStartToCurrentValue();
		this.End = _value;
		this.tween.PlayForward();
	}

	// Token: 0x06008CDB RID: 36059 RVA: 0x0035B3E8 File Offset: 0x003595E8
	public XUiTweenColor(XUiView _targetView)
		: base(_targetView)
	{
	}

	// Token: 0x06008CDC RID: 36060 RVA: 0x0035B407 File Offset: 0x00359607
	public override void CreateTween(GameObject _uiGameObject)
	{
		this.tween = _uiGameObject.AddMissingComponent<TweenColor>();
		this.tween.from = this.start;
		this.tween.to = this.end;
		base.setCommonTweenValues(this.tween);
	}

	// Token: 0x0400680F RID: 26639
	[PublicizedFrom(EAccessModifier.Private)]
	public TweenColor tween;

	// Token: 0x04006810 RID: 26640
	[PublicizedFrom(EAccessModifier.Private)]
	public Color start = Color.black;

	// Token: 0x04006811 RID: 26641
	[PublicizedFrom(EAccessModifier.Private)]
	public Color end = Color.white;
}
