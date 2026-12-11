using System;

namespace Platform
{
	// Token: 0x02001BDE RID: 7134
	public interface ILobbyHost
	{
		// Token: 0x17001ADE RID: 6878
		// (get) Token: 0x0600D502 RID: 54530
		string LobbyId { get; }

		// Token: 0x17001ADF RID: 6879
		// (get) Token: 0x0600D503 RID: 54531
		bool IsInLobby { get; }

		// Token: 0x17001AE0 RID: 6880
		// (get) Token: 0x0600D504 RID: 54532 RVA: 0x00010C96 File Offset: 0x0000EE96
		bool AllowClientLobby
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600D505 RID: 54533
		void Init(IPlatform _owner);

		// Token: 0x0600D506 RID: 54534
		void UpdateLobby(GameServerInfo _gameServerInfo);

		// Token: 0x0600D507 RID: 54535
		void JoinLobby(string _lobbyId, Action<LobbyHostJoinResult> _onComplete);

		// Token: 0x0600D508 RID: 54536
		void ExitLobby();

		// Token: 0x0600D509 RID: 54537
		void UpdateGameTimePlayers(ulong _time, int _players);

		// Token: 0x0600D50A RID: 54538 RVA: 0x004D21D4 File Offset: 0x004D03D4
		[PublicizedFrom(EAccessModifier.Protected)]
		public static void NotifyJoinedSession(string sessionId, bool overwriteHostLobby)
		{
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsClient)
			{
				PlatformLobbyId platformLobbyId = new PlatformLobbyId(PlatformManager.NativePlatform.PlatformIdentifier, sessionId);
				SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(NetPackageManager.GetPackage<NetPackageLobbyRegisterClient>().Setup(platformLobbyId, overwriteHostLobby), false);
			}
		}
	}
}
