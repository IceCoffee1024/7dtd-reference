using System;
using UnityEngine.Scripting;

// Token: 0x0200079B RID: 1947
[Preserve]
public class AuthFinalizer : AuthorizerAbs
{
	// Token: 0x06003A25 RID: 14885 RVA: 0x0017A732 File Offset: 0x00178932
	public AuthFinalizer()
	{
		AuthFinalizer.Instance = this;
	}

	// Token: 0x17000619 RID: 1561
	// (get) Token: 0x06003A26 RID: 14886 RVA: 0x0017A740 File Offset: 0x00178940
	public override int Order
	{
		get
		{
			return 999;
		}
	}

	// Token: 0x1700061A RID: 1562
	// (get) Token: 0x06003A27 RID: 14887 RVA: 0x0017A747 File Offset: 0x00178947
	public override string AuthorizerName
	{
		get
		{
			return "Finalizer";
		}
	}

	// Token: 0x1700061B RID: 1563
	// (get) Token: 0x06003A28 RID: 14888 RVA: 0x0001FF22 File Offset: 0x0001E122
	public override string StateLocalizationKey
	{
		get
		{
			return null;
		}
	}

	// Token: 0x06003A29 RID: 14889 RVA: 0x0017A750 File Offset: 0x00178950
	public override ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?> Authorize(ClientInfo _clientInfo)
	{
		_clientInfo.SendPackage(NetPackageManager.GetPackage<NetPackageAuthConfirmation>().Setup());
		return new ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?>(EAuthorizerSyncResult.WaitAsync, null);
	}

	// Token: 0x06003A2A RID: 14890 RVA: 0x0017A020 File Offset: 0x00178220
	public void ReplyReceived(ClientInfo _cInfo)
	{
		this.authResponsesHandler.AuthorizationAccepted(this, _cInfo);
	}

	// Token: 0x04002F86 RID: 12166
	public static AuthFinalizer Instance;
}
