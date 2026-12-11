using System;
using UnityEngine.Scripting;

// Token: 0x02000790 RID: 1936
[Preserve]
public class VersionAuthorizer : AuthorizerAbs
{
	// Token: 0x170005F4 RID: 1524
	// (get) Token: 0x060039D7 RID: 14807 RVA: 0x00179B56 File Offset: 0x00177D56
	public override int Order
	{
		get
		{
			return 70;
		}
	}

	// Token: 0x170005F5 RID: 1525
	// (get) Token: 0x060039D8 RID: 14808 RVA: 0x00179B5A File Offset: 0x00177D5A
	public override string AuthorizerName
	{
		get
		{
			return "VersionCheck";
		}
	}

	// Token: 0x170005F6 RID: 1526
	// (get) Token: 0x060039D9 RID: 14809 RVA: 0x0001FF22 File Offset: 0x0001E122
	public override string StateLocalizationKey
	{
		get
		{
			return null;
		}
	}

	// Token: 0x060039DA RID: 14810 RVA: 0x00179B64 File Offset: 0x00177D64
	public override ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?> Authorize(ClientInfo _clientInfo)
	{
		if (!string.Equals(Constants.cVersionInformation.LongStringNoBuild, _clientInfo.compatibilityVersion, StringComparison.Ordinal))
		{
			EAuthorizerSyncResult eauthorizerSyncResult = EAuthorizerSyncResult.SyncDeny;
			GameUtils.EKickReason ekickReason = GameUtils.EKickReason.VersionMismatch;
			int num = 0;
			string longStringNoBuild = Constants.cVersionInformation.LongStringNoBuild;
			return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(eauthorizerSyncResult, new GameUtils.KickPlayerData?(new GameUtils.KickPlayerData(ekickReason, num, default(DateTime), longStringNoBuild)));
		}
		return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncAllow, null);
	}
}
