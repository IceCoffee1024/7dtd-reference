using System;
using System.IO;

// Token: 0x0200079C RID: 1948
public interface IEncryptionModule
{
	// Token: 0x06003A2B RID: 14891
	bool EncryptStream(ClientInfo _cInfo, MemoryStream _stream);

	// Token: 0x06003A2C RID: 14892
	bool DecryptStream(ClientInfo _cInfo, MemoryStream _stream);
}
