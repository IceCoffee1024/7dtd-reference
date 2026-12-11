using System;

// Token: 0x02000CF3 RID: 3315
public struct ScopedChunkReadAccess : IDisposable
{
	// Token: 0x17000AA4 RID: 2724
	// (get) Token: 0x06006515 RID: 25877 RVA: 0x0027D088 File Offset: 0x0027B288
	// (set) Token: 0x06006516 RID: 25878 RVA: 0x0027D090 File Offset: 0x0027B290
	public Chunk Chunk
	{
		readonly get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x06006517 RID: 25879 RVA: 0x0027D099 File Offset: 0x0027B299
	public ScopedChunkReadAccess(Chunk chunk)
	{
		this.Chunk = chunk;
		Chunk chunk2 = this.Chunk;
		if (chunk2 == null)
		{
			return;
		}
		chunk2.EnterReadLock();
	}

	// Token: 0x06006518 RID: 25880 RVA: 0x0027D0B2 File Offset: 0x0027B2B2
	public void Dispose()
	{
		Chunk chunk = this.Chunk;
		if (chunk == null)
		{
			return;
		}
		chunk.ExitReadLock();
	}
}
