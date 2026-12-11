using System;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000E4B RID: 3659
[Preserve]
public class XUiC_PlayGameMenu : XUiController
{
	// Token: 0x17000CB0 RID: 3248
	// (get) Token: 0x06006FEC RID: 28652 RVA: 0x002B7310 File Offset: 0x002B5510
	[XuiXmlBinding("has_profile")]
	public bool HasProfile
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return !string.IsNullOrEmpty(ProfileSDF.CurrentProfileName());
		}
	}

	// Token: 0x17000CB1 RID: 3249
	// (get) Token: 0x06006FED RID: 28653 RVA: 0x002B731F File Offset: 0x002B551F
	// (set) Token: 0x06006FEE RID: 28654 RVA: 0x002B7327 File Offset: 0x002B5527
	[XuiXmlBinding("has_saved_game")]
	public bool HasSavedGame
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get;
		[PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000CB2 RID: 3250
	// (get) Token: 0x06006FEF RID: 28655 RVA: 0x002B7330 File Offset: 0x002B5530
	[XuiXmlBinding("online_mode")]
	public bool OnlineMode
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			IPlatform multiPlatform = PlatformManager.MultiPlatform;
			EUserStatus? euserStatus;
			if (multiPlatform == null)
			{
				euserStatus = null;
			}
			else
			{
				IUserClient user = multiPlatform.User;
				euserStatus = ((user != null) ? new EUserStatus?(user.UserStatus) : null);
			}
			EUserStatus? euserStatus2 = euserStatus;
			return euserStatus2.GetValueOrDefault() != EUserStatus.OfflineMode;
		}
	}

	// Token: 0x06006FF0 RID: 28656 RVA: 0x002B7380 File Offset: 0x002B5580
	[XuiBindEvent("WindowSelected", "parentSelector")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void onWindowSelected(XUiC_WindowSelector _sender, string _windowId)
	{
		GUIWindowManager windowManager = this.xui.playerUI.windowManager;
		if (_windowId == "playerProfiles")
		{
			XUiC_PlayerProfile.Open(this.xui, null);
			return;
		}
		if (_windowId == "newGame")
		{
			windowManager.Open(XUiC_NewGame.ID, true);
			return;
		}
		if (_windowId == "continueGame")
		{
			windowManager.Open(XUiC_ContinueGame.ID, true);
			return;
		}
		if (!(_windowId == "serverBrowser"))
		{
			return;
		}
		if (windowManager.IsWindowOpen(XUiC_ServerBrowser.ID))
		{
			return;
		}
		XUiC_MultiplayerPrivilegeNotification.ResolvePrivilegesWithDialog(EUserPerms.Multiplayer, delegate(bool _)
		{
			if (PermissionsManager.IsMultiplayerAllowed())
			{
				windowManager.Open(XUiC_ServerBrowser.ID, true);
			}
		}, -1f, false, null);
	}

	// Token: 0x06006FF1 RID: 28657 RVA: 0x002B743C File Offset: 0x002B563C
	public override void Init()
	{
		base.Init();
		XUiC_PlayGameMenu.ID = base.WindowGroup.Id;
	}

	// Token: 0x06006FF2 RID: 28658 RVA: 0x002B0AF1 File Offset: 0x002AECF1
	public override void Update(float _dt)
	{
		base.Update(_dt);
		base.RefreshBindings();
	}

	// Token: 0x06006FF3 RID: 28659 RVA: 0x002B7454 File Offset: 0x002B5654
	public void SetWindow(string _windowName)
	{
		this.parentSelector.SetSelected(_windowName);
		this.explicitlyRequestedWindow = true;
	}

	// Token: 0x06006FF4 RID: 28660 RVA: 0x002B746C File Offset: 0x002B566C
	public override void OnOpen()
	{
		this.HasSavedGame = GameIO.GetPlayerSaves(null, false) > 0;
		base.RefreshBindings();
		if (!this.openedBefore || XUiC_NewContinueBase.LastStartedNewGame)
		{
			XUiC_NewContinueBase.LastStartedNewGame = false;
			this.openedBefore = true;
			if (!this.HasProfile)
			{
				this.parentSelector.SetSelected("playerProfiles");
			}
			else if (!this.explicitlyRequestedWindow)
			{
				if (this.HasSavedGame)
				{
					this.parentSelector.SetSelected("continueGame");
				}
				else
				{
					this.parentSelector.SetSelected("newGame");
				}
			}
		}
		this.explicitlyRequestedWindow = false;
		base.OnOpen();
	}

	// Token: 0x040054F0 RID: 21744
	public static string ID;

	// Token: 0x040054F1 RID: 21745
	[PublicizedFrom(EAccessModifier.Private)]
	public bool openedBefore;

	// Token: 0x040054F2 RID: 21746
	[PublicizedFrom(EAccessModifier.Private)]
	public bool explicitlyRequestedWindow;

	// Token: 0x040054F3 RID: 21747
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_WindowSelector parentSelector;
}
