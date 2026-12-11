using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;

// Token: 0x02000CED RID: 3309
[BurstCompile(CompileSynchronously = true)]
public struct WaterSimulationPostProcess : IJob
{
	// Token: 0x06006508 RID: 25864 RVA: 0x0027CB68 File Offset: 0x0027AD68
	public void Execute()
	{
		for (int i = 0; i < this.nonFlowingChunks.Length; i++)
		{
			ChunkKey chunkKey = this.nonFlowingChunks[i];
			WaterDataHandle waterDataHandle;
			if (this.waterDataHandles.TryGetValue(chunkKey, out waterDataHandle))
			{
				this.activeChunks.Remove(this.nonFlowingChunks[i]);
			}
		}
		for (int j = 0; j < this.processingChunks.Length; j++)
		{
			ChunkKey chunkKey2 = this.processingChunks[j];
			WaterDataHandle waterDataHandle2;
			if (this.waterDataHandles.TryGetValue(chunkKey2, out waterDataHandle2) && waterDataHandle2.activationsFromOtherChunks.Count > 0)
			{
				waterDataHandle2.ApplyEnqueuedActivations();
				this.activeChunks.Add(chunkKey2);
			}
		}
	}

	// Token: 0x04004ED0 RID: 20176
	public NativeArray<ChunkKey> processingChunks;

	// Token: 0x04004ED1 RID: 20177
	public NativeList<ChunkKey> nonFlowingChunks;

	// Token: 0x04004ED2 RID: 20178
	public UnsafeParallelHashSet<ChunkKey> activeChunks;

	// Token: 0x04004ED3 RID: 20179
	public UnsafeParallelHashMap<ChunkKey, WaterDataHandle> waterDataHandles;
}
