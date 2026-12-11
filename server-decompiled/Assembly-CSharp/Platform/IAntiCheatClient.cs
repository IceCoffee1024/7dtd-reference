using System;
using System.Runtime.CompilerServices;

namespace Platform
{
	// Token: 0x02001BC9 RID: 7113
	public interface IAntiCheatClient : IAntiCheatEncryption, IEncryptionModule
	{
		// Token: 0x0600D4A7 RID: 54439
		void Init(IPlatform _owner);

		// Token: 0x0600D4A8 RID: 54440
		bool ClientAntiCheatEnabled();

		// Token: 0x0600D4A9 RID: 54441
		bool GetUnhandledViolationMessage(out string _message);

		// Token: 0x0600D4AA RID: 54442
		void WaitForRemoteAuth(Action onRemoteAuthSkippedOrComplete);

		// Token: 0x0600D4AB RID: 54443
		void ConnectToServer([TupleElementNames(new string[] { "userId", "token" })] ValueTuple<PlatformUserIdentifierAbs, string> hostUserAndToken, Action onNoAntiCheatOrConnectionComplete, Action<string> onConnectionFailed);

		// Token: 0x0600D4AC RID: 54444
		void HandleMessageFromServer(byte[] _data);

		// Token: 0x0600D4AD RID: 54445
		void DisconnectFromServer();

		// Token: 0x0600D4AE RID: 54446
		void Destroy();
	}
}
