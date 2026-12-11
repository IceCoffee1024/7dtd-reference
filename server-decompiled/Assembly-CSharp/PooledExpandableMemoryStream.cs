using System;
using System.IO;

// Token: 0x020014B9 RID: 5305
public class PooledExpandableMemoryStream : MemoryStream, IMemoryPoolableObject, IDisposable
{
	// Token: 0x0600A632 RID: 42546 RVA: 0x000027FC File Offset: 0x000009FC
	public override void Close()
	{
	}

	// Token: 0x0600A633 RID: 42547 RVA: 0x0022A838 File Offset: 0x00228A38
	public void Reset()
	{
		this.SetLength(0L);
	}

	// Token: 0x0600A634 RID: 42548 RVA: 0x003E017C File Offset: 0x003DE37C
	public void Cleanup()
	{
		this.Reset();
	}

	// Token: 0x0600A635 RID: 42549 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Dispose(bool _disposing)
	{
	}

	// Token: 0x0600A636 RID: 42550 RVA: 0x003E0184 File Offset: 0x003DE384
	[PublicizedFrom(EAccessModifier.Private)]
	public void System.IDisposable.Dispose()
	{
		MemoryPools.poolMemoryStream.FreeSync(this);
	}
}
