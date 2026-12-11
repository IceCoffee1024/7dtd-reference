using System;
using BhvrKraken.Services;

namespace Platform.Kraken.LoginTicketProviders
{
	// Token: 0x02001D57 RID: 7511
	public class PsnLoginTicketProvider : IKrakenLoginTicketProvider
	{
		// Token: 0x0600DE82 RID: 56962 RVA: 0x004F14D4 File Offset: 0x004EF6D4
		public void RetrieveAuthTicket(IKrakenLoginTicketProvider.AuthTicketDelegate callback)
		{
			PlatformManager.NativePlatform.User.GetLoginTicketForWebApi("", delegate(bool success, byte[] byteTicket, string stringTicket)
			{
				callback(success, new KrakenAuthService.LoginData(stringTicket, null), KrakenAuthService.AuthCredentialType.PsnToken);
			});
		}
	}
}
