using System;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000798 RID: 1944
[Preserve]
public class CrossplayAuthorizer : AuthorizerAbs
{
	// Token: 0x1700060F RID: 1551
	// (get) Token: 0x06003A0C RID: 14860 RVA: 0x0017A490 File Offset: 0x00178690
	public override int Order
	{
		get
		{
			return 550;
		}
	}

	// Token: 0x17000610 RID: 1552
	// (get) Token: 0x06003A0D RID: 14861 RVA: 0x0017A497 File Offset: 0x00178697
	public override string AuthorizerName
	{
		get
		{
			return "Crossplay";
		}
	}

	// Token: 0x17000611 RID: 1553
	// (get) Token: 0x06003A0E RID: 14862 RVA: 0x0001FF22 File Offset: 0x0001E122
	public override string StateLocalizationKey
	{
		get
		{
			return null;
		}
	}

	// Token: 0x06003A0F RID: 14863 RVA: 0x0017A4A0 File Offset: 0x001786A0
	public override ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?> Authorize(ClientInfo _clientInfo)
	{
		bool @bool = GamePrefs.GetBool(EnumGamePrefs.ServerAllowCrossplay);
		IUserClient user = PlatformManager.MultiPlatform.User;
		bool flag = user == null || user.Permissions.HasCrossplay();
		if (@bool && flag)
		{
			return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncAllow, null);
		}
		if (_clientInfo.device.ToPlayGroup() != DeviceFlag.StandaloneWindows.ToPlayGroup())
		{
			return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncDeny, new GameUtils.KickPlayerData?(new GameUtils.KickPlayerData(GameUtils.EKickReason.CrossplayDisabled, 0, default(DateTime), "")));
		}
		return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncAllow, null);
	}
}
