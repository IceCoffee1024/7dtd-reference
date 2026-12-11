using System;
using System.Runtime.CompilerServices;
using UnityEngine.Scripting;

// Token: 0x02000350 RID: 848
[Preserve]
public class XUiC_DiscordLogin : XUiController
{
	// Token: 0x170002DD RID: 733
	// (get) Token: 0x06001865 RID: 6245 RVA: 0x0008B1D8 File Offset: 0x000893D8
	// (set) Token: 0x06001866 RID: 6246 RVA: 0x0008B1E9 File Offset: 0x000893E9
	[XuiXmlBinding("status_text")]
	public string StatusText
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.statusText ?? "";
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.statusText = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x170002DE RID: 734
	// (get) Token: 0x06001867 RID: 6247 RVA: 0x0008B1F9 File Offset: 0x000893F9
	// (set) Token: 0x06001868 RID: 6248 RVA: 0x0008B201 File Offset: 0x00089401
	[XuiXmlBinding("show_settings_button")]
	public bool ShowSettingsButton
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.showSettingsButton;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.showSettingsButton = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x170002DF RID: 735
	// (get) Token: 0x06001869 RID: 6249 RVA: 0x0008B211 File Offset: 0x00089411
	// (set) Token: 0x0600186A RID: 6250 RVA: 0x0008B219 File Offset: 0x00089419
	[XuiXmlBinding("done")]
	public bool IsDone
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.isDone;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.isDone = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x170002E0 RID: 736
	// (get) Token: 0x0600186B RID: 6251 RVA: 0x0008B229 File Offset: 0x00089429
	// (set) Token: 0x0600186C RID: 6252 RVA: 0x0008B231 File Offset: 0x00089431
	[XuiXmlBinding("cancellable")]
	public bool Cancellable
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.cancellable;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.cancellable = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x170002E1 RID: 737
	// (get) Token: 0x0600186D RID: 6253 RVA: 0x0008B241 File Offset: 0x00089441
	// (set) Token: 0x0600186E RID: 6254 RVA: 0x0008B249 File Offset: 0x00089449
	[XuiXmlBinding("account_login_result")]
	public DiscordManager.EFullAccountLoginResult AccountLoginResult
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.accountLoginResult;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.accountLoginResult = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x170002E2 RID: 738
	// (get) Token: 0x0600186F RID: 6255 RVA: 0x0008B259 File Offset: 0x00089459
	// (set) Token: 0x06001870 RID: 6256 RVA: 0x0008B261 File Offset: 0x00089461
	[XuiXmlBinding("provisional_login_result")]
	public DiscordManager.EProvisionalAccountLoginResult ProvisionalLoginResult
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.provisionalLoginResult;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
			this.provisionalLoginResult = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x170002E3 RID: 739
	// (get) Token: 0x06001871 RID: 6257 RVA: 0x0008ABD1 File Offset: 0x00088DD1
	[XuiXmlBinding("discord_supports_provisional_accounts")]
	public bool DiscordSupportsProvisionalAccounts
	{
		get
		{
			return DiscordManager.SupportsProvisionalAccounts;
		}
	}

	// Token: 0x06001872 RID: 6258 RVA: 0x0008B271 File Offset: 0x00089471
	public override void Init()
	{
		base.Init();
		XUiC_DiscordLogin.ID = base.WindowGroup.Id;
	}

	// Token: 0x06001873 RID: 6259 RVA: 0x0008B289 File Offset: 0x00089489
	[XuiBindEvent("OnPress", "btnOk")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void btnOk_OnPress(XUiController _sender, int _mouseButton)
	{
		this.closeAndOpenNextWindow();
	}

	// Token: 0x06001874 RID: 6260 RVA: 0x0008B291 File Offset: 0x00089491
	[XuiBindEvent("OnPress", "btnCancel")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void btnCancel_OnPress(XUiController _sender, int _mouseButton)
	{
		DiscordManager.Instance.AuthManager.AbortAuth();
	}

	// Token: 0x06001875 RID: 6261 RVA: 0x0008B2A2 File Offset: 0x000894A2
	[XuiBindEvent("OnPress", "btnRequestAuth")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void btnRequestAuth_OnPress(XUiController _sender, int _mouseButton)
	{
		this.resetStates();
		DiscordManager.Instance.AuthManager.LoginDiscordUser();
	}

	// Token: 0x06001876 RID: 6262 RVA: 0x0008B2B9 File Offset: 0x000894B9
	[XuiBindEvent("OnPress", "btnUnlink")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void btnUnlink_OnPress(XUiController _sender, int _mouseButton)
	{
		this.resetStates();
		DiscordManager.Instance.AuthManager.UnmergeAccount();
	}

	// Token: 0x06001877 RID: 6263 RVA: 0x0008AAF7 File Offset: 0x00088CF7
	[XuiBindEvent("OnPress", "btnSettings")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void btnSettings_OnPress(XUiController _sender, int _mouseButton)
	{
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		XUiC_OptionsAudio childByType = this.xui.GetChildByType<XUiC_OptionsAudio>();
		if (childByType == null)
		{
			return;
		}
		childByType.OpenAtTab("xuiOptionsAudioDiscord");
	}

	// Token: 0x06001878 RID: 6264 RVA: 0x0008B2D0 File Offset: 0x000894D0
	[PublicizedFrom(EAccessModifier.Private)]
	public void resetStates()
	{
		this.StatusText = Localization.Get("xuiDiscordLoginLoggingIn", false, null);
		this.IsDone = false;
		this.AccountLoginResult = DiscordManager.EFullAccountLoginResult.None;
		this.ProvisionalLoginResult = DiscordManager.EProvisionalAccountLoginResult.None;
	}

	// Token: 0x06001879 RID: 6265 RVA: 0x0008B2FC File Offset: 0x000894FC
	[PublicizedFrom(EAccessModifier.Private)]
	public void closeAndOpenNextWindow()
	{
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		if (this.onCloseWithOk == null)
		{
			this.xui.playerUI.windowManager.Open(XUiC_MainMenu.ID, true);
			return;
		}
		this.onCloseWithOk();
	}

	// Token: 0x0600187A RID: 6266 RVA: 0x0008B354 File Offset: 0x00089554
	public override void OnOpen()
	{
		base.OnOpen();
		this.xui.playerUI.nguiWindowManager.Show(EnumNGUIWindow.Loading, false);
		this.windowGroup.isEscClosable = false;
	}

	// Token: 0x0600187B RID: 6267 RVA: 0x0008B37F File Offset: 0x0008957F
	public override void OnClose()
	{
		base.OnClose();
		DiscordManager.Instance.UserAuthorizationResult -= this.authResult;
	}

	// Token: 0x0600187C RID: 6268 RVA: 0x0008B39D File Offset: 0x0008959D
	public override void Update(float _dt)
	{
		base.Update(_dt);
		this.updateInput();
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x0600187D RID: 6269 RVA: 0x0008B3B4 File Offset: 0x000895B4
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateInput()
	{
		if (!this.IsDone)
		{
			return;
		}
		PlayerActionsGUI guiactions = this.xui.playerUI.playerInput.GUIActions;
		if (guiactions.Apply.WasReleased || guiactions.Cancel.WasReleased)
		{
			this.closeAndOpenNextWindow();
		}
	}

	// Token: 0x0600187E RID: 6270 RVA: 0x0008B400 File Offset: 0x00089600
	[PublicizedFrom(EAccessModifier.Private)]
	public void authResult(bool _isDone, DiscordManager.EFullAccountLoginResult _fullAccResult, DiscordManager.EProvisionalAccountLoginResult _provisionalAccResult, bool _isExpectedSuccess)
	{
		LocalPlayerUI playerUI = this.xui.playerUI;
		playerUI.nguiWindowManager.Show(EnumNGUIWindow.Loading, false);
		if (!this.windowGroup.isShowing && (_isDone || _fullAccResult == DiscordManager.EFullAccountLoginResult.RequestingAuth))
		{
			if (this.skipOnSuccess && _isExpectedSuccess)
			{
				DiscordManager.Instance.UserAuthorizationResult -= this.authResult;
				this.closeAndOpenNextWindow();
				return;
			}
			XUiC_DiscordLogin.openNow(playerUI, this.openModal);
		}
		this.updateUi(_isDone, _fullAccResult, _provisionalAccResult, _isExpectedSuccess);
	}

	// Token: 0x0600187F RID: 6271 RVA: 0x0008B47C File Offset: 0x0008967C
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateUi(bool _isDone, DiscordManager.EFullAccountLoginResult _fullAccResult, DiscordManager.EProvisionalAccountLoginResult _provisionalAccResult, bool _isExpectedSuccess)
	{
		XUiC_DiscordLogin.<>c__DisplayClass48_0 CS$<>8__locals1;
		CS$<>8__locals1._isDone = _isDone;
		CS$<>8__locals1._fullAccResult = _fullAccResult;
		CS$<>8__locals1._provisionalAccResult = _provisionalAccResult;
		this.IsDone = CS$<>8__locals1._isDone;
		this.Cancellable = CS$<>8__locals1._fullAccResult == DiscordManager.EFullAccountLoginResult.RequestingAuth;
		this.StatusText = XUiC_DiscordLogin.<updateUi>g__BuildText|48_0(ref CS$<>8__locals1);
		this.AccountLoginResult = CS$<>8__locals1._fullAccResult;
		this.ProvisionalLoginResult = CS$<>8__locals1._provisionalAccResult;
		base.RefreshBindings();
	}

	// Token: 0x06001880 RID: 6272 RVA: 0x0008B4E8 File Offset: 0x000896E8
	public static void Open(Action _onCloseWithOk = null, bool _showSettingsButton = true, bool _waitForResultToShow = false, bool _skipOnSuccess = false, bool _modal = true, bool _cancellable = false)
	{
		XUi xui = LocalPlayerUI.primaryUI.xui;
		LocalPlayerUI playerUI = xui.playerUI;
		XUiC_DiscordLogin childByType = xui.GetWindowGroupById(XUiC_DiscordLogin.ID).Controller.GetChildByType<XUiC_DiscordLogin>();
		DiscordManager.Instance.UserAuthorizationResult += childByType.authResult;
		childByType.resetStates();
		childByType.Cancellable = _cancellable;
		childByType.onCloseWithOk = _onCloseWithOk;
		childByType.ShowSettingsButton = _showSettingsButton;
		childByType.skipOnSuccess = _skipOnSuccess;
		childByType.openModal = _modal;
		if (_waitForResultToShow)
		{
			playerUI.nguiWindowManager.SetLabelText(EnumNGUIWindow.Loading, Localization.Get("xuiDiscordLoginProgress", false, null) + "...", false);
			return;
		}
		XUiC_DiscordLogin.openNow(playerUI, _modal);
	}

	// Token: 0x06001881 RID: 6273 RVA: 0x0008B58B File Offset: 0x0008978B
	[PublicizedFrom(EAccessModifier.Private)]
	public static void openNow(LocalPlayerUI _playerUi, bool _modal = true)
	{
		_playerUi.windowManager.Open(XUiC_DiscordLogin.ID, _modal, true);
	}

	// Token: 0x06001884 RID: 6276 RVA: 0x0008B5AC File Offset: 0x000897AC
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public static string <updateUi>g__BuildText|48_0(ref XUiC_DiscordLogin.<>c__DisplayClass48_0 A_0)
	{
		if (!A_0._isDone)
		{
			switch (A_0._fullAccResult)
			{
			case DiscordManager.EFullAccountLoginResult.RequestingAuth:
				return Localization.Get("xuiDiscordLoginFullAccountRequestingAuth", false, null);
			case DiscordManager.EFullAccountLoginResult.AuthAccepted:
				return Localization.Get("xuiDiscordLoginFullAccountAuthAccepted", false, null);
			case DiscordManager.EFullAccountLoginResult.AuthCancelled:
				return Localization.Get("xuiDiscordLoginFullAccountAuthCancelledTryingProvisional", false, null);
			case DiscordManager.EFullAccountLoginResult.AuthFailed:
				return Localization.Get("xuiDiscordLoginFullAccountAuthFailedTryingProvisional", false, null);
			}
		}
		if (A_0._fullAccResult == DiscordManager.EFullAccountLoginResult.None)
		{
			return XUiC_DiscordLogin.<updateUi>g__BuildProvisionalOnlyText|48_3(ref A_0);
		}
		if (A_0._fullAccResult == DiscordManager.EFullAccountLoginResult.Success)
		{
			return Localization.Get("xuiDiscordLoginFullAccountSuccess", false, null);
		}
		return XUiC_DiscordLogin.<updateUi>g__BuildFullAccFailureText|48_1(ref A_0);
	}

	// Token: 0x06001885 RID: 6277 RVA: 0x0008B644 File Offset: 0x00089844
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public static string <updateUi>g__BuildFullAccFailureText|48_1(ref XUiC_DiscordLogin.<>c__DisplayClass48_0 A_0)
	{
		string text = Localization.Get("xuiDiscordLoginFullAccount" + A_0._fullAccResult.ToStringCached<DiscordManager.EFullAccountLoginResult>(), false, null);
		if (A_0._provisionalAccResult == DiscordManager.EProvisionalAccountLoginResult.None || A_0._provisionalAccResult == DiscordManager.EProvisionalAccountLoginResult.NotSupported)
		{
			return text;
		}
		return XUiC_DiscordLogin.<updateUi>g__BuildProvisionalFallbackText|48_2(text, ref A_0);
	}

	// Token: 0x06001886 RID: 6278 RVA: 0x0008B688 File Offset: 0x00089888
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public static string <updateUi>g__BuildProvisionalFallbackText|48_2(string _fullAccFailureText, ref XUiC_DiscordLogin.<>c__DisplayClass48_0 A_1)
	{
		string text = Localization.Get("xuiDiscordLoginFallback" + A_1._provisionalAccResult.ToStringCached<DiscordManager.EProvisionalAccountLoginResult>(), false, null);
		return _fullAccFailureText + "\n\n" + text;
	}

	// Token: 0x06001887 RID: 6279 RVA: 0x0008B6BE File Offset: 0x000898BE
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public static string <updateUi>g__BuildProvisionalOnlyText|48_3(ref XUiC_DiscordLogin.<>c__DisplayClass48_0 A_0)
	{
		return Localization.Get("xuiDiscordLoginProvisional" + A_0._provisionalAccResult.ToStringCached<DiscordManager.EProvisionalAccountLoginResult>(), false, null);
	}

	// Token: 0x04000FB2 RID: 4018
	[PublicizedFrom(EAccessModifier.Private)]
	public static string ID = "";

	// Token: 0x04000FB3 RID: 4019
	[XuiBindComponent("btnOk", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnOk;

	// Token: 0x04000FB4 RID: 4020
	[XuiBindComponent("btnCancel", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnCancel;

	// Token: 0x04000FB5 RID: 4021
	[XuiBindComponent("btnRequestAuth", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnRequestAuth;

	// Token: 0x04000FB6 RID: 4022
	[XuiBindComponent("btnUnlink", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnUnlink;

	// Token: 0x04000FB7 RID: 4023
	[XuiBindComponent("btnSettings", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnSettings;

	// Token: 0x04000FB8 RID: 4024
	[PublicizedFrom(EAccessModifier.Private)]
	public Action onCloseWithOk;

	// Token: 0x04000FB9 RID: 4025
	[PublicizedFrom(EAccessModifier.Private)]
	public bool showSettingsButton;

	// Token: 0x04000FBA RID: 4026
	[PublicizedFrom(EAccessModifier.Private)]
	public bool skipOnSuccess;

	// Token: 0x04000FBB RID: 4027
	[PublicizedFrom(EAccessModifier.Private)]
	public bool openModal;

	// Token: 0x04000FBC RID: 4028
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isDone;

	// Token: 0x04000FBD RID: 4029
	[PublicizedFrom(EAccessModifier.Private)]
	public bool cancellable;

	// Token: 0x04000FBE RID: 4030
	[PublicizedFrom(EAccessModifier.Private)]
	public string statusText;

	// Token: 0x04000FBF RID: 4031
	[PublicizedFrom(EAccessModifier.Private)]
	public DiscordManager.EFullAccountLoginResult accountLoginResult;

	// Token: 0x04000FC0 RID: 4032
	[PublicizedFrom(EAccessModifier.Private)]
	public DiscordManager.EProvisionalAccountLoginResult provisionalLoginResult;
}
