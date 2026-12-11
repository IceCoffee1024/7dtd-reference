using System;
using UnityEngine;

// Token: 0x0200116F RID: 4463
public abstract class XUiTweenAbs : IXUiElement
{
	// Token: 0x17001064 RID: 4196
	// (get) Token: 0x06008CBA RID: 36026 RVA: 0x0035ADFD File Offset: 0x00358FFD
	// (set) Token: 0x06008CBB RID: 36027 RVA: 0x0035AE05 File Offset: 0x00359005
	[XuiXmlAttribute("repeat", false)]
	public UITweener.Style RepeatStyle
	{
		get
		{
			return this.repeatStyle;
		}
		set
		{
			if (this.repeatStyle == value)
			{
				return;
			}
			this.repeatStyle = value;
			if (this.tweenGeneric != null)
			{
				this.tweenGeneric.style = value;
			}
		}
	}

	// Token: 0x17001065 RID: 4197
	// (get) Token: 0x06008CBC RID: 36028 RVA: 0x0035AE32 File Offset: 0x00359032
	// (set) Token: 0x06008CBD RID: 36029 RVA: 0x0035AE3A File Offset: 0x0035903A
	[XuiXmlAttribute("duration", false)]
	public float Duration
	{
		get
		{
			return this.duration;
		}
		set
		{
			if (Mathf.Approximately(this.duration, value))
			{
				return;
			}
			this.duration = value;
			if (this.tweenGeneric != null)
			{
				this.tweenGeneric.duration = value;
			}
		}
	}

	// Token: 0x17001066 RID: 4198
	// (get) Token: 0x06008CBE RID: 36030 RVA: 0x0035AE6C File Offset: 0x0035906C
	// (set) Token: 0x06008CBF RID: 36031 RVA: 0x0035AE74 File Offset: 0x00359074
	[XuiXmlAttribute("method", false)]
	public UITweener.Method Method
	{
		get
		{
			return this.method;
		}
		set
		{
			if (this.method == value)
			{
				return;
			}
			this.method = value;
			if (this.tweenGeneric != null)
			{
				this.tweenGeneric.method = value;
			}
		}
	}

	// Token: 0x17001067 RID: 4199
	// (get) Token: 0x06008CC0 RID: 36032 RVA: 0x0035AEA1 File Offset: 0x003590A1
	// (set) Token: 0x06008CC1 RID: 36033 RVA: 0x0035AEA9 File Offset: 0x003590A9
	[XuiXmlAttribute("enabled", false)]
	public bool Enabled
	{
		get
		{
			return this.enabled;
		}
		set
		{
			if (this.enabled == value)
			{
				return;
			}
			this.enabled = value;
			if (this.tweenGeneric != null)
			{
				this.tweenGeneric.enabled = value;
			}
		}
	}

	// Token: 0x06008CC2 RID: 36034 RVA: 0x0035AED6 File Offset: 0x003590D6
	[XuiXmlAttribute("curve", false)]
	public void AttributeCurve(string _curveString)
	{
		this.curve = XUiTweenAbs.parseCurve(_curveString);
		if (this.tweenGeneric != null)
		{
			this.tweenGeneric.animationCurve = this.curve;
		}
	}

	// Token: 0x06008CC3 RID: 36035 RVA: 0x0035AF03 File Offset: 0x00359103
	[XuiXmlAttribute("play_forward", false)]
	public void AttributePlayForward(bool _play)
	{
		if (!_play)
		{
			return;
		}
		this.Enabled = true;
		if (this.tweenGeneric != null)
		{
			this.tweenGeneric.PlayForward();
		}
	}

	// Token: 0x06008CC4 RID: 36036 RVA: 0x0035AF29 File Offset: 0x00359129
	[XuiXmlAttribute("play_reverse", false)]
	public void AttributePlayReverse(bool _play)
	{
		if (!_play)
		{
			return;
		}
		this.Enabled = true;
		if (this.tweenGeneric != null)
		{
			this.tweenGeneric.PlayReverse();
		}
	}

	// Token: 0x06008CC5 RID: 36037 RVA: 0x0035AF4F File Offset: 0x0035914F
	[XuiXmlAttribute("set_to_start", false)]
	public void AttributeSetToStart(bool _set)
	{
		if (!_set)
		{
			return;
		}
		this.Enabled = false;
		if (this.tweenGeneric != null)
		{
			this.tweenGeneric.tweenFactor = 0f;
			this.tweenGeneric.Sample(0f, false);
		}
	}

	// Token: 0x06008CC6 RID: 36038 RVA: 0x0035AF8B File Offset: 0x0035918B
	[XuiXmlAttribute("set_to_end", false)]
	public void AttributeSetToEnd(bool _set)
	{
		if (!_set)
		{
			return;
		}
		this.Enabled = false;
		if (this.tweenGeneric != null)
		{
			this.tweenGeneric.tweenFactor = 1f;
			this.tweenGeneric.Sample(1f, false);
		}
	}

	// Token: 0x06008CC7 RID: 36039 RVA: 0x0035AFC7 File Offset: 0x003591C7
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiTweenAbs(XUiView _targetView)
	{
		this.targetView = _targetView;
	}

	// Token: 0x06008CC8 RID: 36040 RVA: 0x0035AFF4 File Offset: 0x003591F4
	[PublicizedFrom(EAccessModifier.Protected)]
	public void setCommonTweenValues(UITweener _tween)
	{
		this.tweenGeneric = _tween;
		_tween.style = this.repeatStyle;
		_tween.duration = this.duration;
		_tween.method = this.method;
		_tween.animationCurve = this.curve;
		_tween.enabled = this.enabled;
	}

	// Token: 0x06008CC9 RID: 36041
	public abstract void CreateTween(GameObject _uiGameObject);

	// Token: 0x17001068 RID: 4200
	// (get) Token: 0x06008CCA RID: 36042 RVA: 0x0035B044 File Offset: 0x00359244
	public XUiController Controller
	{
		get
		{
			return this.targetView.Controller;
		}
	}

	// Token: 0x06008CCB RID: 36043 RVA: 0x0035B051 File Offset: 0x00359251
	public string GetXuiHierarchy()
	{
		return XUiUtils.GetXuiHierarchy(this.targetView.Controller);
	}

	// Token: 0x06008CCC RID: 36044 RVA: 0x0035B064 File Offset: 0x00359264
	public void ParseInitialAttributeValue(string _attribute, string _value)
	{
		if (_value.Contains("{"))
		{
			new BindingInfoNcalc(this, _attribute, _value);
			return;
		}
		if (ParsingMethodCache.Instance.TryParseDirect(this, _attribute, _value))
		{
			return;
		}
		Log.Error("[XUi] Unknown Tween attribute '" + _attribute + "', hierarchy: " + this.GetXuiHierarchy());
	}

	// Token: 0x17001069 RID: 4201
	// (get) Token: 0x06008CCD RID: 36045 RVA: 0x0035B0B4 File Offset: 0x003592B4
	public static AnimationCurve SecondHalfLinear
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0f, 0f, 0f, 0f),
				new Keyframe(0.5f, 0f, 0f, 2f),
				new Keyframe(1f, 1f, 2f, 2f)
			});
		}
	}

	// Token: 0x06008CCE RID: 36046 RVA: 0x0035B12C File Offset: 0x0035932C
	[PublicizedFrom(EAccessModifier.Protected)]
	public static AnimationCurve parseCurve(string _curveString)
	{
		AnimationCurve animationCurve;
		if (!(_curveString == "EaseInOut"))
		{
			if (!(_curveString == "Linear"))
			{
				if (!(_curveString == "SecondHalfLinear"))
				{
					throw new ArgumentOutOfRangeException();
				}
				animationCurve = XUiTweenAbs.SecondHalfLinear;
			}
			else
			{
				animationCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
			}
		}
		else
		{
			animationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
		}
		return animationCurve;
	}

	// Token: 0x040067FC RID: 26620
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiView targetView;

	// Token: 0x040067FD RID: 26621
	[PublicizedFrom(EAccessModifier.Private)]
	public UITweener tweenGeneric;

	// Token: 0x040067FE RID: 26622
	[PublicizedFrom(EAccessModifier.Private)]
	public UITweener.Style repeatStyle;

	// Token: 0x040067FF RID: 26623
	[PublicizedFrom(EAccessModifier.Protected)]
	public float duration = 1f;

	// Token: 0x04006800 RID: 26624
	[PublicizedFrom(EAccessModifier.Protected)]
	public UITweener.Method method;

	// Token: 0x04006801 RID: 26625
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool enabled;

	// Token: 0x04006802 RID: 26626
	[PublicizedFrom(EAccessModifier.Protected)]
	public AnimationCurve curve = XUiTweenAbs.parseCurve("Linear");

	// Token: 0x02001170 RID: 4464
	public enum ETweenType
	{
		// Token: 0x04006804 RID: 26628
		Alpha,
		// Token: 0x04006805 RID: 26629
		Color,
		// Token: 0x04006806 RID: 26630
		Fill,
		// Token: 0x04006807 RID: 26631
		Height,
		// Token: 0x04006808 RID: 26632
		Position,
		// Token: 0x04006809 RID: 26633
		Rotation,
		// Token: 0x0400680A RID: 26634
		Scale,
		// Token: 0x0400680B RID: 26635
		Width
	}
}
