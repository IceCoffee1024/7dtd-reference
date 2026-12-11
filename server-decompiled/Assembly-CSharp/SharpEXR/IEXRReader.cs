using System;

namespace SharpEXR
{
	// Token: 0x02001726 RID: 5926
	public interface IEXRReader : IDisposable
	{
		// Token: 0x0600B8F5 RID: 47349
		byte ReadByte();

		// Token: 0x0600B8F6 RID: 47350
		int ReadInt32();

		// Token: 0x0600B8F7 RID: 47351
		uint ReadUInt32();

		// Token: 0x0600B8F8 RID: 47352
		Half ReadHalf();

		// Token: 0x0600B8F9 RID: 47353
		float ReadSingle();

		// Token: 0x0600B8FA RID: 47354
		double ReadDouble();

		// Token: 0x0600B8FB RID: 47355
		string ReadNullTerminatedString(int maxLength);

		// Token: 0x0600B8FC RID: 47356
		string ReadString(int length);

		// Token: 0x0600B8FD RID: 47357
		string ReadString();

		// Token: 0x0600B8FE RID: 47358
		byte[] ReadBytes(int count);

		// Token: 0x0600B8FF RID: 47359
		void CopyBytes(byte[] dest, int offset, int count);

		// Token: 0x1700174A RID: 5962
		// (get) Token: 0x0600B900 RID: 47360
		// (set) Token: 0x0600B901 RID: 47361
		int Position { get; set; }
	}
}
