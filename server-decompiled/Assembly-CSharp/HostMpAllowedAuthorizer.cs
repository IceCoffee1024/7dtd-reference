using System;
using UnityEngine.Scripting;

// Token: 0x0200078D RID: 1933
[Preserve]
public class HostMpAllowedAuthorizer : AuthorizerAbs
{
	// Token: 0x170005EB RID: 1515
	// (get) Token: 0x060039C8 RID: 14792 RVA: 0x001799EA File Offset: 0x00177BEA
	public override int Order
	{
		get
		{
			return 41;
		}
	}

	// Token: 0x170005EC RID: 1516
	// (get) Token: 0x060039C9 RID: 14793 RVA: 0x001799EE File Offset: 0x00177BEE
	public override string AuthorizerName
	{
		get
		{
			return "MpHostAllowed";
		}
	}

	// Token: 0x170005ED RID: 1517
	// (get) Token: 0x060039CA RID: 14794 RVA: 0x0001FF22 File Offset: 0x0001E122
	public override string StateLocalizationKey
	{
		get
		{
			return null;
		}
	}

	// Token: 0x060039CB RID: 14795 RVA: 0x001799F8 File Offset: 0x00177BF8
	public override ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?> Authorize(ClientInfo _clientInfo)
	{
		if (!PermissionsManager.IsMultiplayerAllowed() || !PermissionsManager.CanHostMultiplayer())
		{
			return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncDeny, new GameUtils.KickPlayerData?(new GameUtils.KickPlayerData(GameUtils.EKickReason.MultiplayerBlockedForHostAccount, 0, default(DateTime), "")));
		}
		return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncAllow, null);
	}
}
