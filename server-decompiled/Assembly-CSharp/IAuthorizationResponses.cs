using System;

// Token: 0x02000772 RID: 1906
public interface IAuthorizationResponses
{
	// Token: 0x060038B3 RID: 14515
	void AuthorizationDenied(IAuthorizer _authorizer, ClientInfo _clientInfo, GameUtils.KickPlayerData _kickPlayerData);

	// Token: 0x060038B4 RID: 14516
	void AuthorizationAccepted(IAuthorizer _authorizer, ClientInfo _clientInfo);
}
