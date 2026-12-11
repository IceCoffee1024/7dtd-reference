using System;
using Platform;
using UnityEngine.Scripting;

// Token: 0x0200078C RID: 1932
[Preserve]
public class ServerStateAuthorizer : AuthorizerAbs
{
	// Token: 0x170005E8 RID: 1512
	// (get) Token: 0x060039C3 RID: 14787 RVA: 0x00106CC5 File Offset: 0x00104EC5
	public override int Order
	{
		get
		{
			return 30;
		}
	}

	// Token: 0x170005E9 RID: 1513
	// (get) Token: 0x060039C4 RID: 14788 RVA: 0x0017994E File Offset: 0x00177B4E
	public override string AuthorizerName
	{
		get
		{
			return "ServerState";
		}
	}

	// Token: 0x170005EA RID: 1514
	// (get) Token: 0x060039C5 RID: 14789 RVA: 0x0001FF22 File Offset: 0x0001E122
	public override string StateLocalizationKey
	{
		get
		{
			return null;
		}
	}

	// Token: 0x060039C6 RID: 14790 RVA: 0x00179958 File Offset: 0x00177B58
	public override ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?> Authorize(ClientInfo _clientInfo)
	{
		IMasterServerAnnouncer serverListAnnouncer = PlatformManager.MultiPlatform.ServerListAnnouncer;
		if ((serverListAnnouncer != null && !serverListAnnouncer.GameServerInitialized) || !GameManager.Instance.gameStateManager.IsGameStarted())
		{
			return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncDeny, new GameUtils.KickPlayerData?(new GameUtils.KickPlayerData(GameUtils.EKickReason.GameStillLoading, 0, default(DateTime), "")));
		}
		if (GameStats.GetInt(EnumGameStats.GameState) == 2)
		{
			return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncDeny, new GameUtils.KickPlayerData?(new GameUtils.KickPlayerData(GameUtils.EKickReason.GamePaused, 0, default(DateTime), "")));
		}
		return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncAllow, null);
	}
}
