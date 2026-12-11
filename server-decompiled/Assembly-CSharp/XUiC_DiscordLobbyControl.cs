using System;
using Discord.Sdk;
using UnityEngine.Scripting;

// Token: 0x0200034C RID: 844
[Preserve]
public class XUiC_DiscordLobbyControl : XUiController
{
	// Token: 0x0600184A RID: 6218 RVA: 0x0008ABE4 File Offset: 0x00088DE4
	public override void Init()
	{
		base.Init();
		DiscordManager.Instance.LobbyStateChanged += this.onLobbyStateChanged;
		DiscordManager.Instance.CallStatusChanged += this.onCallStatusChanged;
		XUiC_SimpleButton xuiC_SimpleButton = base.GetChildById("btnJoinVoice") as XUiC_SimpleButton;
		if (xuiC_SimpleButton != null)
		{
			xuiC_SimpleButton.OnPressed += this.btnJoinPressed;
		}
		XUiC_SimpleButton xuiC_SimpleButton2 = base.GetChildById("btnLeaveVoice") as XUiC_SimpleButton;
		if (xuiC_SimpleButton2 != null)
		{
			xuiC_SimpleButton2.OnPressed += this.btnLeavePressed;
		}
		XUiController childById = base.GetChildById("btnJoinVoice");
		XUiV_Button xuiV_Button = ((childById != null) ? childById.ViewComponent : null) as XUiV_Button;
		if (xuiV_Button != null)
		{
			xuiV_Button.Controller.OnPress += this.btnJoinPressed;
		}
		XUiController childById2 = base.GetChildById("btnLeaveVoice");
		XUiV_Button xuiV_Button2 = ((childById2 != null) ? childById2.ViewComponent : null) as XUiV_Button;
		if (xuiV_Button2 != null)
		{
			xuiV_Button2.Controller.OnPress += this.btnLeavePressed;
		}
	}

	// Token: 0x0600184B RID: 6219 RVA: 0x0008ACDD File Offset: 0x00088EDD
	[PublicizedFrom(EAccessModifier.Private)]
	public void onLobbyStateChanged(DiscordManager.LobbyInfo _lobby, bool _isReady, bool _isJoined)
	{
		this.IsDirty = true;
	}

	// Token: 0x0600184C RID: 6220 RVA: 0x0008ACDD File Offset: 0x00088EDD
	[PublicizedFrom(EAccessModifier.Private)]
	public void onCallStatusChanged(DiscordManager.CallInfo _call, Call.Status _callStatus)
	{
		this.IsDirty = true;
	}

	// Token: 0x0600184D RID: 6221 RVA: 0x0008ACE6 File Offset: 0x00088EE6
	[PublicizedFrom(EAccessModifier.Private)]
	public void btnJoinPressed(XUiController _sender, int _mouseButton)
	{
		DiscordManager.Instance.JoinLobbyVoice(this.lobbyType);
	}

	// Token: 0x0600184E RID: 6222 RVA: 0x0008ACF8 File Offset: 0x00088EF8
	[PublicizedFrom(EAccessModifier.Private)]
	public void btnLeavePressed(XUiController _sender, int _mouseButton)
	{
		DiscordManager.Instance.LeaveLobbyVoice(true);
	}

	// Token: 0x0600184F RID: 6223 RVA: 0x0008AD05 File Offset: 0x00088F05
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.IsDirty)
		{
			base.RefreshBindings();
			this.IsDirty = false;
		}
	}

	// Token: 0x06001850 RID: 6224 RVA: 0x0008AD24 File Offset: 0x00088F24
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string _value, string _bindingName)
	{
		if (_bindingName == "lobby_ready")
		{
			_value = this.lobby.IsReady.ToString();
			return true;
		}
		if (_bindingName == "lobby_joined")
		{
			_value = this.lobby.IsJoined.ToString();
			return true;
		}
		if (_bindingName == "voice_status")
		{
			_value = this.lobby.VoiceCall.Status.ToString();
			return true;
		}
		if (_bindingName == "in_other_voice")
		{
			DiscordManager.LobbyInfo activeVoiceLobby = DiscordManager.Instance.ActiveVoiceLobby;
			_value = (activeVoiceLobby != null && activeVoiceLobby != this.lobby).ToString();
			return true;
		}
		if (!(_bindingName == "any_lobby_unstable_state"))
		{
			return base.GetBindingValueInternal(ref _value, _bindingName);
		}
		_value = DiscordManager.Instance.AnyLobbyInUnstableVoiceState.ToString();
		return true;
	}

	// Token: 0x06001851 RID: 6225 RVA: 0x0008AE0E File Offset: 0x0008900E
	public override bool ParseAttribute(string _name, string _value)
	{
		if (_name == "lobby_type")
		{
			this.lobbyType = EnumUtils.Parse<DiscordManager.ELobbyType>(_value, true);
			this.lobby = DiscordManager.Instance.GetLobby(this.lobbyType);
			return true;
		}
		return base.ParseAttribute(_name, _value);
	}

	// Token: 0x04000FAE RID: 4014
	[PublicizedFrom(EAccessModifier.Private)]
	public DiscordManager.ELobbyType lobbyType;

	// Token: 0x04000FAF RID: 4015
	[PublicizedFrom(EAccessModifier.Private)]
	public DiscordManager.LobbyInfo lobby;
}
