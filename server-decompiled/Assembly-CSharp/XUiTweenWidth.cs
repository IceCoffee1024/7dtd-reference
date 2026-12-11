using System;
using UnityEngine;

// Token: 0x02001178 RID: 4472
public class XUiTweenWidth : XUiTweenAbs
{
	// Token: 0x17001078 RID: 4216
	// (get) Token: 0x06008D00 RID: 36096 RVA: 0x0035BA4C File Offset: 0x00359C4C
	// (set) Token: 0x06008D01 RID: 36097 RVA: 0x0035BA54 File Offset: 0x00359C54
	[XuiXmlAttribute("start", false)]
	public int Start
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

	// Token: 0x17001079 RID: 4217
	// (get) Token: 0x06008D02 RID: 36098 RVA: 0x0035BA7C File Offset: 0x00359C7C
	// (set) Token: 0x06008D03 RID: 36099 RVA: 0x0035BA84 File Offset: 0x00359C84
	[XuiXmlAttribute("end", false)]
	public int End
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

	// Token: 0x06008D04 RID: 36100 RVA: 0x0035BAAC File Offset: 0x00359CAC
	[XuiXmlAttribute("play_to", false)]
	public void AttributePlayToEnd(int _value)
	{
		if (this.tween == null)
		{
			return;
		}
		if (Mathf.Abs(this.tween.to - _value) < 1)
		{
			return;
		}
		base.Enabled = true;
		this.tween.tweenFactor = 0f;
		this.tween.SetStartToCurrentValue();
		this.End = _value;
		this.tween.PlayForward();
	}

	// Token: 0x06008D05 RID: 36101 RVA: 0x0035BB12 File Offset: 0x00359D12
	public XUiTweenWidth(XUiView _targetView)
		: base(_targetView)
	{
	}

	// Token: 0x06008D06 RID: 36102 RVA: 0x0035BB2B File Offset: 0x00359D2B
	public override void CreateTween(GameObject _uiGameObject)
	{
		this.tween = _uiGameObject.AddMissingComponent<TweenWidth>();
		this.tween.from = this.start;
		this.tween.to = this.end;
		base.setCommonTweenValues(this.tween);
	}

	// Token: 0x04006821 RID: 26657
	[PublicizedFrom(EAccessModifier.Private)]
	public TweenWidth tween;

	// Token: 0x04006822 RID: 26658
	[PublicizedFrom(EAccessModifier.Private)]
	public int start = 20;

	// Token: 0x04006823 RID: 26659
	[PublicizedFrom(EAccessModifier.Private)]
	public int end = 40;
}
