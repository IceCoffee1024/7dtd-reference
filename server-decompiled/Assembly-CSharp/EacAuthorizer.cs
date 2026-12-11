using System;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000799 RID: 1945
[Preserve]
public class EacAuthorizer : AuthorizerAbs
{
	// Token: 0x17000612 RID: 1554
	// (get) Token: 0x06003A11 RID: 14865 RVA: 0x0017A528 File Offset: 0x00178728
	public override int Order
	{
		get
		{
			return 600;
		}
	}

	// Token: 0x17000613 RID: 1555
	// (get) Token: 0x06003A12 RID: 14866 RVA: 0x0017A52F File Offset: 0x0017872F
	public override string AuthorizerName
	{
		get
		{
			return "EAC";
		}
	}

	// Token: 0x17000614 RID: 1556
	// (get) Token: 0x06003A13 RID: 14867 RVA: 0x0017A536 File Offset: 0x00178736
	public override string StateLocalizationKey
	{
		get
		{
			return "authstate_eac";
		}
	}

	// Token: 0x17000615 RID: 1557
	// (get) Token: 0x06003A14 RID: 14868 RVA: 0x0017A53D File Offset: 0x0017873D
	public override bool AuthorizerActive
	{
		get
		{
			IAntiCheatServer antiCheatServer = PlatformManager.MultiPlatform.AntiCheatServer;
			return antiCheatServer != null && antiCheatServer.ServerEacEnabled();
		}
	}

	// Token: 0x06003A15 RID: 14869 RVA: 0x0017A554 File Offset: 0x00178754
	public override void ServerStart()
	{
		base.ServerStart();
		IAntiCheatServer antiCheatServer = PlatformManager.MultiPlatform.AntiCheatServer;
		if (antiCheatServer == null)
		{
			return;
		}
		antiCheatServer.StartServer(new AuthenticationSuccessfulCallbackDelegate(this.authPlayerEacSuccessfulCallback), new KickPlayerDelegate(this.kickPlayerCallback));
	}

	// Token: 0x06003A16 RID: 14870 RVA: 0x0017A589 File Offset: 0x00178789
	public override void ServerStop()
	{
		base.ServerStop();
		IAntiCheatServer antiCheatServer = PlatformManager.MultiPlatform.AntiCheatServer;
		if (antiCheatServer == null)
		{
			return;
		}
		antiCheatServer.StopServer();
	}

	// Token: 0x06003A17 RID: 14871 RVA: 0x0017A5A8 File Offset: 0x001787A8
	public override ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?> Authorize(ClientInfo _clientInfo)
	{
		IAntiCheatServer antiCheatServer = PlatformManager.MultiPlatform.AntiCheatServer;
		if (antiCheatServer != null)
		{
			antiCheatServer.RegisterUser(_clientInfo);
		}
		return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.WaitAsync, null);
	}

	// Token: 0x06003A18 RID: 14872 RVA: 0x0017A5DB File Offset: 0x001787DB
	[PublicizedFrom(EAccessModifier.Private)]
	public void authPlayerEacSuccessfulCallback(ClientInfo _cInfo)
	{
		_cInfo.acAuthDone = true;
		this.authResponsesHandler.AuthorizationAccepted(this, _cInfo);
	}

	// Token: 0x06003A19 RID: 14873 RVA: 0x0017A02F File Offset: 0x0017822F
	[PublicizedFrom(EAccessModifier.Private)]
	public void kickPlayerCallback(ClientInfo _cInfo, GameUtils.KickPlayerData _kickData)
	{
		this.authResponsesHandler.AuthorizationDenied(this, _cInfo, _kickData);
	}

	// Token: 0x06003A1A RID: 14874 RVA: 0x0017A5F1 File Offset: 0x001787F1
	public override void Disconnect(ClientInfo _clientInfo)
	{
		IAntiCheatServer antiCheatServer = PlatformManager.MultiPlatform.AntiCheatServer;
		if (antiCheatServer == null)
		{
			return;
		}
		antiCheatServer.FreeUser(_clientInfo);
	}
}
