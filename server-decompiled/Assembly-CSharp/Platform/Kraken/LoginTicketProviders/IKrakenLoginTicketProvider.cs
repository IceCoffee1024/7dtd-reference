using System;
using BhvrKraken.Services;

namespace Platform.Kraken.LoginTicketProviders
{
	// Token: 0x02001D55 RID: 7509
	public interface IKrakenLoginTicketProvider
	{
		// Token: 0x0600DE7D RID: 56957
		void RetrieveAuthTicket(IKrakenLoginTicketProvider.AuthTicketDelegate callback);

		// Token: 0x02001D56 RID: 7510
		// (Invoke) Token: 0x0600DE7F RID: 56959
		public delegate void AuthTicketDelegate(bool bSuccess, KrakenAuthService.LoginData loginData, KrakenAuthService.AuthCredentialType credentialType);
	}
}
