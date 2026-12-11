using System;
using Unity.Collections;

// Token: 0x02000D01 RID: 3329
public struct WaterStats
{
	// Token: 0x06006562 RID: 25954 RVA: 0x0027E694 File Offset: 0x0027C894
	public static WaterStats Sum(NativeArray<WaterStats> array)
	{
		WaterStats waterStats = default(WaterStats);
		for (int i = 0; i < array.Length; i++)
		{
			waterStats += array[i];
		}
		return waterStats;
	}

	// Token: 0x06006563 RID: 25955 RVA: 0x0027E6CC File Offset: 0x0027C8CC
	public static WaterStats operator +(WaterStats a, WaterStats b)
	{
		return new WaterStats
		{
			NumChunksProcessed = a.NumChunksProcessed + b.NumChunksProcessed,
			NumChunksActive = a.NumChunksActive + b.NumChunksActive,
			NumFlowEvents = a.NumFlowEvents + b.NumFlowEvents,
			NumVoxelsProcessed = a.NumVoxelsProcessed + b.NumVoxelsProcessed,
			NumVoxelsPutToSleep = a.NumVoxelsPutToSleep + b.NumVoxelsPutToSleep,
			NumVoxelsWokeUp = a.NumVoxelsWokeUp + b.NumVoxelsWokeUp
		};
	}

	// Token: 0x06006564 RID: 25956 RVA: 0x0027E75A File Offset: 0x0027C95A
	public void ResetFrame()
	{
		this.NumChunksProcessed = 0;
		this.NumChunksActive = 0;
		this.NumFlowEvents = 0;
		this.NumVoxelsProcessed = 0;
		this.NumVoxelsPutToSleep = 0;
		this.NumVoxelsWokeUp = 0;
	}

	// Token: 0x04004F1C RID: 20252
	public int NumChunksProcessed;

	// Token: 0x04004F1D RID: 20253
	public int NumChunksActive;

	// Token: 0x04004F1E RID: 20254
	public int NumFlowEvents;

	// Token: 0x04004F1F RID: 20255
	public int NumVoxelsProcessed;

	// Token: 0x04004F20 RID: 20256
	public int NumVoxelsPutToSleep;

	// Token: 0x04004F21 RID: 20257
	public int NumVoxelsWokeUp;
}
