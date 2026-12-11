using System;
using Platform;

// Token: 0x02000789 RID: 1929
public interface IAuthorizer
{
	// Token: 0x170005DB RID: 1499
	// (get) Token: 0x060039A7 RID: 14759
	int Order { get; }

	// Token: 0x170005DC RID: 1500
	// (get) Token: 0x060039A8 RID: 14760
	string AuthorizerName { get; }

	// Token: 0x170005DD RID: 1501
	// (get) Token: 0x060039A9 RID: 14761
	string StateLocalizationKey { get; }

	// Token: 0x170005DE RID: 1502
	// (get) Token: 0x060039AA RID: 14762
	EPlatformIdentifier PlatformRestriction { get; }

	// Token: 0x170005DF RID: 1503
	// (get) Token: 0x060039AB RID: 14763
	bool AuthorizerActive { get; }

	// Token: 0x060039AC RID: 14764
	void Init(IAuthorizationResponses _authResponsesHandler);

	// Token: 0x060039AD RID: 14765
	void Cleanup();

	// Token: 0x060039AE RID: 14766
	void ServerStart();

	// Token: 0x060039AF RID: 14767
	void ServerStop();

	// Token: 0x060039B0 RID: 14768
	ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?> Authorize(ClientInfo _clientInfo);

	// Token: 0x060039B1 RID: 14769
	void Disconnect(ClientInfo _clientInfo);
}
