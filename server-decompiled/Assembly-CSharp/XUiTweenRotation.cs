using System;
using UnityEngine;

// Token: 0x02001176 RID: 4470
public class XUiTweenRotation : XUiTweenAbs
{
	// Token: 0x17001074 RID: 4212
	// (get) Token: 0x06008CF2 RID: 36082 RVA: 0x0035B7CC File Offset: 0x003599CC
	// (set) Token: 0x06008CF3 RID: 36083 RVA: 0x0035B7D4 File Offset: 0x003599D4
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

	// Token: 0x17001075 RID: 4213
	// (get) Token: 0x06008CF4 RID: 36084 RVA: 0x0035B7FC File Offset: 0x003599FC
	// (set) Token: 0x06008CF5 RID: 36085 RVA: 0x0035B804 File Offset: 0x00359A04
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

	// Token: 0x06008CF6 RID: 36086 RVA: 0x0035B82C File Offset: 0x00359A2C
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

	// Token: 0x06008CF7 RID: 36087 RVA: 0x0035B8A2 File Offset: 0x00359AA2
	public XUiTweenRotation(XUiView _targetView)
		: base(_targetView)
	{
	}

	// Token: 0x06008CF8 RID: 36088 RVA: 0x0035B8D0 File Offset: 0x00359AD0
	public override void CreateTween(GameObject _uiGameObject)
	{
		this.tween = _uiGameObject.AddMissingComponent<TweenRotation>();
		this.tween.from = this.start;
		this.tween.to = this.end;
		base.setCommonTweenValues(this.tween);
	}

	// Token: 0x0400681B RID: 26651
	[PublicizedFrom(EAccessModifier.Private)]
	public TweenRotation tween;

	// Token: 0x0400681C RID: 26652
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 start = Vector3.zero;

	// Token: 0x0400681D RID: 26653
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 end = new Vector3(0f, 0f, 360f);
}
