using System;
using UnityEngine.Scripting;

// Token: 0x02000793 RID: 1939
[Preserve]
public class LegacyModAuthorizer : AuthorizerAbs
{
	// Token: 0x170005FD RID: 1533
	// (get) Token: 0x060039E6 RID: 14822 RVA: 0x00179DDC File Offset: 0x00177FDC
	public override int Order
	{
		get
		{
			return 150;
		}
	}

	// Token: 0x170005FE RID: 1534
	// (get) Token: 0x060039E7 RID: 14823 RVA: 0x00179DE3 File Offset: 0x00177FE3
	public override string AuthorizerName
	{
		get
		{
			return "LegacyModAuthorizations";
		}
	}

	// Token: 0x170005FF RID: 1535
	// (get) Token: 0x060039E8 RID: 14824 RVA: 0x0001FF22 File Offset: 0x0001E122
	public override string StateLocalizationKey
	{
		get
		{
			return null;
		}
	}

	// Token: 0x060039E9 RID: 14825 RVA: 0x00179DEC File Offset: 0x00177FEC
	public override ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?> Authorize(ClientInfo _clientInfo)
	{
		ModEvents.SPlayerLoginData splayerLoginData = new ModEvents.SPlayerLoginData(_clientInfo, _clientInfo.compatibilityVersion);
		ValueTuple<ModEvents.EModEventResult, Mod> valueTuple = ModEvents.PlayerLogin.Invoke(ref splayerLoginData);
		ModEvents.EModEventResult item = valueTuple.Item1;
		Mod item2 = valueTuple.Item2;
		if (item == ModEvents.EModEventResult.StopHandlersAndVanilla)
		{
			Log.Out("Denying login from mod: " + item2.Name);
			EAuthorizerSyncResult eauthorizerSyncResult = EAuthorizerSyncResult.SyncDeny;
			GameUtils.EKickReason ekickReason = GameUtils.EKickReason.ModDecision;
			int num = 0;
			string customMessage = splayerLoginData.CustomMessage;
			return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(eauthorizerSyncResult, new GameUtils.KickPlayerData?(new GameUtils.KickPlayerData(ekickReason, num, default(DateTime), customMessage)));
		}
		return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.SyncAllow, null);
	}
}
