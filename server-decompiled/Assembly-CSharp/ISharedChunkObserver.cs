using System;

// Token: 0x02000BC8 RID: 3016
public interface ISharedChunkObserver : IDisposable
{
	// Token: 0x06005AB6 RID: 23222
	void Reference();

	// Token: 0x1700099B RID: 2459
	// (get) Token: 0x06005AB7 RID: 23223
	Vector2i ChunkPos { get; }

	// Token: 0x1700099C RID: 2460
	// (get) Token: 0x06005AB8 RID: 23224
	SharedChunkObserverCache Owner { get; }
}
