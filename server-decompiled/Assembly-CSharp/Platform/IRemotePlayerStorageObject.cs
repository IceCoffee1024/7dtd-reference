using System;

namespace Platform
{
	// Token: 0x02001C0B RID: 7179
	public interface IRemotePlayerStorageObject
	{
		// Token: 0x0600D603 RID: 54787
		void ReadInto(PooledBinaryReader _reader);

		// Token: 0x0600D604 RID: 54788
		void WriteFrom(PooledBinaryWriter _writer);
	}
}
