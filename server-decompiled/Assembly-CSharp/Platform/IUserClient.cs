using System;
using System.Collections;
using System.Collections.Generic;

namespace Platform
{
	// Token: 0x02001C1D RID: 7197
	public interface IUserClient
	{
		// Token: 0x17001B24 RID: 6948
		// (get) Token: 0x0600D644 RID: 54852
		EUserStatus UserStatus { get; }

		// Token: 0x14000125 RID: 293
		// (add) Token: 0x0600D645 RID: 54853
		// (remove) Token: 0x0600D646 RID: 54854
		event Action<IPlatform> UserLoggedIn;

		// Token: 0x14000126 RID: 294
		// (add) Token: 0x0600D647 RID: 54855
		// (remove) Token: 0x0600D648 RID: 54856
		event UserBlocksChangedCallback UserBlocksChanged;

		// Token: 0x17001B25 RID: 6949
		// (get) Token: 0x0600D649 RID: 54857
		PlatformUserIdentifierAbs PlatformUserId { get; }

		// Token: 0x0600D64A RID: 54858
		void Init(IPlatform _owner);

		// Token: 0x0600D64B RID: 54859
		void Login(LoginUserCallback _delegate);

		// Token: 0x0600D64C RID: 54860
		void PlayOffline(LoginUserCallback _delegate);

		// Token: 0x0600D64D RID: 54861 RVA: 0x00010C96 File Offset: 0x0000EE96
		EMatchmakingGroup GetMatchmakingGroup()
		{
			return EMatchmakingGroup.Dev;
		}

		// Token: 0x0600D64E RID: 54862
		void StartAdvertisePlaying(GameServerInfo _serverInfo);

		// Token: 0x0600D64F RID: 54863
		void StopAdvertisePlaying();

		// Token: 0x0600D650 RID: 54864
		void GetLoginTicket(Action<bool, byte[], string> _callback);

		// Token: 0x0600D651 RID: 54865
		void GetLoginTicketForWebApi(string _identity, Action<bool, byte[], string> _callback);

		// Token: 0x0600D652 RID: 54866
		string GetFriendName(PlatformUserIdentifierAbs _playerId);

		// Token: 0x0600D653 RID: 54867
		bool IsFriend(PlatformUserIdentifierAbs _playerId);

		// Token: 0x0600D654 RID: 54868 RVA: 0x00010C96 File Offset: 0x0000EE96
		bool CanShowProfile(PlatformUserIdentifierAbs _playerId)
		{
			return false;
		}

		// Token: 0x0600D655 RID: 54869 RVA: 0x000027FC File Offset: 0x000009FC
		void ShowProfile(PlatformUserIdentifierAbs _playerId)
		{
		}

		// Token: 0x17001B26 RID: 6950
		// (get) Token: 0x0600D656 RID: 54870
		EUserPerms Permissions { get; }

		// Token: 0x0600D657 RID: 54871
		string GetPermissionDenyReason(EUserPerms _perms);

		// Token: 0x0600D658 RID: 54872
		IEnumerator ResolvePermissions(EUserPerms _perms, bool _canPrompt, CoroutineCancellationToken cancellationToken = null);

		// Token: 0x0600D659 RID: 54873
		IEnumerator ResolveUserBlocks(IReadOnlyList<IPlatformUserBlockedResults> _results);

		// Token: 0x0600D65A RID: 54874
		void Destroy();
	}
}
