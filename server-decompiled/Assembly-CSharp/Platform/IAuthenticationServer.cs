using System;

namespace Platform
{
	// Token: 0x02001BD4 RID: 7124
	public interface IAuthenticationServer
	{
		// Token: 0x0600D4DF RID: 54495
		void Init(IPlatform _owner);

		// Token: 0x0600D4E0 RID: 54496
		EBeginUserAuthenticationResult AuthenticateUser(ClientInfo _cInfo);

		// Token: 0x0600D4E1 RID: 54497
		void RemoveUser(ClientInfo _cInfo);

		// Token: 0x0600D4E2 RID: 54498
		void StartServer(AuthenticationSuccessfulCallbackDelegate _authSuccessfulDelegate, KickPlayerDelegate _kickPlayerDelegate);

		// Token: 0x0600D4E3 RID: 54499
		void StartServerSteamGroups(SteamGroupStatusResponse _groupStatusResponseDelegate);

		// Token: 0x0600D4E4 RID: 54500
		void StopServer();

		// Token: 0x0600D4E5 RID: 54501
		bool RequestUserInGroupStatus(ClientInfo _cInfo, string _steamIdGroup);
	}
}
