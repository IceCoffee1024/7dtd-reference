using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace Platform.MultiPlatform
{
	// Token: 0x02001D33 RID: 7475
	[Preserve]
	public class Factory : IPlatform
	{
		// Token: 0x17001C2C RID: 7212
		// (get) Token: 0x0600DD56 RID: 56662 RVA: 0x004EEDFF File Offset: 0x004ECFFF
		// (set) Token: 0x0600DD57 RID: 56663 RVA: 0x004EEE07 File Offset: 0x004ED007
		public bool AsServerOnly { get; set; }

		// Token: 0x17001C2D RID: 7213
		// (get) Token: 0x0600DD58 RID: 56664 RVA: 0x004EEE10 File Offset: 0x004ED010
		// (set) Token: 0x0600DD59 RID: 56665 RVA: 0x004EEE18 File Offset: 0x004ED018
		public bool IsCrossplatform { get; set; }

		// Token: 0x17001C2E RID: 7214
		// (get) Token: 0x0600DD5A RID: 56666 RVA: 0x00010C96 File Offset: 0x0000EE96
		public EPlatformIdentifier PlatformIdentifier
		{
			get
			{
				return EPlatformIdentifier.None;
			}
		}

		// Token: 0x17001C2F RID: 7215
		// (get) Token: 0x0600DD5B RID: 56667 RVA: 0x0001FF22 File Offset: 0x0001E122
		public string PlatformDisplayName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600DD5C RID: 56668 RVA: 0x004EEE21 File Offset: 0x004ED021
		public void Init()
		{
			this.User.Init(this);
			this.ServerListAnnouncer.Init(this);
			this.RichPresence.Init(this);
			this.UserDataRoaming.Init(this);
		}

		// Token: 0x0600DD5D RID: 56669 RVA: 0x00010C96 File Offset: 0x0000EE96
		public bool HasNetworkingEnabled(IList<string> _disabledProtocolNames)
		{
			return false;
		}

		// Token: 0x0600DD5E RID: 56670 RVA: 0x000883A8 File Offset: 0x000865A8
		public INetworkServer GetNetworkingServer(ProtocolManager _protocolManager)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DD5F RID: 56671 RVA: 0x000883A8 File Offset: 0x000865A8
		public INetworkClient GetNetworkingClient(ProtocolManager _protocolManager)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600DD60 RID: 56672 RVA: 0x004EEE53 File Offset: 0x004ED053
		public void UserAdded(PlatformUserIdentifierAbs _id, bool _isPrimary)
		{
			PlatformManager.NativePlatform.UserAdded(_id, _isPrimary);
			IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
			if (crossplatformPlatform == null)
			{
				return;
			}
			crossplatformPlatform.UserAdded(_id, _isPrimary);
		}

		// Token: 0x0600DD61 RID: 56673 RVA: 0x004D1C93 File Offset: 0x004CFE93
		public string[] GetArgumentsForRelaunch()
		{
			return new string[0];
		}

		// Token: 0x0600DD62 RID: 56674 RVA: 0x004EEE72 File Offset: 0x004ED072
		public void CreateInstances()
		{
			this.User = new User();
			this.ServerListAnnouncer = new ServerListAnnouncer();
			this.RichPresence = new RichPresence();
			this.PlayerInteractionsRecorder = new PlayerInteractionsRecorderMulti();
			this.UserDataRoaming = new UserDataRoamingMultiPlatform();
		}

		// Token: 0x0600DD63 RID: 56675 RVA: 0x000027FC File Offset: 0x000009FC
		public void Update()
		{
		}

		// Token: 0x0600DD64 RID: 56676 RVA: 0x000027FC File Offset: 0x000009FC
		public void LateUpdate()
		{
		}

		// Token: 0x0600DD65 RID: 56677 RVA: 0x004EEEAB File Offset: 0x004ED0AB
		public void Destroy()
		{
			this.ServerListAnnouncer = null;
			IUserClient user = this.User;
			if (user != null)
			{
				user.Destroy();
			}
			this.User = null;
		}

		// Token: 0x17001C30 RID: 7216
		// (get) Token: 0x0600DD66 RID: 56678 RVA: 0x0001FF22 File Offset: 0x0001E122
		public IPlatformApi Api
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001C31 RID: 7217
		// (get) Token: 0x0600DD67 RID: 56679 RVA: 0x004EEECC File Offset: 0x004ED0CC
		// (set) Token: 0x0600DD68 RID: 56680 RVA: 0x004EEED4 File Offset: 0x004ED0D4
		public IUserClient User
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001C32 RID: 7218
		// (get) Token: 0x0600DD69 RID: 56681 RVA: 0x004EEEDD File Offset: 0x004ED0DD
		// (set) Token: 0x0600DD6A RID: 56682 RVA: 0x004EEEE5 File Offset: 0x004ED0E5
		public IUserClient UserServer
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001C33 RID: 7219
		// (get) Token: 0x0600DD6B RID: 56683 RVA: 0x0001FF22 File Offset: 0x0001E122
		public IAuthenticationClient AuthenticationClient
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001C34 RID: 7220
		// (get) Token: 0x0600DD6C RID: 56684 RVA: 0x0001FF22 File Offset: 0x0001E122
		public IAuthenticationServer AuthenticationServer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001C35 RID: 7221
		// (get) Token: 0x0600DD6D RID: 56685 RVA: 0x004EEEF0 File Offset: 0x004ED0F0
		public IList<IServerListInterface> ServerListInterfaces
		{
			get
			{
				if (this.serverListInterfaces != null)
				{
					return this.serverListInterfaces;
				}
				this.serverListInterfaces = new List<IServerListInterface>();
				IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
				IList<IServerListInterface> list = ((crossplatformPlatform != null) ? crossplatformPlatform.ServerListInterfaces : null);
				if (list != null)
				{
					this.serverListInterfaces.AddRange(list);
				}
				list = PlatformManager.NativePlatform.ServerListInterfaces;
				if (list != null)
				{
					this.serverListInterfaces.AddRange(list);
				}
				return this.serverListInterfaces;
			}
		}

		// Token: 0x17001C36 RID: 7222
		// (get) Token: 0x0600DD6E RID: 56686 RVA: 0x0001FF22 File Offset: 0x0001E122
		public IServerListInterface ServerLookupInterface
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001C37 RID: 7223
		// (get) Token: 0x0600DD6F RID: 56687 RVA: 0x004EEF58 File Offset: 0x004ED158
		// (set) Token: 0x0600DD70 RID: 56688 RVA: 0x004EEF60 File Offset: 0x004ED160
		public IMasterServerAnnouncer ServerListAnnouncer
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001C38 RID: 7224
		// (get) Token: 0x0600DD71 RID: 56689 RVA: 0x0001FF22 File Offset: 0x0001E122
		public ILobbyHost LobbyHost
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001C39 RID: 7225
		// (get) Token: 0x0600DD72 RID: 56690 RVA: 0x004EEF69 File Offset: 0x004ED169
		// (set) Token: 0x0600DD73 RID: 56691 RVA: 0x004EEF71 File Offset: 0x004ED171
		public IPlayerInteractionsRecorder PlayerInteractionsRecorder
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001C3A RID: 7226
		// (get) Token: 0x0600DD74 RID: 56692 RVA: 0x004EEF7A File Offset: 0x004ED17A
		// (set) Token: 0x0600DD75 RID: 56693 RVA: 0x004EEF82 File Offset: 0x004ED182
		public IGameplayNotifier GameplayNotifier
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001C3B RID: 7227
		// (get) Token: 0x0600DD76 RID: 56694 RVA: 0x004EEF8B File Offset: 0x004ED18B
		public IList<IJoinSessionGameInviteListener> InviteListeners
		{
			get
			{
				return PlatformManager.NativePlatform.InviteListeners;
			}
		}

		// Token: 0x17001C3C RID: 7228
		// (get) Token: 0x0600DD77 RID: 56695 RVA: 0x004EEF97 File Offset: 0x004ED197
		public IMultiplayerInvitationDialog MultiplayerInvitationDialog
		{
			get
			{
				return PlatformManager.NativePlatform.MultiplayerInvitationDialog;
			}
		}

		// Token: 0x17001C3D RID: 7229
		// (get) Token: 0x0600DD78 RID: 56696 RVA: 0x004EEFA3 File Offset: 0x004ED1A3
		public IPartyVoice PartyVoice
		{
			get
			{
				IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
				return ((crossplatformPlatform != null) ? crossplatformPlatform.PartyVoice : null) ?? PlatformManager.NativePlatform.PartyVoice;
			}
		}

		// Token: 0x17001C3E RID: 7230
		// (get) Token: 0x0600DD79 RID: 56697 RVA: 0x0001FF22 File Offset: 0x0001E122
		public IUtils Utils
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001C3F RID: 7231
		// (get) Token: 0x0600DD7A RID: 56698 RVA: 0x004EEFC4 File Offset: 0x004ED1C4
		public IPlatformMemory Memory
		{
			get
			{
				return PlatformManager.NativePlatform.Memory;
			}
		}

		// Token: 0x17001C40 RID: 7232
		// (get) Token: 0x0600DD7B RID: 56699 RVA: 0x004EEFD0 File Offset: 0x004ED1D0
		public IAntiCheatClient AntiCheatClient
		{
			get
			{
				IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
				return ((crossplatformPlatform != null) ? crossplatformPlatform.AntiCheatClient : null) ?? PlatformManager.NativePlatform.AntiCheatClient;
			}
		}

		// Token: 0x17001C41 RID: 7233
		// (get) Token: 0x0600DD7C RID: 56700 RVA: 0x004EEFF1 File Offset: 0x004ED1F1
		public IAntiCheatServer AntiCheatServer
		{
			get
			{
				IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
				return ((crossplatformPlatform != null) ? crossplatformPlatform.AntiCheatServer : null) ?? PlatformManager.NativePlatform.AntiCheatServer;
			}
		}

		// Token: 0x17001C42 RID: 7234
		// (get) Token: 0x0600DD7D RID: 56701 RVA: 0x0001FF22 File Offset: 0x0001E122
		public IUserIdentifierMappingService IdMappingService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001C43 RID: 7235
		// (get) Token: 0x0600DD7E RID: 56702 RVA: 0x0001FF22 File Offset: 0x0001E122
		public IUserDetailsService UserDetailsService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001C44 RID: 7236
		// (get) Token: 0x0600DD7F RID: 56703 RVA: 0x004EF012 File Offset: 0x004ED212
		public IPlayerReporting PlayerReporting
		{
			get
			{
				IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
				return ((crossplatformPlatform != null) ? crossplatformPlatform.PlayerReporting : null) ?? PlatformManager.NativePlatform.PlayerReporting;
			}
		}

		// Token: 0x17001C45 RID: 7237
		// (get) Token: 0x0600DD80 RID: 56704 RVA: 0x004EF033 File Offset: 0x004ED233
		public ITextCensor TextCensor
		{
			get
			{
				IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
				ITextCensor textCensor;
				if ((textCensor = ((crossplatformPlatform != null) ? crossplatformPlatform.TextCensor : null)) == null)
				{
					IPlatform nativePlatform = PlatformManager.NativePlatform;
					if (nativePlatform == null)
					{
						return null;
					}
					textCensor = nativePlatform.TextCensor;
				}
				return textCensor;
			}
		}

		// Token: 0x17001C46 RID: 7238
		// (get) Token: 0x0600DD81 RID: 56705 RVA: 0x004EF05A File Offset: 0x004ED25A
		public IRemoteFileStorage RemoteFileStorage
		{
			get
			{
				IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
				return ((crossplatformPlatform != null) ? crossplatformPlatform.RemoteFileStorage : null) ?? PlatformManager.NativePlatform.RemoteFileStorage;
			}
		}

		// Token: 0x17001C47 RID: 7239
		// (get) Token: 0x0600DD82 RID: 56706 RVA: 0x004EF07B File Offset: 0x004ED27B
		public IRemotePlayerFileStorage RemotePlayerFileStorage
		{
			get
			{
				IPlatform crossplatformPlatform = PlatformManager.CrossplatformPlatform;
				return ((crossplatformPlatform != null) ? crossplatformPlatform.RemotePlayerFileStorage : null) ?? PlatformManager.NativePlatform.RemotePlayerFileStorage;
			}
		}

		// Token: 0x17001C48 RID: 7240
		// (get) Token: 0x0600DD83 RID: 56707 RVA: 0x004EF09C File Offset: 0x004ED29C
		public IList<IEntitlementValidator> EntitlementValidators
		{
			get
			{
				return PlatformManager.NativePlatform.EntitlementValidators;
			}
		}

		// Token: 0x17001C49 RID: 7241
		// (get) Token: 0x0600DD84 RID: 56708 RVA: 0x0001FF22 File Offset: 0x0001E122
		public IPlatformNetworkServer NetworkServer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001C4A RID: 7242
		// (get) Token: 0x0600DD85 RID: 56709 RVA: 0x0001FF22 File Offset: 0x0001E122
		public PlayerInputManager Input
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001C4B RID: 7243
		// (get) Token: 0x0600DD86 RID: 56710 RVA: 0x0001FF22 File Offset: 0x0001E122
		public IVirtualKeyboard VirtualKeyboard
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001C4C RID: 7244
		// (get) Token: 0x0600DD87 RID: 56711 RVA: 0x004EF0A8 File Offset: 0x004ED2A8
		public IPlatformSaveGameProvider SaveGameProvider
		{
			get
			{
				return PlatformManager.NativePlatform.SaveGameProvider;
			}
		}

		// Token: 0x17001C4D RID: 7245
		// (get) Token: 0x0600DD88 RID: 56712 RVA: 0x004EF0B4 File Offset: 0x004ED2B4
		// (set) Token: 0x0600DD89 RID: 56713 RVA: 0x004EF0BC File Offset: 0x004ED2BC
		public IUserDataRoaming UserDataRoaming
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001C4E RID: 7246
		// (get) Token: 0x0600DD8A RID: 56714 RVA: 0x0001FF22 File Offset: 0x0001E122
		public IAchievementManager AchievementManager
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001C4F RID: 7247
		// (get) Token: 0x0600DD8B RID: 56715 RVA: 0x004EF0C5 File Offset: 0x004ED2C5
		// (set) Token: 0x0600DD8C RID: 56716 RVA: 0x004EF0CD File Offset: 0x004ED2CD
		public IRichPresence RichPresence
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001C50 RID: 7248
		// (get) Token: 0x0600DD8D RID: 56717 RVA: 0x004EF0D6 File Offset: 0x004ED2D6
		public IApplicationStateController ApplicationState
		{
			get
			{
				return PlatformManager.NativePlatform.ApplicationState;
			}
		}

		// Token: 0x0400A799 RID: 42905
		[PublicizedFrom(EAccessModifier.Private)]
		public List<IServerListInterface> serverListInterfaces;
	}
}
