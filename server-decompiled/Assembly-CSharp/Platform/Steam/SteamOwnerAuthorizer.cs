using System;
using UnityEngine.Scripting;

namespace Platform.Steam
{
	// Token: 0x02001CFA RID: 7418
	[Preserve]
	public class SteamOwnerAuthorizer : AuthorizerAbs
	{
		// Token: 0x17001BDF RID: 7135
		// (get) Token: 0x0600DB78 RID: 56184 RVA: 0x004E87CD File Offset: 0x004E69CD
		public override int Order
		{
			get
			{
				return 430;
			}
		}

		// Token: 0x17001BE0 RID: 7136
		// (get) Token: 0x0600DB79 RID: 56185 RVA: 0x004E87D4 File Offset: 0x004E69D4
		public override string AuthorizerName
		{
			get
			{
				return "SteamFamily";
			}
		}

		// Token: 0x17001BE1 RID: 7137
		// (get) Token: 0x0600DB7A RID: 56186 RVA: 0x0001FF22 File Offset: 0x0001E122
		public override string StateLocalizationKey
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001BE2 RID: 7138
		// (get) Token: 0x0600DB7B RID: 56187 RVA: 0x0004700E File Offset: 0x0004520E
		public override EPlatformIdentifier PlatformRestriction
		{
			get
			{
				return EPlatformIdentifier.Steam;
			}
		}

		// Token: 0x0600DB7C RID: 56188 RVA: 0x004E87DC File Offset: 0x004E69DC
		public override ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?> Authorize(ClientInfo _clientInfo)
		{
			UserIdentifierSteam userIdentifierSteam = (UserIdentifierSteam)_clientInfo.PlatformId;
			UserIdentifierSteam ownerId = userIdentifierSteam.OwnerId;
			DateTime dateTime;
			string text;
			if (GameManager.Instance.adminTools != null && ownerId != null && !userIdentifierSteam.Equals(ownerId) && GameManager.Instance.adminTools.Blacklist.IsBanned(ownerId, out dateTime, out text))
			{
				return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncDeny, new GameUtils.KickPlayerData?(new GameUtils.KickPlayerData(GameUtils.EKickReason.Banned, 0, dateTime, text)));
			}
			return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncAllow, null);
		}
	}
}
