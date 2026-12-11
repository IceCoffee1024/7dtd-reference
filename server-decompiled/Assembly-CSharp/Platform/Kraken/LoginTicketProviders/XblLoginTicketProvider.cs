using System;
using System.Collections.Generic;
using BhvrKraken.Services;

namespace Platform.Kraken.LoginTicketProviders
{
	// Token: 0x02001D5B RID: 7515
	public class XblLoginTicketProvider : IKrakenLoginTicketProvider
	{
		// Token: 0x0600DE8A RID: 56970 RVA: 0x004F1574 File Offset: 0x004EF774
		public void RetrieveAuthTicket(IKrakenLoginTicketProvider.AuthTicketDelegate callback)
		{
			PlatformManager.NativePlatform.User.GetLoginTicketForWebApi("", delegate(bool success, byte[] byteTicket, string stringTicket)
			{
				KrakenAuthService.LoginData loginData = null;
				if (success)
				{
					string[] array = ((stringTicket != null) ? stringTicket.Split(';', StringSplitOptions.None) : null);
					if (array != null && array.Length == 2)
					{
						string text = array[1];
						Dictionary<string, string> dictionary = new Dictionary<string, string>();
						dictionary["User_Hash"] = array[0].Replace("XBL3.0 x=", "");
						loginData = new KrakenAuthService.LoginData(text, dictionary);
					}
				}
				callback(success, loginData, KrakenAuthService.AuthCredentialType.XstsToken);
			});
		}

		// Token: 0x0400A7FF RID: 43007
		[PublicizedFrom(EAccessModifier.Private)]
		public const string AuthHeader = "XBL3.0 x=";

		// Token: 0x0400A800 RID: 43008
		[PublicizedFrom(EAccessModifier.Private)]
		public const char Separator = ';';
	}
}
