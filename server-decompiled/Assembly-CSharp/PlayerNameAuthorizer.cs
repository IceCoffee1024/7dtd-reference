using System;
using UnityEngine.Scripting;

// Token: 0x0200078B RID: 1931
[Preserve]
public class PlayerNameAuthorizer : AuthorizerAbs
{
	// Token: 0x170005E5 RID: 1509
	// (get) Token: 0x060039BE RID: 14782 RVA: 0x000F6BB1 File Offset: 0x000F4DB1
	public override int Order
	{
		get
		{
			return 20;
		}
	}

	// Token: 0x170005E6 RID: 1510
	// (get) Token: 0x060039BF RID: 14783 RVA: 0x001798F2 File Offset: 0x00177AF2
	public override string AuthorizerName
	{
		get
		{
			return "PlayerName";
		}
	}

	// Token: 0x170005E7 RID: 1511
	// (get) Token: 0x060039C0 RID: 14784 RVA: 0x0001FF22 File Offset: 0x0001E122
	public override string StateLocalizationKey
	{
		get
		{
			return null;
		}
	}

	// Token: 0x060039C1 RID: 14785 RVA: 0x001798FC File Offset: 0x00177AFC
	public override ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?> Authorize(ClientInfo _clientInfo)
	{
		if (string.IsNullOrEmpty(_clientInfo.playerName))
		{
			return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncDeny, new GameUtils.KickPlayerData?(new GameUtils.KickPlayerData(GameUtils.EKickReason.EmptyNameOrPlayerID, 0, default(DateTime), "")));
		}
		return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncAllow, null);
	}
}
