using System;
using System.Diagnostics;
using Unity.Profiling;

// Token: 0x02000D02 RID: 3330
public static class WaterStatsProfiler
{
	// Token: 0x06006565 RID: 25957 RVA: 0x000027FC File Offset: 0x000009FC
	public static void SampleTick(WaterStats stats)
	{
	}

	// Token: 0x04004F22 RID: 20258
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly ProfilerCounter<int> NumChunksProcessed = new ProfilerCounter<int>(ProfilerCategory.Scripts, "Num Chunks Processed", ProfilerMarkerDataUnit.Count);

	// Token: 0x04004F23 RID: 20259
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly ProfilerCounter<int> NumChunksActive = new ProfilerCounter<int>(ProfilerCategory.Scripts, "Num Chunks Active", ProfilerMarkerDataUnit.Count);

	// Token: 0x04004F24 RID: 20260
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly ProfilerCounter<int> NumFlowEvents = new ProfilerCounter<int>(ProfilerCategory.Scripts, "Num Flow Events", ProfilerMarkerDataUnit.Count);

	// Token: 0x04004F25 RID: 20261
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly ProfilerCounter<int> NumVoxelProcessed = new ProfilerCounter<int>(ProfilerCategory.Scripts, "Num Voxels Processed", ProfilerMarkerDataUnit.Count);

	// Token: 0x04004F26 RID: 20262
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly ProfilerCounter<int> NumVoxelsPutToSleep = new ProfilerCounter<int>(ProfilerCategory.Scripts, "Num Voxels Put To Sleep", ProfilerMarkerDataUnit.Count);

	// Token: 0x04004F27 RID: 20263
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly ProfilerCounter<int> NumVoxelsWokeUp = new ProfilerCounter<int>(ProfilerCategory.Scripts, "Num Voxels Woke Up", ProfilerMarkerDataUnit.Count);

	// Token: 0x02000D03 RID: 3331
	public struct Timer
	{
		// Token: 0x06006567 RID: 25959 RVA: 0x0027E813 File Offset: 0x0027CA13
		public Timer(string name)
		{
			this.stopwatch = new Stopwatch();
			this.counterValue = new ProfilerCounter<double>(ProfilerCategory.Scripts, name, ProfilerMarkerDataUnit.TimeNanoseconds);
		}

		// Token: 0x06006568 RID: 25960 RVA: 0x0027E832 File Offset: 0x0027CA32
		public void Start()
		{
			this.stopwatch.Start();
		}

		// Token: 0x06006569 RID: 25961 RVA: 0x0027E83F File Offset: 0x0027CA3F
		public void Stop()
		{
			this.stopwatch.Stop();
		}

		// Token: 0x0600656A RID: 25962 RVA: 0x0027E84C File Offset: 0x0027CA4C
		public void Sample()
		{
			this.stopwatch.Reset();
		}

		// Token: 0x04004F28 RID: 20264
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly double tickToNanos = 1000000000.0 / (double)Stopwatch.Frequency;

		// Token: 0x04004F29 RID: 20265
		[PublicizedFrom(EAccessModifier.Private)]
		public Stopwatch stopwatch;

		// Token: 0x04004F2A RID: 20266
		public ProfilerCounter<double> counterValue;
	}
}
