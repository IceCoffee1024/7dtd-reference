using System;
using System.Diagnostics;

// Token: 0x020014BB RID: 5307
public static class ProfilerExt
{
	// Token: 0x0600A63A RID: 42554 RVA: 0x003E0191 File Offset: 0x003DE391
	[Conditional("ENABLE_PROFILER")]
	public static void BeginSampleThreadSafe(string _caption)
	{
		ThreadManager.IsMainThread();
	}

	// Token: 0x0600A63B RID: 42555 RVA: 0x003E0191 File Offset: 0x003DE391
	[Conditional("ENABLE_PROFILER")]
	public static void EndSampleThreadSafe()
	{
		ThreadManager.IsMainThread();
	}
}
