using System;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000795 RID: 1941
[Preserve]
public class FriendsAuthorizer : AuthorizerAbs
{
	// Token: 0x17000603 RID: 1539
	// (get) Token: 0x060039F5 RID: 14837 RVA: 0x0017A07D File Offset: 0x0017827D
	public override int Order
	{
		get
		{
			return 450;
		}
	}

	// Token: 0x17000604 RID: 1540
	// (get) Token: 0x060039F6 RID: 14838 RVA: 0x0017A084 File Offset: 0x00178284
	public override string AuthorizerName
	{
		get
		{
			return "Friends";
		}
	}

	// Token: 0x17000605 RID: 1541
	// (get) Token: 0x060039F7 RID: 14839 RVA: 0x0001FF22 File Offset: 0x0001E122
	public override string StateLocalizationKey
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17000606 RID: 1542
	// (get) Token: 0x060039F8 RID: 14840 RVA: 0x0017A08B File Offset: 0x0017828B
	public override bool AuthorizerActive
	{
		get
		{
			return !GameManager.IsDedicatedServer && GamePrefs.GetInt(EnumGamePrefs.ServerVisibility) == 1;
		}
	}

	// Token: 0x060039F9 RID: 14841 RVA: 0x0017A0A4 File Offset: 0x001782A4
	public override ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?> Authorize(ClientInfo _clientInfo)
	{
		if (PlatformManager.NativePlatform.User.IsFriend(_clientInfo.PlatformId))
		{
			return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncAllow, null);
		}
		DiscordManager.DiscordUser user;
		if (_clientInfo.DiscordUserId > 0UL && (user = DiscordManager.Instance.GetUser(_clientInfo.DiscordUserId)) != null && user.IsFriend)
		{
			return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncAllow, null);
		}
		return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncDeny, new GameUtils.KickPlayerData?(new GameUtils.KickPlayerData(GameUtils.EKickReason.FriendsOnly, 0, default(DateTime), "")));
	}
}
