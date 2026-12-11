using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Platform;
using Services.Analytics;
using UnityEngine;
using WorldGenerationEngineFinal;

// Token: 0x020012A0 RID: 4768
public class MainMenuMono : MonoBehaviour
{
	// Token: 0x17001232 RID: 4658
	// (get) Token: 0x0600975A RID: 38746 RVA: 0x00392073 File Offset: 0x00390273
	public static bool IsQuickContinue
	{
		get
		{
			return GameUtils.GetLaunchArgument("quick-continue") != null || (ToggleCapsLock.GetScrollLock() && Application.isEditor);
		}
	}

	// Token: 0x0600975B RID: 38747 RVA: 0x00392091 File Offset: 0x00390291
	[PublicizedFrom(EAccessModifier.Protected)]
	public void Awake()
	{
		this.windowManager = base.GetComponent<GUIWindowManager>();
		this.nguiWindowManager = base.GetComponent<NGUIWindowManager>();
	}

	// Token: 0x0600975C RID: 38748 RVA: 0x003920AC File Offset: 0x003902AC
	[PublicizedFrom(EAccessModifier.Protected)]
	public void Start()
	{
		if (GameManager.IsDedicatedServer)
		{
			ThreadManager.StartCoroutine(this.startDedicatedServer());
			return;
		}
		this.nguiWindowManager.SetLabelText(EnumNGUIWindow.Version, Constants.cVersionInformation.LongString, false);
		Cursor.visible = true;
		Cursor.lockState = SoftCursor.DefaultCursorLockState;
		this.nguiWindowManager.Show(EnumNGUIWindow.Loading, true);
	}

	// Token: 0x0600975D RID: 38749 RVA: 0x00392101 File Offset: 0x00390301
	[PublicizedFrom(EAccessModifier.Private)]
	public bool CheckLogin()
	{
		this.loginCheckDone = true;
		this.bOpenMainMenu = false;
		XUiC_LoginBase.Login(this.windowManager.playerUI.xui, new Action(this.OnLoginComplete));
		return this.bOpenMainMenu;
	}

	// Token: 0x0600975E RID: 38750 RVA: 0x00392138 File Offset: 0x00390338
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnLoginComplete()
	{
		if (!GameManager.RemoteResourcesLoaded)
		{
			GameManager.LoadRemoteResources(null);
		}
		base.StartCoroutine(Helper.LoginEventAnalyticCoroutine(true));
		if (PlatformManager.MultiPlatform.User.UserStatus == EUserStatus.OfflineMode)
		{
			this.bOpenMainMenu = true;
			return;
		}
		if (PlatformManager.MultiPlatform.User.UserStatus == EUserStatus.LoggedIn)
		{
			EUserPerms euserPerms = EUserPerms.All;
			if (!GamePrefs.GetBool(EnumGamePrefs.ServerEnabled))
			{
				euserPerms &= ~EUserPerms.HostMultiplayer;
			}
			this.nguiWindowManager.SetLabelText(EnumNGUIWindow.Loading, Localization.Get("xuiSteamLoginProgressCheckAccount", false, null) + "...", false);
			base.StartCoroutine(this.<OnLoginComplete>g__ResolveInitialPermissions|9_0(euserPerms));
			return;
		}
		string text = "Login complete but user is not in valid state. Native platform user status: {0}, Crossplatform user status: {1}";
		object obj = PlatformManager.NativePlatform.User.UserStatus;
		IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
		object obj2;
		if (crossplatformPlatform == null)
		{
			obj2 = null;
		}
		else
		{
			IUserClient user = crossplatformPlatform.User;
			obj2 = ((user != null) ? user.UserStatus.ToString() : null);
		}
		Log.Error(string.Format(text, obj, obj2 ?? "N/A"));
	}

	// Token: 0x0600975F RID: 38751 RVA: 0x00392228 File Offset: 0x00390428
	[PublicizedFrom(EAccessModifier.Protected)]
	public void Update()
	{
		if (!GameStartupHelper.Instance.OpenMainMenuAfterAwake)
		{
			return;
		}
		if (!GameManager.Instance.bStaticDataLoaded)
		{
			if (this.loadingText == "")
			{
				this.loadingText = Localization.Get("loadActionLoading", false, null);
			}
			if (GameManager.Instance.CurrentLoadAction != this.displayedLoadAction)
			{
				this.displayedLoadAction = GameManager.Instance.CurrentLoadAction;
				this.nguiWindowManager.SetLabelText(EnumNGUIWindow.Loading, this.loadingText + " " + this.displayedLoadAction + "...", false);
			}
		}
		else
		{
			if (this.windowManager.playerUI == null || this.windowManager.playerUI.xui == null || !this.windowManager.playerUI.xui.IsReady)
			{
				return;
			}
			if (!this.loginCheckDone && !this.CheckLogin())
			{
				return;
			}
			if (!this.bOpenMainMenu)
			{
				return;
			}
			if (this.nguiWindowManager.IsShowing(EnumNGUIWindow.Loading))
			{
				this.nguiWindowManager.Show(EnumNGUIWindow.Loading, false);
			}
			if (ModManager.GetFailedMods(new Mod.EModLoadState?(Mod.EModLoadState.NotAntiCheatCompatible)).Count > 0)
			{
				IAntiCheatClient antiCheatClient = PlatformManager.MultiPlatform.AntiCheatClient;
				if (antiCheatClient != null && antiCheatClient.ClientAntiCheatEnabled())
				{
					XUiC_MessageBoxWindowGroup.ShowCustom(this.windowManager.playerUI.xui, Localization.Get("xuiModsAntiCheatModWithCodeTitle", false, null), Localization.Get("xuiModsAntiCheatModWithCodeText", false, null), "", delegate(XUiC_MessageBoxWindowGroup _wdw)
					{
						_wdw.Buttons[0].DefaultConfirm("xuiRestart", delegate
						{
							Utils.RestartGame(Utils.ERestartAntiCheatMode.ForceOff);
						}, true, 0f, 0f, false);
						_wdw.Buttons[2].DefaultCancel("btnContinue", delegate
						{
							XUiC_EulaWindow.Open(this.windowManager.playerUI.xui, false);
						}, true, 0f, 0f, false);
					}, false, true, -1, -1);
					goto IL_0191;
				}
			}
			XUiC_EulaWindow.Open(this.windowManager.playerUI.xui, false);
		}
		IL_0191:
		this.bOpenMainMenu = false;
	}

	// Token: 0x06009760 RID: 38752 RVA: 0x003923CD File Offset: 0x003905CD
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator startDedicatedServer()
	{
		bool abort = false;
		bool serverUserReady = false;
		IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
		IUserClient userClient = ((crossplatformPlatform != null) ? crossplatformPlatform.UserServer : null);
		if (userClient != null)
		{
			userClient.Login(delegate(IPlatform _, EApiStatusReason _reason, string _text)
			{
				if (_reason != EApiStatusReason.Ok)
				{
					abort = true;
					this.abortServerStartupWithError(new string[]
					{
						"Error starting dedicated server: Failed initializing cross platform user:",
						_reason.ToStringCached<EApiStatusReason>() + ": " + _text
					});
					return;
				}
				serverUserReady = true;
			});
		}
		else
		{
			serverUserReady = true;
		}
		while (!serverUserReady && !abort)
		{
			yield return null;
		}
		if (abort)
		{
			yield break;
		}
		UserDataStorageType userDataStorageType = UserDataStorageType.DeviceLocal;
		GamePrefs.Set(EnumGamePrefs.GameSaveStorageType, (int)userDataStorageType);
		GamePrefs.Set(EnumGamePrefs.UserWorldStorageType, (int)userDataStorageType);
		GamePrefs.Set(EnumGamePrefs.GameWorldLocationType, 5);
		if (GamePrefs.GetString(EnumGamePrefs.GameWorld) == "RWG")
		{
			yield return this.startGeneration(userDataStorageType, delegate(bool _success)
			{
				abort = !_success;
			});
		}
		if (abort)
		{
			yield break;
		}
		yield return new WaitForSeconds(2.5f);
		GamePrefs.Set(EnumGamePrefs.ServerEnabled, true);
		yield return PermissionsManager.ResolvePermissions(EUserPerms.All, false, null);
		string @string = GamePrefs.GetString(EnumGamePrefs.GameWorld);
		if (PathAbstractions.Contextual.FindActiveWorldLocation().Type == PathAbstractions.EAbstractedLocationType.None)
		{
			this.abortServerStartupWithError(new string[] { "Error starting dedicated server: GameWorld \"" + @string + "\" not found!" });
			yield break;
		}
		NetworkConnectionError networkConnectionError = SingletonMonoBehaviour<ConnectionManager>.Instance.StartServers(GamePrefs.GetString(EnumGamePrefs.ServerPassword), false);
		if (networkConnectionError != NetworkConnectionError.NoError)
		{
			this.abortServerStartupWithError(new string[]
			{
				"Error starting dedicated server: " + networkConnectionError.ToStringCached<NetworkConnectionError>(),
				"Make sure all required ports are unused: " + SingletonMonoBehaviour<ConnectionManager>.Instance.GetRequiredPortsString()
			});
		}
		yield break;
	}

	// Token: 0x06009761 RID: 38753 RVA: 0x003923DC File Offset: 0x003905DC
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator startGeneration(UserDataStorageType _worldStorageType, Action<bool> _finishedCallback)
	{
		string @string = GamePrefs.GetString(EnumGamePrefs.WorldGenSeed);
		int @int = GamePrefs.GetInt(EnumGamePrefs.WorldGenSize);
		string worldName = WorldBuilder.GetGeneratedWorldName(@string, @int);
		PathAbstractions.SearchDefinition worldsSearchPaths = PathAbstractions.WorldsSearchPaths;
		string text = worldName;
		UserDataStorageType? userDataStorageType = new UserDataStorageType?(_worldStorageType);
		PathAbstractions.AbstractedLocation location = worldsSearchPaths.GetLocation(text, null, userDataStorageType);
		if (location.Type == PathAbstractions.EAbstractedLocationType.None)
		{
			WorldBuilder worldBuilder = new WorldBuilder(@string, @int, _worldStorageType);
			yield return worldBuilder.GenerateFromServer();
		}
		else if (GameUtils.WorldInfo.LoadWorldInfo(location) == null)
		{
			this.abortServerStartupWithError(new string[]
			{
				string.Concat(new string[] { "Error starting dedicated server: Folder for requested RWG world \"", worldName, "\" to be generated from seed \"", @string, "\" already exists." }),
				"It does not contain a map_info.xml, so the world likely was never successfully generated!",
				"Either delete the folder or change the WorldGenSeed and/or WorldGenSize settings!",
				"(Path of the world: " + location.FullPath + ")"
			});
			_finishedCallback(false);
			yield break;
		}
		GamePrefs.Set(EnumGamePrefs.GameWorld, worldName);
		yield return new WaitForSeconds(2f);
		_finishedCallback(true);
		yield break;
	}

	// Token: 0x06009762 RID: 38754 RVA: 0x003923FC File Offset: 0x003905FC
	[PublicizedFrom(EAccessModifier.Private)]
	public void abortServerStartupWithError(params string[] _errorMessage)
	{
		Log.Error("====================================================================================================");
		for (int i = 0; i < _errorMessage.Length; i++)
		{
			Log.Error(_errorMessage[i]);
		}
		Log.Error("====================================================================================================");
		Application.Quit();
	}

	// Token: 0x06009764 RID: 38756 RVA: 0x00392458 File Offset: 0x00390658
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator <OnLoginComplete>g__ResolveInitialPermissions|9_0(EUserPerms _perms)
	{
		yield return PermissionsManager.ResolvePermissions(_perms, false, null);
		this.bOpenMainMenu = true;
		yield break;
	}

	// Token: 0x04007153 RID: 29011
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public GUIWindowManager windowManager;

	// Token: 0x04007154 RID: 29012
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public NGUIWindowManager nguiWindowManager;

	// Token: 0x04007155 RID: 29013
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool bOpenMainMenu;

	// Token: 0x04007156 RID: 29014
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool loginCheckDone;

	// Token: 0x04007157 RID: 29015
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public string loadingText = "";

	// Token: 0x04007158 RID: 29016
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public string displayedLoadAction = "";

	// Token: 0x04007159 RID: 29017
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const float ServerStartDelaySec = 2.5f;
}
