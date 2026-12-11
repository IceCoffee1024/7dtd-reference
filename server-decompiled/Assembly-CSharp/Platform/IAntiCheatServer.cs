using System;
using System.Runtime.CompilerServices;

namespace Platform
{
	// Token: 0x02001BCB RID: 7115
	public interface IAntiCheatServer : IAntiCheatEncryption, IEncryptionModule
	{
		// Token: 0x0600D4B0 RID: 54448
		void Init(IPlatform _owner);

		// Token: 0x0600D4B1 RID: 54449
		void Update();

		// Token: 0x0600D4B2 RID: 54450
		bool StartServer(AuthenticationSuccessfulCallbackDelegate _authSuccessfulDelegate, KickPlayerDelegate _kickPlayerDelegate);

		// Token: 0x0600D4B3 RID: 54451
		bool RegisterUser(ClientInfo _client);

		// Token: 0x0600D4B4 RID: 54452
		void FreeUser(ClientInfo _client);

		// Token: 0x0600D4B5 RID: 54453
		void HandleMessageFromClient(ClientInfo _cInfo, byte[] _data);

		// Token: 0x0600D4B6 RID: 54454
		void StopServer();

		// Token: 0x0600D4B7 RID: 54455
		void Destroy();

		// Token: 0x0600D4B8 RID: 54456
		bool ServerEacEnabled();

		// Token: 0x0600D4B9 RID: 54457
		bool ServerEacAvailable();

		// Token: 0x0600D4BA RID: 54458
		bool GetHostUserIdAndToken([TupleElementNames(new string[] { "userId", "token" })] out ValueTuple<PlatformUserIdentifierAbs, string> _hostUserIdAndToken);
	}
}
