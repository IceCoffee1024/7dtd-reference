using System;

// Token: 0x02001327 RID: 4903
public class CoroutineCancellationToken
{
	// Token: 0x06009ADF RID: 39647 RVA: 0x003AC1E4 File Offset: 0x003AA3E4
	public void Cancel()
	{
		this.cancelled = true;
	}

	// Token: 0x06009AE0 RID: 39648 RVA: 0x003AC1ED File Offset: 0x003AA3ED
	public bool IsCancelled()
	{
		return this.cancelled;
	}

	// Token: 0x0400749B RID: 29851
	[PublicizedFrom(EAccessModifier.Private)]
	public bool cancelled;
}
