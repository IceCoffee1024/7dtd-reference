using System;
using System.Collections.Generic;

namespace Platform
{
	// Token: 0x02001BE8 RID: 7144
	public interface IPlatform
	{
		// Token: 0x17001AEC RID: 6892
		// (get) Token: 0x0600D538 RID: 54584
		// (set) Token: 0x0600D539 RID: 54585
		bool AsServerOnly { get; set; }

		// Token: 0x17001AED RID: 6893
		// (get) Token: 0x0600D53A RID: 54586
		// (set) Token: 0x0600D53B RID: 54587
		bool IsCrossplatform { get; set; }

		// Token: 0x17001AEE RID: 6894
		// (get) Token: 0x0600D53C RID: 54588
		EPlatformIdentifier PlatformIdentifier { get; }

		// Token: 0x17001AEF RID: 6895
		// (get) Token: 0x0600D53D RID: 54589
		string PlatformDisplayName { get; }

		// Token: 0x0600D53E RID: 54590
		void CreateInstances();

		// Token: 0x0600D53F RID: 54591
		void Init();

		// Token: 0x0600D540 RID: 54592
		bool HasNetworkingEnabled(IList<string> _disabledProtocolNames);

		// Token: 0x0600D541 RID: 54593
		INetworkServer GetNetworkingServer(ProtocolManager _protocolManager);

		// Token: 0x0600D542 RID: 54594
		INetworkClient GetNetworkingClient(ProtocolManager _protocolManager);

		// Token: 0x0600D543 RID: 54595
		void UserAdded(PlatformUserIdentifierAbs _id, bool _isPrimary);

		// Token: 0x0600D544 RID: 54596
		string[] GetArgumentsForRelaunch();

		// Token: 0x0600D545 RID: 54597
		void Update();

		// Token: 0x0600D546 RID: 54598
		void LateUpdate();

		// Token: 0x0600D547 RID: 54599
		void Destroy();

		// Token: 0x17001AF0 RID: 6896
		// (get) Token: 0x0600D548 RID: 54600
		IPlatformApi Api { get; }

		// Token: 0x17001AF1 RID: 6897
		// (get) Token: 0x0600D549 RID: 54601
		IUserClient User { get; }

		// Token: 0x17001AF2 RID: 6898
		// (get) Token: 0x0600D54A RID: 54602
		IUserClient UserServer { get; }

		// Token: 0x17001AF3 RID: 6899
		// (get) Token: 0x0600D54B RID: 54603
		IAuthenticationClient AuthenticationClient { get; }

		// Token: 0x17001AF4 RID: 6900
		// (get) Token: 0x0600D54C RID: 54604
		IAuthenticationServer AuthenticationServer { get; }

		// Token: 0x17001AF5 RID: 6901
		// (get) Token: 0x0600D54D RID: 54605
		IList<IServerListInterface> ServerListInterfaces { get; }

		// Token: 0x17001AF6 RID: 6902
		// (get) Token: 0x0600D54E RID: 54606
		IServerListInterface ServerLookupInterface { get; }

		// Token: 0x17001AF7 RID: 6903
		// (get) Token: 0x0600D54F RID: 54607
		IMasterServerAnnouncer ServerListAnnouncer { get; }

		// Token: 0x17001AF8 RID: 6904
		// (get) Token: 0x0600D550 RID: 54608
		IList<IJoinSessionGameInviteListener> InviteListeners { get; }

		// Token: 0x17001AF9 RID: 6905
		// (get) Token: 0x0600D551 RID: 54609
		IMultiplayerInvitationDialog MultiplayerInvitationDialog { get; }

		// Token: 0x17001AFA RID: 6906
		// (get) Token: 0x0600D552 RID: 54610
		ILobbyHost LobbyHost { get; }

		// Token: 0x17001AFB RID: 6907
		// (get) Token: 0x0600D553 RID: 54611
		IPlayerInteractionsRecorder PlayerInteractionsRecorder { get; }

		// Token: 0x17001AFC RID: 6908
		// (get) Token: 0x0600D554 RID: 54612
		IGameplayNotifier GameplayNotifier { get; }

		// Token: 0x17001AFD RID: 6909
		// (get) Token: 0x0600D555 RID: 54613
		IPartyVoice PartyVoice { get; }

		// Token: 0x17001AFE RID: 6910
		// (get) Token: 0x0600D556 RID: 54614
		IUtils Utils { get; }

		// Token: 0x17001AFF RID: 6911
		// (get) Token: 0x0600D557 RID: 54615
		IPlatformMemory Memory { get; }

		// Token: 0x17001B00 RID: 6912
		// (get) Token: 0x0600D558 RID: 54616
		IAntiCheatClient AntiCheatClient { get; }

		// Token: 0x17001B01 RID: 6913
		// (get) Token: 0x0600D559 RID: 54617
		IAntiCheatServer AntiCheatServer { get; }

		// Token: 0x17001B02 RID: 6914
		// (get) Token: 0x0600D55A RID: 54618
		IUserIdentifierMappingService IdMappingService { get; }

		// Token: 0x17001B03 RID: 6915
		// (get) Token: 0x0600D55B RID: 54619
		IUserDetailsService UserDetailsService { get; }

		// Token: 0x17001B04 RID: 6916
		// (get) Token: 0x0600D55C RID: 54620
		IPlayerReporting PlayerReporting { get; }

		// Token: 0x17001B05 RID: 6917
		// (get) Token: 0x0600D55D RID: 54621
		ITextCensor TextCensor { get; }

		// Token: 0x17001B06 RID: 6918
		// (get) Token: 0x0600D55E RID: 54622
		IRemoteFileStorage RemoteFileStorage { get; }

		// Token: 0x17001B07 RID: 6919
		// (get) Token: 0x0600D55F RID: 54623
		IRemotePlayerFileStorage RemotePlayerFileStorage { get; }

		// Token: 0x17001B08 RID: 6920
		// (get) Token: 0x0600D560 RID: 54624
		IList<IEntitlementValidator> EntitlementValidators { get; }

		// Token: 0x17001B09 RID: 6921
		// (get) Token: 0x0600D561 RID: 54625
		PlayerInputManager Input { get; }

		// Token: 0x17001B0A RID: 6922
		// (get) Token: 0x0600D562 RID: 54626
		IVirtualKeyboard VirtualKeyboard { get; }

		// Token: 0x17001B0B RID: 6923
		// (get) Token: 0x0600D563 RID: 54627
		IPlatformSaveGameProvider SaveGameProvider { get; }

		// Token: 0x17001B0C RID: 6924
		// (get) Token: 0x0600D564 RID: 54628
		IUserDataRoaming UserDataRoaming { get; }

		// Token: 0x17001B0D RID: 6925
		// (get) Token: 0x0600D565 RID: 54629
		IAchievementManager AchievementManager { get; }

		// Token: 0x17001B0E RID: 6926
		// (get) Token: 0x0600D566 RID: 54630
		IRichPresence RichPresence { get; }

		// Token: 0x17001B0F RID: 6927
		// (get) Token: 0x0600D567 RID: 54631
		IApplicationStateController ApplicationState { get; }
	}
}
