using System;
using BhvrKraken.Services;

namespace Platform.Kraken.LoginTicketProviders
{
	// Token: 0x02001D59 RID: 7513
	public class SteamLoginTicketProvider : IKrakenLoginTicketProvider
	{
		// Token: 0x0600DE86 RID: 56966 RVA: 0x004F1524 File Offset: 0x004EF724
		public void RetrieveAuthTicket(IKrakenLoginTicketProvider.AuthTicketDelegate callback)
		{
			PlatformManager.NativePlatform.User.GetLoginTicketForWebApi("7DTD_KRAKEN", delegate(bool success, byte[] byteTicket, string stringTicket)
			{
				callback(success, new KrakenAuthService.LoginData(stringTicket, null), KrakenAuthService.AuthCredentialType.SteamTicket);
			});
		}

		// Token: 0x0400A7FD RID: 43005
		[PublicizedFrom(EAccessModifier.Private)]
		public const string ServiceIdentity = "7DTD_KRAKEN";
	}
}
