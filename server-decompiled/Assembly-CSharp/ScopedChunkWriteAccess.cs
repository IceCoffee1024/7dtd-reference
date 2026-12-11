using System;

// Token: 0x02000CF4 RID: 3316
public struct ScopedChunkWriteAccess : IDisposable
{
	// Token: 0x17000AA5 RID: 2725
	// (get) Token: 0x06006519 RID: 25881 RVA: 0x0027D0C4 File Offset: 0x0027B2C4
	// (set) Token: 0x0600651A RID: 25882 RVA: 0x0027D0CC File Offset: 0x0027B2CC
	public Chunk Chunk
	{
		readonly get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x0600651B RID: 25883 RVA: 0x0027D0D5 File Offset: 0x0027B2D5
	public ScopedChunkWriteAccess(Chunk chunk)
	{
		this.Chunk = chunk;
		Chunk chunk2 = this.Chunk;
		if (chunk2 == null)
		{
			return;
		}
		chunk2.EnterWriteLock();
	}

	// Token: 0x0600651C RID: 25884 RVA: 0x0027D0EE File Offset: 0x0027B2EE
	public void Dispose()
	{
		Chunk chunk = this.Chunk;
		if (chunk == null)
		{
			return;
		}
		chunk.ExitWriteLock();
	}
}
