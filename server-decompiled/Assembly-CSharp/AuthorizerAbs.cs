using System;
using Platform;

// Token: 0x0200078A RID: 1930
public abstract class AuthorizerAbs : IAuthorizer
{
	// Token: 0x170005E0 RID: 1504
	// (get) Token: 0x060039B2 RID: 14770
	public abstract int Order { get; }

	// Token: 0x170005E1 RID: 1505
	// (get) Token: 0x060039B3 RID: 14771
	public abstract string AuthorizerName { get; }

	// Token: 0x170005E2 RID: 1506
	// (get) Token: 0x060039B4 RID: 14772
	public abstract string StateLocalizationKey { get; }

	// Token: 0x170005E3 RID: 1507
	// (get) Token: 0x060039B5 RID: 14773 RVA: 0x001332FD File Offset: 0x001314FD
	public virtual EPlatformIdentifier PlatformRestriction
	{
		get
		{
			return EPlatformIdentifier.Count;
		}
	}

	// Token: 0x170005E4 RID: 1508
	// (get) Token: 0x060039B6 RID: 14774 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool AuthorizerActive
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060039B7 RID: 14775 RVA: 0x001798E9 File Offset: 0x00177AE9
	public virtual void Init(IAuthorizationResponses _authResponsesHandler)
	{
		this.authResponsesHandler = _authResponsesHandler;
	}

	// Token: 0x060039B8 RID: 14776 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Cleanup()
	{
	}

	// Token: 0x060039B9 RID: 14777 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void ServerStart()
	{
	}

	// Token: 0x060039BA RID: 14778 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void ServerStop()
	{
	}

	// Token: 0x060039BB RID: 14779
	public abstract ValueTuple<EAuthorizerSyncResult, GameUtils.KickPlayerData?> Authorize(ClientInfo _clientInfo);

	// Token: 0x060039BC RID: 14780 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Disconnect(ClientInfo _clientInfo)
	{
	}

	// Token: 0x060039BD RID: 14781 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Protected)]
	public AuthorizerAbs()
	{
	}

	// Token: 0x04002F85 RID: 12165
	[PublicizedFrom(EAccessModifier.Protected)]
	public IAuthorizationResponses authResponsesHandler;
}
