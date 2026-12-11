using System;
using UnityEngine;

// Token: 0x02001175 RID: 4469
public class XUiTweenPosition : XUiTweenAbs
{
	// Token: 0x17001072 RID: 4210
	// (get) Token: 0x06008CEB RID: 36075 RVA: 0x0035B68B File Offset: 0x0035988B
	// (set) Token: 0x06008CEC RID: 36076 RVA: 0x0035B693 File Offset: 0x00359893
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

	// Token: 0x17001073 RID: 4211
	// (get) Token: 0x06008CED RID: 36077 RVA: 0x0035B6BB File Offset: 0x003598BB
	// (set) Token: 0x06008CEE RID: 36078 RVA: 0x0035B6C3 File Offset: 0x003598C3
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

	// Token: 0x06008CEF RID: 36079 RVA: 0x0035B6EC File Offset: 0x003598EC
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

	// Token: 0x06008CF0 RID: 36080 RVA: 0x0035B762 File Offset: 0x00359962
	public XUiTweenPosition(XUiView _targetView)
		: base(_targetView)
	{
	}

	// Token: 0x06008CF1 RID: 36081 RVA: 0x0035B790 File Offset: 0x00359990
	public override void CreateTween(GameObject _uiGameObject)
	{
		this.tween = _uiGameObject.AddMissingComponent<TweenPosition>();
		this.tween.from = this.start;
		this.tween.to = this.end;
		base.setCommonTweenValues(this.tween);
	}

	// Token: 0x04006818 RID: 26648
	[PublicizedFrom(EAccessModifier.Private)]
	public TweenPosition tween;

	// Token: 0x04006819 RID: 26649
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 start = Vector3.zero;

	// Token: 0x0400681A RID: 26650
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 end = new Vector3(0f, 8f, 0f);
}
