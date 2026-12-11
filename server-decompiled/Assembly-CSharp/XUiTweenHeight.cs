using System;
using UnityEngine;

// Token: 0x02001174 RID: 4468
public class XUiTweenHeight : XUiTweenAbs
{
	// Token: 0x17001070 RID: 4208
	// (get) Token: 0x06008CE4 RID: 36068 RVA: 0x0035B56F File Offset: 0x0035976F
	// (set) Token: 0x06008CE5 RID: 36069 RVA: 0x0035B577 File Offset: 0x00359777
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

	// Token: 0x17001071 RID: 4209
	// (get) Token: 0x06008CE6 RID: 36070 RVA: 0x0035B59F File Offset: 0x0035979F
	// (set) Token: 0x06008CE7 RID: 36071 RVA: 0x0035B5A7 File Offset: 0x003597A7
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

	// Token: 0x06008CE8 RID: 36072 RVA: 0x0035B5D0 File Offset: 0x003597D0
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

	// Token: 0x06008CE9 RID: 36073 RVA: 0x0035B636 File Offset: 0x00359836
	public XUiTweenHeight(XUiView _targetView)
		: base(_targetView)
	{
	}

	// Token: 0x06008CEA RID: 36074 RVA: 0x0035B64F File Offset: 0x0035984F
	public override void CreateTween(GameObject _uiGameObject)
	{
		this.tween = _uiGameObject.AddMissingComponent<TweenHeight>();
		this.tween.from = this.start;
		this.tween.to = this.end;
		base.setCommonTweenValues(this.tween);
	}

	// Token: 0x04006815 RID: 26645
	[PublicizedFrom(EAccessModifier.Private)]
	public TweenHeight tween;

	// Token: 0x04006816 RID: 26646
	[PublicizedFrom(EAccessModifier.Private)]
	public int start = 20;

	// Token: 0x04006817 RID: 26647
	[PublicizedFrom(EAccessModifier.Private)]
	public int end = 40;
}
