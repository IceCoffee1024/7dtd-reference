using System;
using System.Collections.Generic;

// Token: 0x0200079E RID: 1950
public interface INetConnection
{
	// Token: 0x06003A2E RID: 14894
	void Disconnect(bool _kick);

	// Token: 0x06003A2F RID: 14895
	bool IsDisconnected();

	// Token: 0x06003A30 RID: 14896
	void GetPackages(List<NetPackage> _dstBuf);

	// Token: 0x06003A31 RID: 14897
	void AddToSendQueue(NetPackage _package);

	// Token: 0x06003A32 RID: 14898
	void AddToSendQueue(List<NetPackage> _packages);

	// Token: 0x06003A33 RID: 14899
	void FlushSendQueue();

	// Token: 0x06003A34 RID: 14900
	void AppendToReaderStream(byte[] _data, int _size);

	// Token: 0x06003A35 RID: 14901
	void UpgradeToFullConnection();

	// Token: 0x06003A36 RID: 14902
	NetConnectionStatistics GetStats();

	// Token: 0x06003A37 RID: 14903
	void SetEncryptionModule(IEncryptionModule _module);
}
