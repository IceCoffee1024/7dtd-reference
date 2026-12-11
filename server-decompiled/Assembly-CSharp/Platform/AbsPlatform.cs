using System;
using System.Collections.Generic;
using InControl;

namespace Platform
{
	// Token: 0x02001BC5 RID: 7109
	public abstract class AbsPlatform : IPlatform
	{
		// Token: 0x0600D448 RID: 54344 RVA: 0x004D1838 File Offset: 0x004CFA38
		[PublicizedFrom(EAccessModifier.Protected)]
		public AbsPlatform()
		{
			Type typeFromHandle = typeof(PlatformFactoryAttribute);
			object[] customAttributes = base.GetType().GetCustomAttributes(typeFromHandle, false);
			if (customAttributes.Length != 1)
			{
				throw new Exception("Platform has no PlatformFactory attribute");
			}
			PlatformFactoryAttribute platformFactoryAttribute = (PlatformFactoryAttribute)customAttributes[0];
			this.PlatformIdentifier = platformFactoryAttribute.TargetPlatform;
		}

		// Token: 0x17001AB4 RID: 6836
		// (get) Token: 0x0600D449 RID: 54345 RVA: 0x004D1888 File Offset: 0x004CFA88
		// (set) Token: 0x0600D44A RID: 54346 RVA: 0x004D1890 File Offset: 0x004CFA90
		public bool AsServerOnly { get; set; }

		// Token: 0x17001AB5 RID: 6837
		// (get) Token: 0x0600D44B RID: 54347 RVA: 0x004D1899 File Offset: 0x004CFA99
		// (set) Token: 0x0600D44C RID: 54348 RVA: 0x004D18A1 File Offset: 0x004CFAA1
		public bool IsCrossplatform { get; set; }

		// Token: 0x17001AB6 RID: 6838
		// (get) Token: 0x0600D44D RID: 54349 RVA: 0x004D18AA File Offset: 0x004CFAAA
		public string PlatformDisplayName
		{
			get
			{
				return PlatformManager.GetPlatformDisplayName(this.PlatformIdentifier);
			}
		}

		// Token: 0x0600D44E RID: 54350 RVA: 0x004D18B8 File Offset: 0x004CFAB8
		public virtual void Init()
		{
			Log.Out("[Platform] Initializing " + this.PlatformIdentifier.ToString());
			IPlatformApi api = this.Api;
			if (api != null)
			{
				api.Init(this);
			}
			IUserClient user = this.User;
			if (user != null)
			{
				user.Init(this);
			}
			IUserClient userServer = this.UserServer;
			if (userServer != null)
			{
				userServer.Init(this);
			}
			IAuthenticationClient authenticationClient = this.AuthenticationClient;
			if (authenticationClient != null)
			{
				authenticationClient.Init(this);
			}
			IAuthenticationServer authenticationServer = this.AuthenticationServer;
			if (authenticationServer != null)
			{
				authenticationServer.Init(this);
			}
			if (this.ServerListInterfaces != null)
			{
				foreach (IServerListInterface serverListInterface in this.ServerListInterfaces)
				{
					serverListInterface.Init(this);
				}
			}
			IMasterServerAnnouncer serverListAnnouncer = this.ServerListAnnouncer;
			if (serverListAnnouncer != null)
			{
				serverListAnnouncer.Init(this);
			}
			if (this.InviteListeners != null)
			{
				foreach (IJoinSessionGameInviteListener joinSessionGameInviteListener in this.InviteListeners)
				{
					if (joinSessionGameInviteListener != null)
					{
						joinSessionGameInviteListener.Init(this);
					}
				}
			}
			IMultiplayerInvitationDialog multiplayerInvitationDialog = this.MultiplayerInvitationDialog;
			if (multiplayerInvitationDialog != null)
			{
				multiplayerInvitationDialog.Init(this);
			}
			ILobbyHost lobbyHost = this.LobbyHost;
			if (lobbyHost != null)
			{
				lobbyHost.Init(this);
			}
			IPlayerInteractionsRecorder playerInteractionsRecorder = this.PlayerInteractionsRecorder;
			if (playerInteractionsRecorder != null)
			{
				playerInteractionsRecorder.Init(this);
			}
			IGameplayNotifier gameplayNotifier = this.GameplayNotifier;
			if (gameplayNotifier != null)
			{
				gameplayNotifier.Init(this);
			}
			IPartyVoice partyVoice = this.PartyVoice;
			if (partyVoice != null)
			{
				partyVoice.Init(this);
			}
			IUtils utils = this.Utils;
			if (utils != null)
			{
				utils.Init(this);
			}
			IUtils utils2 = this.Utils;
			if (utils2 != null)
			{
				utils2.ClearTempFiles();
			}
			if (this.Utils != null)
			{
				InputManager.OnDeviceDetached += this.Utils.ControllerDisconnected;
			}
			IAntiCheatClient antiCheatClient = this.AntiCheatClient;
			if (antiCheatClient != null)
			{
				antiCheatClient.Init(this);
			}
			IAntiCheatServer antiCheatServer = this.AntiCheatServer;
			if (antiCheatServer != null)
			{
				antiCheatServer.Init(this);
			}
			IPlayerReporting playerReporting = this.PlayerReporting;
			if (playerReporting != null)
			{
				playerReporting.Init(this);
			}
			ITextCensor textCensor = this.TextCensor;
			if (textCensor != null)
			{
				textCensor.Init(this);
			}
			IVirtualKeyboard virtualKeyboard = this.VirtualKeyboard;
			if (virtualKeyboard != null)
			{
				virtualKeyboard.Init(this);
			}
			IPlatformSaveGameProvider saveGameProvider = this.SaveGameProvider;
			if (saveGameProvider != null)
			{
				saveGameProvider.Init(this);
			}
			IUserDataRoaming userDataRoaming = this.UserDataRoaming;
			if (userDataRoaming != null)
			{
				userDataRoaming.Init(this);
			}
			IAchievementManager achievementManager = this.AchievementManager;
			if (achievementManager != null)
			{
				achievementManager.Init(this);
			}
			IRichPresence richPresence = this.RichPresence;
			if (richPresence != null)
			{
				richPresence.Init(this);
			}
			IRemoteFileStorage remoteFileStorage = this.RemoteFileStorage;
			if (remoteFileStorage != null)
			{
				remoteFileStorage.Init(this);
			}
			IRemotePlayerFileStorage remotePlayerFileStorage = this.RemotePlayerFileStorage;
			if (remotePlayerFileStorage != null)
			{
				remotePlayerFileStorage.Init(this);
			}
			if (this.EntitlementValidators != null)
			{
				foreach (IEntitlementValidator entitlementValidator in this.EntitlementValidators)
				{
					if (entitlementValidator != null)
					{
						entitlementValidator.Init(this);
					}
				}
			}
			IApplicationStateController applicationState = this.ApplicationState;
			if (applicationState != null)
			{
				applicationState.Init(this);
			}
			IUserDetailsService userDetailsService = this.UserDetailsService;
			if (userDetailsService != null)
			{
				userDetailsService.Init(this);
			}
			if (!GameManager.IsDedicatedServer && !this.AsServerOnly)
			{
				IPlatformApi api2 = this.Api;
				if (api2 != null)
				{
					api2.InitClientApis();
				}
			}
			if (GameManager.IsDedicatedServer)
			{
				IPlatformApi api3 = this.Api;
				if (api3 == null)
				{
					return;
				}
				api3.InitServerApis();
			}
		}

		// Token: 0x0600D44F RID: 54351 RVA: 0x004D1BEC File Offset: 0x004CFDEC
		public virtual bool HasNetworkingEnabled(IList<string> _disabledProtocolNames)
		{
			string networkProtocolName = this.NetworkProtocolName;
			if (string.IsNullOrEmpty(networkProtocolName))
			{
				return false;
			}
			string text = networkProtocolName.ToLowerInvariant();
			bool flag = GameUtils.GetLaunchArgument("no" + text) == null && !_disabledProtocolNames.Contains(text);
			if (!flag)
			{
				Log.Out("[NET] Disabling protocol: " + networkProtocolName);
			}
			return flag;
		}

		// Token: 0x0600D450 RID: 54352 RVA: 0x0001FF22 File Offset: 0x0001E122
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual IPlatformNetworkServer instantiateNetworkServer(ProtocolManager _protocolManager)
		{
			return null;
		}

		// Token: 0x0600D451 RID: 54353 RVA: 0x0001FF22 File Offset: 0x0001E122
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual IPlatformNetworkClient instantiateNetworkClient(ProtocolManager _protocolManager)
		{
			return null;
		}

		// Token: 0x0600D452 RID: 54354 RVA: 0x004D1C44 File Offset: 0x004CFE44
		public INetworkServer GetNetworkingServer(ProtocolManager _protocolManager)
		{
			IPlatformNetworkServer platformNetworkServer;
			if ((platformNetworkServer = this.NetworkServer) == null)
			{
				platformNetworkServer = (this.NetworkServer = this.instantiateNetworkServer(_protocolManager));
			}
			return platformNetworkServer;
		}

		// Token: 0x0600D453 RID: 54355 RVA: 0x004D1C6C File Offset: 0x004CFE6C
		public INetworkClient GetNetworkingClient(ProtocolManager _protocolManager)
		{
			IPlatformNetworkClient platformNetworkClient;
			if ((platformNetworkClient = this.NetworkClient) == null)
			{
				platformNetworkClient = (this.NetworkClient = this.instantiateNetworkClient(_protocolManager));
			}
			return platformNetworkClient;
		}

		// Token: 0x0600D454 RID: 54356 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void UserAdded(PlatformUserIdentifierAbs _id, bool _isPrimary)
		{
		}

		// Token: 0x0600D455 RID: 54357 RVA: 0x004D1C93 File Offset: 0x004CFE93
		public virtual string[] GetArgumentsForRelaunch()
		{
			return new string[0];
		}

		// Token: 0x0600D456 RID: 54358
		public abstract void CreateInstances();

		// Token: 0x0600D457 RID: 54359 RVA: 0x004D1C9C File Offset: 0x004CFE9C
		public virtual void Update()
		{
			IPlatformApi api = this.Api;
			if (api != null)
			{
				api.Update();
			}
			IMasterServerAnnouncer serverListAnnouncer = this.ServerListAnnouncer;
			if (serverListAnnouncer != null)
			{
				serverListAnnouncer.Update();
			}
			IAntiCheatServer antiCheatServer = this.AntiCheatServer;
			if (antiCheatServer != null)
			{
				antiCheatServer.Update();
			}
			PlayerInputManager input = this.Input;
			if (input != null)
			{
				input.Update();
			}
			ITextCensor textCensor = this.TextCensor;
			if (textCensor != null)
			{
				textCensor.Update();
			}
			IApplicationStateController applicationState = this.ApplicationState;
			if (applicationState == null)
			{
				return;
			}
			applicationState.Update();
		}

		// Token: 0x0600D458 RID: 54360 RVA: 0x000027FC File Offset: 0x000009FC
		public void LateUpdate()
		{
		}

		// Token: 0x0600D459 RID: 54361 RVA: 0x004D1D10 File Offset: 0x004CFF10
		public virtual void Destroy()
		{
			this.RichPresence = null;
			IAchievementManager achievementManager = this.AchievementManager;
			if (achievementManager != null)
			{
				achievementManager.Destroy();
			}
			this.AchievementManager = null;
			this.Input = null;
			IPlatformSaveGameProvider saveGameProvider = this.SaveGameProvider;
			if (saveGameProvider != null)
			{
				saveGameProvider.Destroy();
			}
			this.SaveGameProvider = null;
			this.UserDataRoaming = null;
			IApplicationStateController applicationState = this.ApplicationState;
			if (applicationState != null)
			{
				applicationState.Destroy();
			}
			this.ApplicationState = null;
			IVirtualKeyboard virtualKeyboard = this.VirtualKeyboard;
			if (virtualKeyboard != null)
			{
				virtualKeyboard.Destroy();
			}
			this.VirtualKeyboard = null;
			this.NetworkClient = null;
			this.NetworkServer = null;
			this.PlayerReporting = null;
			this.TextCensor = null;
			IAntiCheatServer antiCheatServer = this.AntiCheatServer;
			if (antiCheatServer != null)
			{
				antiCheatServer.Destroy();
			}
			this.AntiCheatServer = null;
			IAntiCheatClient antiCheatClient = this.AntiCheatClient;
			if (antiCheatClient != null)
			{
				antiCheatClient.Destroy();
			}
			this.AntiCheatClient = null;
			this.Memory = null;
			IUtils utils = this.Utils;
			if (utils != null)
			{
				utils.ClearTempFiles();
			}
			this.Utils = null;
			IPartyVoice partyVoice = this.PartyVoice;
			if (partyVoice != null)
			{
				partyVoice.Destroy();
			}
			this.PartyVoice = null;
			this.LobbyHost = null;
			IPlayerInteractionsRecorder playerInteractionsRecorder = this.PlayerInteractionsRecorder;
			if (playerInteractionsRecorder != null)
			{
				playerInteractionsRecorder.Destroy();
			}
			this.PlayerInteractionsRecorder = null;
			this.InviteListeners = null;
			this.ServerListAnnouncer = null;
			this.ServerListInterfaces = null;
			this.AuthenticationServer = null;
			IAuthenticationClient authenticationClient = this.AuthenticationClient;
			if (authenticationClient != null)
			{
				authenticationClient.Destroy();
			}
			this.AuthenticationClient = null;
			IUserClient userServer = this.UserServer;
			if (userServer != null)
			{
				userServer.Destroy();
			}
			this.UserServer = null;
			IUserClient user = this.User;
			if (user != null)
			{
				user.Destroy();
			}
			this.User = null;
			IPlatformApi api = this.Api;
			if (api != null)
			{
				api.Destroy();
			}
			this.Api = null;
		}

		// Token: 0x17001AB7 RID: 6839
		// (get) Token: 0x0600D45A RID: 54362 RVA: 0x004D1EB0 File Offset: 0x004D00B0
		public EPlatformIdentifier PlatformIdentifier { get; }

		// Token: 0x17001AB8 RID: 6840
		// (get) Token: 0x0600D45B RID: 54363 RVA: 0x004D1EB8 File Offset: 0x004D00B8
		// (set) Token: 0x0600D45C RID: 54364 RVA: 0x004D1EC0 File Offset: 0x004D00C0
		public IPlatformApi Api
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AB9 RID: 6841
		// (get) Token: 0x0600D45D RID: 54365 RVA: 0x004D1EC9 File Offset: 0x004D00C9
		// (set) Token: 0x0600D45E RID: 54366 RVA: 0x004D1ED1 File Offset: 0x004D00D1
		public IUserClient User
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001ABA RID: 6842
		// (get) Token: 0x0600D45F RID: 54367 RVA: 0x004D1EDA File Offset: 0x004D00DA
		// (set) Token: 0x0600D460 RID: 54368 RVA: 0x004D1EE2 File Offset: 0x004D00E2
		public IUserClient UserServer
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001ABB RID: 6843
		// (get) Token: 0x0600D461 RID: 54369 RVA: 0x004D1EEB File Offset: 0x004D00EB
		// (set) Token: 0x0600D462 RID: 54370 RVA: 0x004D1EF3 File Offset: 0x004D00F3
		public IAuthenticationClient AuthenticationClient
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001ABC RID: 6844
		// (get) Token: 0x0600D463 RID: 54371 RVA: 0x004D1EFC File Offset: 0x004D00FC
		// (set) Token: 0x0600D464 RID: 54372 RVA: 0x004D1F04 File Offset: 0x004D0104
		public IAuthenticationServer AuthenticationServer
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001ABD RID: 6845
		// (get) Token: 0x0600D465 RID: 54373 RVA: 0x004D1F0D File Offset: 0x004D010D
		// (set) Token: 0x0600D466 RID: 54374 RVA: 0x004D1F15 File Offset: 0x004D0115
		public IList<IServerListInterface> ServerListInterfaces
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001ABE RID: 6846
		// (get) Token: 0x0600D467 RID: 54375 RVA: 0x004D1F1E File Offset: 0x004D011E
		// (set) Token: 0x0600D468 RID: 54376 RVA: 0x004D1F26 File Offset: 0x004D0126
		public IServerListInterface ServerLookupInterface
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001ABF RID: 6847
		// (get) Token: 0x0600D469 RID: 54377 RVA: 0x004D1F2F File Offset: 0x004D012F
		// (set) Token: 0x0600D46A RID: 54378 RVA: 0x004D1F37 File Offset: 0x004D0137
		public IMasterServerAnnouncer ServerListAnnouncer
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AC0 RID: 6848
		// (get) Token: 0x0600D46B RID: 54379 RVA: 0x004D1F40 File Offset: 0x004D0140
		// (set) Token: 0x0600D46C RID: 54380 RVA: 0x004D1F48 File Offset: 0x004D0148
		public ILobbyHost LobbyHost
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AC1 RID: 6849
		// (get) Token: 0x0600D46D RID: 54381 RVA: 0x004D1F51 File Offset: 0x004D0151
		// (set) Token: 0x0600D46E RID: 54382 RVA: 0x004D1F59 File Offset: 0x004D0159
		public IPlayerInteractionsRecorder PlayerInteractionsRecorder
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AC2 RID: 6850
		// (get) Token: 0x0600D46F RID: 54383 RVA: 0x004D1F62 File Offset: 0x004D0162
		// (set) Token: 0x0600D470 RID: 54384 RVA: 0x004D1F6A File Offset: 0x004D016A
		public IGameplayNotifier GameplayNotifier
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AC3 RID: 6851
		// (get) Token: 0x0600D471 RID: 54385 RVA: 0x004D1F73 File Offset: 0x004D0173
		// (set) Token: 0x0600D472 RID: 54386 RVA: 0x004D1F7B File Offset: 0x004D017B
		public IList<IJoinSessionGameInviteListener> InviteListeners
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AC4 RID: 6852
		// (get) Token: 0x0600D473 RID: 54387 RVA: 0x004D1F84 File Offset: 0x004D0184
		// (set) Token: 0x0600D474 RID: 54388 RVA: 0x004D1F8C File Offset: 0x004D018C
		public IMultiplayerInvitationDialog MultiplayerInvitationDialog
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AC5 RID: 6853
		// (get) Token: 0x0600D475 RID: 54389 RVA: 0x004D1F95 File Offset: 0x004D0195
		// (set) Token: 0x0600D476 RID: 54390 RVA: 0x004D1F9D File Offset: 0x004D019D
		public IPartyVoice PartyVoice
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AC6 RID: 6854
		// (get) Token: 0x0600D477 RID: 54391 RVA: 0x004D1FA6 File Offset: 0x004D01A6
		// (set) Token: 0x0600D478 RID: 54392 RVA: 0x004D1FAE File Offset: 0x004D01AE
		public IUtils Utils
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AC7 RID: 6855
		// (get) Token: 0x0600D479 RID: 54393 RVA: 0x004D1FB7 File Offset: 0x004D01B7
		// (set) Token: 0x0600D47A RID: 54394 RVA: 0x004D1FBF File Offset: 0x004D01BF
		public IPlatformMemory Memory
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AC8 RID: 6856
		// (get) Token: 0x0600D47B RID: 54395 RVA: 0x004D1FC8 File Offset: 0x004D01C8
		// (set) Token: 0x0600D47C RID: 54396 RVA: 0x004D1FD0 File Offset: 0x004D01D0
		public IAntiCheatClient AntiCheatClient
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AC9 RID: 6857
		// (get) Token: 0x0600D47D RID: 54397 RVA: 0x004D1FD9 File Offset: 0x004D01D9
		// (set) Token: 0x0600D47E RID: 54398 RVA: 0x004D1FE1 File Offset: 0x004D01E1
		public IAntiCheatServer AntiCheatServer
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001ACA RID: 6858
		// (get) Token: 0x0600D47F RID: 54399 RVA: 0x004D1FEA File Offset: 0x004D01EA
		// (set) Token: 0x0600D480 RID: 54400 RVA: 0x004D1FF2 File Offset: 0x004D01F2
		public IUserIdentifierMappingService IdMappingService
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001ACB RID: 6859
		// (get) Token: 0x0600D481 RID: 54401 RVA: 0x004D1FFB File Offset: 0x004D01FB
		// (set) Token: 0x0600D482 RID: 54402 RVA: 0x004D2003 File Offset: 0x004D0203
		public IUserDetailsService UserDetailsService
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001ACC RID: 6860
		// (get) Token: 0x0600D483 RID: 54403 RVA: 0x004D200C File Offset: 0x004D020C
		// (set) Token: 0x0600D484 RID: 54404 RVA: 0x004D2014 File Offset: 0x004D0214
		public IPlayerReporting PlayerReporting
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001ACD RID: 6861
		// (get) Token: 0x0600D485 RID: 54405 RVA: 0x004D201D File Offset: 0x004D021D
		// (set) Token: 0x0600D486 RID: 54406 RVA: 0x004D2025 File Offset: 0x004D0225
		public ITextCensor TextCensor
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001ACE RID: 6862
		// (get) Token: 0x0600D487 RID: 54407 RVA: 0x004D202E File Offset: 0x004D022E
		// (set) Token: 0x0600D488 RID: 54408 RVA: 0x004D2036 File Offset: 0x004D0236
		public IRemoteFileStorage RemoteFileStorage
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001ACF RID: 6863
		// (get) Token: 0x0600D489 RID: 54409 RVA: 0x004D203F File Offset: 0x004D023F
		// (set) Token: 0x0600D48A RID: 54410 RVA: 0x004D2047 File Offset: 0x004D0247
		public IRemotePlayerFileStorage RemotePlayerFileStorage
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AD0 RID: 6864
		// (get) Token: 0x0600D48B RID: 54411 RVA: 0x004D2050 File Offset: 0x004D0250
		// (set) Token: 0x0600D48C RID: 54412 RVA: 0x004D2058 File Offset: 0x004D0258
		public IList<IEntitlementValidator> EntitlementValidators
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AD1 RID: 6865
		// (get) Token: 0x0600D48D RID: 54413 RVA: 0x004D2061 File Offset: 0x004D0261
		// (set) Token: 0x0600D48E RID: 54414 RVA: 0x004D2069 File Offset: 0x004D0269
		public PlayerInputManager Input
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AD2 RID: 6866
		// (get) Token: 0x0600D48F RID: 54415 RVA: 0x004D2072 File Offset: 0x004D0272
		// (set) Token: 0x0600D490 RID: 54416 RVA: 0x004D207A File Offset: 0x004D027A
		public IVirtualKeyboard VirtualKeyboard
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AD3 RID: 6867
		// (get) Token: 0x0600D491 RID: 54417 RVA: 0x004D2083 File Offset: 0x004D0283
		// (set) Token: 0x0600D492 RID: 54418 RVA: 0x004D208B File Offset: 0x004D028B
		public IAchievementManager AchievementManager
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AD4 RID: 6868
		// (get) Token: 0x0600D493 RID: 54419 RVA: 0x004D2094 File Offset: 0x004D0294
		// (set) Token: 0x0600D494 RID: 54420 RVA: 0x004D209C File Offset: 0x004D029C
		public IRichPresence RichPresence
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AD5 RID: 6869
		// (get) Token: 0x0600D495 RID: 54421 RVA: 0x004D20A5 File Offset: 0x004D02A5
		// (set) Token: 0x0600D496 RID: 54422 RVA: 0x004D20AD File Offset: 0x004D02AD
		public IApplicationStateController ApplicationState
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AD6 RID: 6870
		// (get) Token: 0x0600D497 RID: 54423 RVA: 0x004D20B6 File Offset: 0x004D02B6
		// (set) Token: 0x0600D498 RID: 54424 RVA: 0x004D20BE File Offset: 0x004D02BE
		public IPlatformSaveGameProvider SaveGameProvider
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AD7 RID: 6871
		// (get) Token: 0x0600D499 RID: 54425 RVA: 0x004D20C7 File Offset: 0x004D02C7
		// (set) Token: 0x0600D49A RID: 54426 RVA: 0x004D20CF File Offset: 0x004D02CF
		public IUserDataRoaming UserDataRoaming
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x17001AD8 RID: 6872
		// (get) Token: 0x0600D49B RID: 54427 RVA: 0x004D20D8 File Offset: 0x004D02D8
		public virtual string NetworkProtocolName
		{
			[PublicizedFrom(EAccessModifier.Protected)]
			get;
		}

		// Token: 0x0400A29C RID: 41628
		[PublicizedFrom(EAccessModifier.Protected)]
		public IPlatformNetworkServer NetworkServer;

		// Token: 0x0400A29D RID: 41629
		[PublicizedFrom(EAccessModifier.Protected)]
		public IPlatformNetworkClient NetworkClient;
	}
}
