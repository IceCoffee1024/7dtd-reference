using System;

namespace Platform.XBL.Save.MasterFileTable
{
	// Token: 0x02001CDA RID: 7386
	public interface IMigratable
	{
		// Token: 0x17001BAF RID: 7087
		// (get) Token: 0x0600DA37 RID: 55863
		ushort Version { get; }

		// Token: 0x0600DA38 RID: 55864
		void Write(PooledBinaryWriter writer);

		// Token: 0x0600DA39 RID: 55865
		void Read(PooledBinaryReader reader);
	}
}
