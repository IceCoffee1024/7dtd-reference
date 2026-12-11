using System;

namespace Platform
{
	// Token: 0x02001BD0 RID: 7120
	public interface IAuthenticationClient
	{
		// Token: 0x0600D4CC RID: 54476
		void Init(IPlatform _owner);

		// Token: 0x0600D4CD RID: 54477
		string GetAuthTicket();

		// Token: 0x0600D4CE RID: 54478
		void AuthenticateServer(ClientAuthenticateServerContext _context);

		// Token: 0x0600D4CF RID: 54479
		void Destroy();
	}
}
