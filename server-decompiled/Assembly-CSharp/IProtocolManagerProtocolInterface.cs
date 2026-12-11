using System;

// Token: 0x020008A0 RID: 2208
public interface IProtocolManagerProtocolInterface
{
	// Token: 0x170006C1 RID: 1729
	// (get) Token: 0x06003FA2 RID: 16290
	bool IsServer { get; }

	// Token: 0x170006C2 RID: 1730
	// (get) Token: 0x06003FA3 RID: 16291
	bool IsClient { get; }

	// Token: 0x06003FA4 RID: 16292
	void InvalidPasswordEv();

	// Token: 0x06003FA5 RID: 16293
	void ConnectionFailedEv(string _msg);

	// Token: 0x06003FA6 RID: 16294
	void DisconnectedFromServerEv(string _msg);
}
