using System;

// Token: 0x020013CA RID: 5066
public interface IBackedArrayHandle : IDisposable
{
	// Token: 0x17001308 RID: 4872
	// (get) Token: 0x06009F4F RID: 40783
	BackedArrayHandleMode Mode { get; }

	// Token: 0x06009F50 RID: 40784
	void Flush();
}
