using System;

// Token: 0x02000C25 RID: 3109
public interface IChunkCallback
{
	// Token: 0x06005E3E RID: 24126
	void OnChunkAdded(Chunk _c);

	// Token: 0x06005E3F RID: 24127
	void OnChunkBeforeRemove(Chunk _c);

	// Token: 0x06005E40 RID: 24128
	void OnChunkBeforeSave(Chunk _c);
}
