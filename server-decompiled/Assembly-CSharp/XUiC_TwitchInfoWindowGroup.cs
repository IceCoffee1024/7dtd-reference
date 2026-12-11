using System;
using GUI_2;
using Twitch;
using UnityEngine.Scripting;

// Token: 0x020010C7 RID: 4295
[Preserve]
public class XUiC_TwitchInfoWindowGroup : XUiController
{
	// Token: 0x0600887E RID: 34942 RVA: 0x00344CB6 File Offset: 0x00342EB6
	public override void Init()
	{
		base.Init();
		this.descriptionWindow = base.GetChildByType<XUiC_TwitchEntryDescriptionWindow>();
		this.entryListWindow = base.GetChildByType<XUiC_TwitchEntryListWindow>();
		this.descriptionWindow.OwnerList = this.entryListWindow;
	}

	// Token: 0x0600887F RID: 34943 RVA: 0x00344CE7 File Offset: 0x00342EE7
	public void SetEntry(XUiC_TwitchActionEntry ta)
	{
		this.descriptionWindow.SetTwitchAction(ta);
	}

	// Token: 0x06008880 RID: 34944 RVA: 0x00344CF5 File Offset: 0x00342EF5
	public void SetEntry(XUiC_TwitchVoteInfoEntry tv)
	{
		this.descriptionWindow.SetTwitchVote(tv);
	}

	// Token: 0x06008881 RID: 34945 RVA: 0x00344D03 File Offset: 0x00342F03
	public void SetEntry(XUiC_TwitchActionHistoryEntry th)
	{
		this.descriptionWindow.SetTwitchHistory(th);
	}

	// Token: 0x06008882 RID: 34946 RVA: 0x00344D11 File Offset: 0x00342F11
	public void ClearEntries()
	{
		this.descriptionWindow.ClearEntries();
	}

	// Token: 0x06008883 RID: 34947 RVA: 0x002D8A63 File Offset: 0x002D6C63
	public override void Update(float _dt)
	{
		base.Update(_dt);
	}

	// Token: 0x06008884 RID: 34948 RVA: 0x00344D20 File Offset: 0x00342F20
	public override void OnOpen()
	{
		base.OnOpen();
		this.xui.CalloutWindow.ClearCallouts(XUiC_GamepadCalloutWindow.CalloutType.Menu);
		this.xui.CalloutWindow.AddCallout(UIUtils.ButtonIcon.FaceButtonSouth, "igcoSelect", XUiC_GamepadCalloutWindow.CalloutType.Menu);
		this.xui.CalloutWindow.AddCallout(UIUtils.ButtonIcon.FaceButtonEast, "igcoExit", XUiC_GamepadCalloutWindow.CalloutType.Menu);
		this.xui.CalloutWindow.EnableCallouts(XUiC_GamepadCalloutWindow.CalloutType.Menu, 0f);
		base.GetChildByType<XUiC_WindowNonPagingHeader>();
		TwitchManager.Current.HasViewedSettings = true;
	}

	// Token: 0x06008885 RID: 34949 RVA: 0x00344D9A File Offset: 0x00342F9A
	public override void OnClose()
	{
		base.OnClose();
		this.xui.CalloutWindow.DisableCallouts(XUiC_GamepadCalloutWindow.CalloutType.Menu);
		this.xui.playerUI.windowManager.Close("twitchwindowpaging");
	}

	// Token: 0x040065B1 RID: 26033
	public XUiC_TwitchEntryDescriptionWindow descriptionWindow;

	// Token: 0x040065B2 RID: 26034
	public XUiC_TwitchEntryListWindow entryListWindow;
}
