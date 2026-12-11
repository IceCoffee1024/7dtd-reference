using System;
using UnityEngine.Scripting;

// Token: 0x02000353 RID: 851
[Preserve]
public class XUiC_DiscordMainMenuFriends : XUiController
{
	// Token: 0x06001894 RID: 6292 RVA: 0x0008B94E File Offset: 0x00089B4E
	public override void Init()
	{
		base.Init();
		XUiC_DiscordMainMenuFriends.id = base.WindowGroup.Id;
	}

	// Token: 0x06001895 RID: 6293 RVA: 0x0008B968 File Offset: 0x00089B68
	public override void OnOpen()
	{
		base.OnOpen();
		DiscordManager.Instance.PendingActionsUpdate += this.discordPendingActionsUpdate;
		DiscordManager.Instance.ActivityJoining += this.discordActivityJoining;
		this.discordPendingActionsUpdate(DiscordManager.Instance.GetPendingActionsCount());
	}

	// Token: 0x06001896 RID: 6294 RVA: 0x0008B9B7 File Offset: 0x00089BB7
	public override void OnClose()
	{
		DiscordManager.Instance.PendingActionsUpdate -= this.discordPendingActionsUpdate;
		DiscordManager.Instance.ActivityJoining -= this.discordActivityJoining;
		base.OnClose();
	}

	// Token: 0x06001897 RID: 6295 RVA: 0x0008B9EB File Offset: 0x00089BEB
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (!DiscordManager.Instance.IsReady)
		{
			this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		}
	}

	// Token: 0x06001898 RID: 6296 RVA: 0x0008BA1C File Offset: 0x00089C1C
	[PublicizedFrom(EAccessModifier.Private)]
	public void discordPendingActionsUpdate(int _pendingActionsCount)
	{
		this.hasPendingActions = _pendingActionsCount > 0;
		base.RefreshBindings();
	}

	// Token: 0x06001899 RID: 6297 RVA: 0x00089A5D File Offset: 0x00087C5D
	[PublicizedFrom(EAccessModifier.Private)]
	public void discordActivityJoining()
	{
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
	}

	// Token: 0x0600189A RID: 6298 RVA: 0x0008BA2E File Offset: 0x00089C2E
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		if (_bindingName == "has_pending_actions")
		{
			_value = this.hasPendingActions.ToString();
			return true;
		}
		return base.GetBindingValueInternal(ref _value, _bindingName);
	}

	// Token: 0x0600189B RID: 6299 RVA: 0x0008BA54 File Offset: 0x00089C54
	public static void ToggleWindow(XUi _xui)
	{
		_xui.playerUI.windowManager.SwitchVisible(XUiC_DiscordMainMenuFriends.id, false);
	}

	// Token: 0x0600189C RID: 6300 RVA: 0x0008BA6C File Offset: 0x00089C6C
	public new static bool IsOpen(XUi _xui)
	{
		return _xui.playerUI.windowManager.IsWindowOpen(XUiC_DiscordMainMenuFriends.id);
	}

	// Token: 0x04000FC5 RID: 4037
	[PublicizedFrom(EAccessModifier.Private)]
	public static string id = "";

	// Token: 0x04000FC6 RID: 4038
	[PublicizedFrom(EAccessModifier.Private)]
	public bool hasPendingActions;
}
