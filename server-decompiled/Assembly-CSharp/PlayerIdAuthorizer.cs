using System;
using UnityEngine.Scripting;

// Token: 0x0200078E RID: 1934
[Preserve]
public class PlayerIdAuthorizer : AuthorizerAbs
{
	// Token: 0x170005EE RID: 1518
	// (get) Token: 0x060039CD RID: 14797 RVA: 0x00179A44 File Offset: 0x00177C44
	public override int Order
	{
		get
		{
			return 50;
		}
	}

	// Token: 0x170005EF RID: 1519
	// (get) Token: 0x060039CE RID: 14798 RVA: 0x00179A48 File Offset: 0x00177C48
	public override string AuthorizerName
	{
		get
		{
			return "PlayerId";
		}
	}

	// Token: 0x170005F0 RID: 1520
	// (get) Token: 0x060039CF RID: 14799 RVA: 0x0001FF22 File Offset: 0x0001E122
	public override string StateLocalizationKey
	{
		get
		{
			return null;
		}
	}

	// Token: 0x060039D0 RID: 14800 RVA: 0x00179A50 File Offset: 0x00177C50
	public override ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?> Authorize(ClientInfo _clientInfo)
	{
		if (_clientInfo.PlatformId == null)
		{
			return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncDeny, new GameUtils.KickPlayerData?(new GameUtils.KickPlayerData(GameUtils.EKickReason.EmptyNameOrPlayerID, 0, default(DateTime), "")));
		}
		return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncAllow, null);
	}
}
