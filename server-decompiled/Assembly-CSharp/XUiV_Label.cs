using System;
using System.Collections;
using Platform;
using UnityEngine;

// Token: 0x02001184 RID: 4484
public class XUiV_Label : XUiV_LabelBase
{
	// Token: 0x170010EF RID: 4335
	// (get) Token: 0x06008E3E RID: 36414 RVA: 0x0035F2A6 File Offset: 0x0035D4A6
	// (set) Token: 0x06008E3F RID: 36415 RVA: 0x0035F2AE File Offset: 0x0035D4AE
	[XuiXmlAttribute("overflow", false)]
	public UILabel.Overflow Overflow
	{
		get
		{
			return this.overflow;
		}
		set
		{
			this.overflow = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010F0 RID: 4336
	// (get) Token: 0x06008E40 RID: 36416 RVA: 0x0035F2BD File Offset: 0x0035D4BD
	// (set) Token: 0x06008E41 RID: 36417 RVA: 0x0035F2C5 File Offset: 0x0035D4C5
	[XuiXmlAttribute("overflow_height", false)]
	public int OverflowHeight
	{
		get
		{
			return this.overflowHeight;
		}
		set
		{
			this.overflowHeight = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010F1 RID: 4337
	// (get) Token: 0x06008E42 RID: 36418 RVA: 0x0035F2D4 File Offset: 0x0035D4D4
	// (set) Token: 0x06008E43 RID: 36419 RVA: 0x0035F2DC File Offset: 0x0035D4DC
	[XuiXmlAttribute("overflow_width", false)]
	public int OverflowWidth
	{
		get
		{
			return this.overflowWidth;
		}
		set
		{
			this.overflowWidth = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010F2 RID: 4338
	// (get) Token: 0x06008E44 RID: 36420 RVA: 0x0035F2EB File Offset: 0x0035D4EB
	// (set) Token: 0x06008E45 RID: 36421 RVA: 0x0035F2F3 File Offset: 0x0035D4F3
	[XuiXmlAttribute("overflow_ellipsis", false)]
	public bool OverflowEllipsis
	{
		get
		{
			return this.overflowEllipsis;
		}
		set
		{
			this.overflowEllipsis = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010F3 RID: 4339
	// (get) Token: 0x06008E46 RID: 36422 RVA: 0x0035F302 File Offset: 0x0035D502
	// (set) Token: 0x06008E47 RID: 36423 RVA: 0x0035F30A File Offset: 0x0035D50A
	[XuiXmlAttribute("parse_actions", false)]
	public bool ParseActions
	{
		get
		{
			return this.parseActions;
		}
		set
		{
			if (this.parseActions == value)
			{
				return;
			}
			this.parseActions = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010F4 RID: 4340
	// (get) Token: 0x06008E48 RID: 36424 RVA: 0x0035F323 File Offset: 0x0035D523
	// (set) Token: 0x06008E49 RID: 36425 RVA: 0x0035F32B File Offset: 0x0035D52B
	[XuiXmlAttribute("actions_default_format", false)]
	public string ActionsDefaultFormat
	{
		get
		{
			return this.actionsDefaultFormat;
		}
		set
		{
			if (this.actionsDefaultFormat == value)
			{
				return;
			}
			this.actionsDefaultFormat = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010F5 RID: 4341
	// (get) Token: 0x06008E4A RID: 36426 RVA: 0x0035F349 File Offset: 0x0035D549
	// (set) Token: 0x06008E4B RID: 36427 RVA: 0x0035F351 File Offset: 0x0035D551
	[XuiXmlAttribute("force_input_style", false)]
	public XUiUtils.ForceLabelInputStyle ForceInputStyle
	{
		get
		{
			return this.forceInputStyle;
		}
		set
		{
			if (this.forceInputStyle == value)
			{
				return;
			}
			this.forceInputStyle = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010F6 RID: 4342
	// (get) Token: 0x06008E4C RID: 36428 RVA: 0x0035F36A File Offset: 0x0035D56A
	// (set) Token: 0x06008E4D RID: 36429 RVA: 0x0035F374 File Offset: 0x0035D574
	[XuiXmlAttribute("text", false)]
	public string Text
	{
		get
		{
			return this.text;
		}
		set
		{
			if (this.text == value)
			{
				return;
			}
			this.text = value ?? "";
			if (this.ellipsisAnimator == null)
			{
				base.SetDirty();
				this.bUpdateText = true;
				return;
			}
			this.ellipsisAnimator.SetBaseString(value, TextEllipsisAnimator.AnimationMode.All);
		}
	}

	// Token: 0x170010F7 RID: 4343
	// (get) Token: 0x06008E4E RID: 36430 RVA: 0x0035F3C3 File Offset: 0x0035D5C3
	// (set) Token: 0x06008E4F RID: 36431 RVA: 0x0035F3CB File Offset: 0x0035D5CB
	[XuiXmlAttribute("max_line_count", false)]
	public int MaxLineCount
	{
		get
		{
			return this.maxLineCount;
		}
		set
		{
			if (value == this.maxLineCount)
			{
				return;
			}
			this.maxLineCount = value;
			base.SetDirty();
		}
	}

	// Token: 0x170010F8 RID: 4344
	// (get) Token: 0x06008E50 RID: 36432 RVA: 0x0035F3E4 File Offset: 0x0035D5E4
	// (set) Token: 0x06008E51 RID: 36433 RVA: 0x0035F3EC File Offset: 0x0035D5EC
	[XuiXmlAttribute("use_ellipsis_animator", false)]
	public bool UseEllipsisAnimator
	{
		get
		{
			return this.useEllipsisAnimator;
		}
		set
		{
			if (this.useEllipsisAnimator == value)
			{
				return;
			}
			this.useEllipsisAnimator = value;
			base.SetDirty();
		}
	}

	// Token: 0x06008E52 RID: 36434 RVA: 0x0035F405 File Offset: 0x0035D605
	public XUiV_Label(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	// Token: 0x06008E53 RID: 36435 RVA: 0x0035F41C File Offset: 0x0035D61C
	public override void InitView()
	{
		base.InitView();
		if (this.useEllipsisAnimator)
		{
			if (this.supportBbCode)
			{
				this.ellipsisAnimator = new TextEllipsisAnimator(this.text, this, this.label);
			}
			else
			{
				Log.Warning("[XUi] Not enabling EllipsisAnimator on label, requires support_bb_code to be true. On " + base.Controller.GetParentWindow().ID + "." + base.ID);
			}
		}
		PlatformManager.NativePlatform.Input.OnLastInputStyleChanged += this.OnLastInputStyleChanged;
	}

	// Token: 0x06008E54 RID: 36436 RVA: 0x0035F49E File Offset: 0x0035D69E
	public override void SetDefaults(XUiController _parent)
	{
		base.SetDefaults(_parent);
		this.overflow = UILabel.Overflow.ShrinkContent;
	}

	// Token: 0x06008E55 RID: 36437 RVA: 0x0035F4AE File Offset: 0x0035D6AE
	public override void Cleanup()
	{
		base.Cleanup();
		IPlatform nativePlatform = PlatformManager.NativePlatform;
		if (((nativePlatform != null) ? nativePlatform.Input : null) != null)
		{
			PlatformManager.NativePlatform.Input.OnLastInputStyleChanged -= this.OnLastInputStyleChanged;
		}
	}

	// Token: 0x06008E56 RID: 36438 RVA: 0x0035F4E4 File Offset: 0x0035D6E4
	public override void Update(float _dt)
	{
		base.Update(_dt);
		TextEllipsisAnimator textEllipsisAnimator = this.ellipsisAnimator;
		if (textEllipsisAnimator == null)
		{
			return;
		}
		textEllipsisAnimator.GetNextAnimatedString(_dt);
	}

	// Token: 0x170010F9 RID: 4345
	// (get) Token: 0x06008E57 RID: 36439 RVA: 0x0035F4FE File Offset: 0x0035D6FE
	public override bool anchorsKeepSize
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.label.overflowMethod != UILabel.Overflow.ResizeFreely;
		}
	}

	// Token: 0x06008E58 RID: 36440 RVA: 0x0035F514 File Offset: 0x0035D714
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateData()
	{
		if (this.bUpdateText)
		{
			this.label.text = this.getFormattedText(this.text);
			this.bUpdateText = false;
		}
		this.label.overflowMethod = this.overflow;
		this.label.overflowWidth = this.overflowWidth;
		this.label.overflowHeight = this.overflowHeight;
		this.label.overflowEllipsis = this.overflowEllipsis;
		this.label.maxLineCount = this.maxLineCount;
		base.updateData();
	}

	// Token: 0x06008E59 RID: 36441 RVA: 0x0035F5A2 File Offset: 0x0035D7A2
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnLastInputStyleChanged(PlayerInputManager.InputStyle _obj)
	{
		if (this.parseActions && this.currentTextHasActions)
		{
			this.ForceTextUpdate();
		}
	}

	// Token: 0x06008E5A RID: 36442 RVA: 0x0035F5BA File Offset: 0x0035D7BA
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getFormattedText(string _text)
	{
		_text = base.getFormattedText(_text);
		if (this.parseActions)
		{
			this.currentTextHasActions = XUiUtils.ParseActionsMarkup(this.xui, _text, out _text, this.actionsDefaultFormat, this.forceInputStyle);
		}
		return _text;
	}

	// Token: 0x06008E5B RID: 36443 RVA: 0x0035F5EE File Offset: 0x0035D7EE
	public void SetTextImmediately(string _text)
	{
		this.text = _text ?? "";
		if (this.label == null)
		{
			return;
		}
		this.label.text = this.getFormattedText(this.text);
	}

	// Token: 0x06008E5C RID: 36444 RVA: 0x0035F626 File Offset: 0x0035D826
	public void ForceTextUpdate()
	{
		this.bUpdateText = true;
		base.SetDirty();
	}

	// Token: 0x06008E5D RID: 36445 RVA: 0x0035F635 File Offset: 0x0035D835
	[XuiXmlAttribute("text_key", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeTextKey(string _value)
	{
		if (!string.IsNullOrEmpty(_value))
		{
			this.Text = Localization.Get(_value, false, null);
		}
	}

	// Token: 0x06008E5E RID: 36446 RVA: 0x0035F650 File Offset: 0x0035D850
	public override void OnOpen()
	{
		base.OnOpen();
		if (this.anchoredLeftAndRight || this.anchoredTopAndBottom || base.HasAnchorStringLeftAndRight || base.HasAnchorStringTopAndBottom || (this.Overflow != UILabel.Overflow.ShrinkContent && this.Overflow != UILabel.Overflow.ResizeFreely))
		{
			ThreadManager.StartCoroutine(this.markLabelChanged());
		}
	}

	// Token: 0x06008E5F RID: 36447 RVA: 0x0035F6A0 File Offset: 0x0035D8A0
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator markLabelChanged()
	{
		int num;
		for (int i = 0; i < 11; i = num + 1)
		{
			yield return XUiV_Label.markChangedDelay;
			this.label.MarkAsChanged();
			num = i;
		}
		yield break;
	}

	// Token: 0x040068AD RID: 26797
	[PublicizedFrom(EAccessModifier.Protected)]
	public UILabel.Overflow overflow;

	// Token: 0x040068AE RID: 26798
	[PublicizedFrom(EAccessModifier.Protected)]
	public int overflowHeight;

	// Token: 0x040068AF RID: 26799
	[PublicizedFrom(EAccessModifier.Protected)]
	public int overflowWidth;

	// Token: 0x040068B0 RID: 26800
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool overflowEllipsis;

	// Token: 0x040068B1 RID: 26801
	[PublicizedFrom(EAccessModifier.Protected)]
	public string text = "";

	// Token: 0x040068B2 RID: 26802
	[PublicizedFrom(EAccessModifier.Protected)]
	public int maxLineCount;

	// Token: 0x040068B3 RID: 26803
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool parseActions;

	// Token: 0x040068B4 RID: 26804
	[PublicizedFrom(EAccessModifier.Protected)]
	public string actionsDefaultFormat;

	// Token: 0x040068B5 RID: 26805
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool currentTextHasActions;

	// Token: 0x040068B6 RID: 26806
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiUtils.ForceLabelInputStyle forceInputStyle;

	// Token: 0x040068B7 RID: 26807
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool bUpdateText;

	// Token: 0x040068B8 RID: 26808
	[PublicizedFrom(EAccessModifier.Private)]
	public bool useEllipsisAnimator;

	// Token: 0x040068B9 RID: 26809
	[PublicizedFrom(EAccessModifier.Private)]
	public TextEllipsisAnimator ellipsisAnimator;

	// Token: 0x040068BA RID: 26810
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly WaitForSecondsRealtime markChangedDelay = new WaitForSecondsRealtime(0.01f);
}
