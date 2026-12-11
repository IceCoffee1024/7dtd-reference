using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020010A1 RID: 4257
[Preserve]
public class XUiC_SubtitlesDisplay : XUiController
{
	// Token: 0x17000FE5 RID: 4069
	// (get) Token: 0x060086EF RID: 34543 RVA: 0x00339A0C File Offset: 0x00337C0C
	public static NGUIWindowManager PlayerNguiWindowManager
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (XUiC_SubtitlesDisplay._playerNguiWindowManager == null)
			{
				LocalPlayerUI uiforPrimaryPlayer = LocalPlayerUI.GetUIForPrimaryPlayer();
				if (uiforPrimaryPlayer != null)
				{
					XUiC_SubtitlesDisplay._playerNguiWindowManager = uiforPrimaryPlayer.nguiWindowManager;
				}
			}
			return XUiC_SubtitlesDisplay._playerNguiWindowManager;
		}
	}

	// Token: 0x17000FE6 RID: 4070
	// (get) Token: 0x060086F0 RID: 34544 RVA: 0x00339A45 File Offset: 0x00337C45
	// (set) Token: 0x060086F1 RID: 34545 RVA: 0x00339A4C File Offset: 0x00337C4C
	public static bool IsDisplaying
	{
		get
		{
			return XUiC_SubtitlesDisplay.isDisplaying;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			XUiC_SubtitlesDisplay.isDisplaying = value;
			if (XUiC_SubtitlesDisplay.PlayerNguiWindowManager)
			{
				GameManager.Instance.SetToolTipPause(XUiC_SubtitlesDisplay.PlayerNguiWindowManager, value);
			}
		}
	}

	// Token: 0x060086F2 RID: 34546 RVA: 0x00339A70 File Offset: 0x00337C70
	[PublicizedFrom(EAccessModifier.Private)]
	public void setSubtitle(string _speaker, string _content, float _duration, bool _centerAlign)
	{
		this.speakerLabel.Text = _speaker;
		this.subtitlesLabel.Text = _content;
		this.alignment = (_centerAlign ? NGUIText.Alignment.Center : NGUIText.Alignment.Left);
		this.subtitlesLabel.Alignment = this.alignment;
		this.openTime = Time.time;
		this.duration = _duration;
		XUiC_SubtitlesDisplay.IsDisplaying = true;
	}

	// Token: 0x060086F3 RID: 34547 RVA: 0x00339ACC File Offset: 0x00337CCC
	public override void Update(float _dt)
	{
		base.Update(_dt);
		this.subtitlesLabel.Alignment = this.alignment;
		this.subtitlesLabel.Size = new Vector2i(610, this.subtitlesLabel.Size.y);
		if (Time.time - this.openTime >= this.duration)
		{
			this.xui.playerUI.windowManager.Close(this.windowGroup, false);
			XUiC_SubtitlesDisplay.IsDisplaying = false;
		}
	}

	// Token: 0x060086F4 RID: 34548 RVA: 0x00339B4C File Offset: 0x00337D4C
	public override void OnClose()
	{
		base.OnClose();
		XUiC_SubtitlesDisplay.IsDisplaying = false;
	}

	// Token: 0x060086F5 RID: 34549 RVA: 0x00339B5C File Offset: 0x00337D5C
	public static void DisplaySubtitle(XUi _xui, string _speakerText, string _contentText, float _duration = 3f, bool _centerAlign = false)
	{
		XUiC_SubtitlesDisplay instance = XUiC_SubtitlesDisplay.getInstance(_xui);
		if (instance == null)
		{
			return;
		}
		_xui.playerUI.windowManager.Open(instance.windowGroup, false);
		instance.setSubtitle(_speakerText, _contentText, Mathf.Max(_duration, 3f) + 1f, _centerAlign);
		if (XUiC_SubtitlesDisplay.PlayerNguiWindowManager != null)
		{
			GameManager.Instance.ClearCurrentTooltip(XUiC_SubtitlesDisplay.PlayerNguiWindowManager);
		}
	}

	// Token: 0x060086F6 RID: 34550 RVA: 0x00339BC4 File Offset: 0x00337DC4
	public static void Close(XUi _xui)
	{
		XUiC_SubtitlesDisplay instance = XUiC_SubtitlesDisplay.getInstance(_xui);
		if (instance == null)
		{
			return;
		}
		_xui.playerUI.windowManager.Close(instance.windowGroup, false);
	}

	// Token: 0x060086F7 RID: 34551 RVA: 0x00339BF3 File Offset: 0x00337DF3
	[PublicizedFrom(EAccessModifier.Private)]
	public static XUiC_SubtitlesDisplay getInstance(XUi _xui)
	{
		return _xui.GetChildByType<XUiC_SubtitlesDisplay>();
	}

	// Token: 0x04006441 RID: 25665
	[PublicizedFrom(EAccessModifier.Private)]
	public const float MinDuration = 3f;

	// Token: 0x04006442 RID: 25666
	[PublicizedFrom(EAccessModifier.Private)]
	public const float DurationAdd = 1f;

	// Token: 0x04006443 RID: 25667
	[PublicizedFrom(EAccessModifier.Private)]
	public const int LabelPadding = 28;

	// Token: 0x04006444 RID: 25668
	[XuiBindComponent("lblSpeaker", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_Label speakerLabel;

	// Token: 0x04006445 RID: 25669
	[XuiBindComponent("lblSubtitle", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiV_Label subtitlesLabel;

	// Token: 0x04006446 RID: 25670
	[PublicizedFrom(EAccessModifier.Private)]
	public float openTime;

	// Token: 0x04006447 RID: 25671
	[PublicizedFrom(EAccessModifier.Private)]
	public float duration;

	// Token: 0x04006448 RID: 25672
	[PublicizedFrom(EAccessModifier.Private)]
	public int targetHeight = 64;

	// Token: 0x04006449 RID: 25673
	[PublicizedFrom(EAccessModifier.Private)]
	public bool pendingUpdate;

	// Token: 0x0400644A RID: 25674
	[PublicizedFrom(EAccessModifier.Private)]
	public string pendingText = "";

	// Token: 0x0400644B RID: 25675
	[PublicizedFrom(EAccessModifier.Private)]
	public NGUIText.Alignment alignment = NGUIText.Alignment.Left;

	// Token: 0x0400644C RID: 25676
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool isDisplaying;

	// Token: 0x0400644D RID: 25677
	[PublicizedFrom(EAccessModifier.Private)]
	public static NGUIWindowManager _playerNguiWindowManager;
}
