using System;

// Token: 0x02000CF7 RID: 3319
public static class WaterDebugPools
{
	// Token: 0x06006527 RID: 25895 RVA: 0x0027D1B2 File Offset: 0x0027B3B2
	public static void CreatePools()
	{
		WaterDebugPools.rendererPool = new MemoryPooledObject<WaterDebugRenderer>(250);
		WaterDebugPools.layerPool = new MemoryPooledObject<WaterDebugRendererLayer>(4000);
	}

	// Token: 0x06006528 RID: 25896 RVA: 0x0027D1D2 File Offset: 0x0027B3D2
	public static void Cleanup()
	{
		MemoryPooledObject<WaterDebugRenderer> memoryPooledObject = WaterDebugPools.rendererPool;
		if (memoryPooledObject != null)
		{
			memoryPooledObject.Cleanup();
		}
		WaterDebugPools.rendererPool = null;
		MemoryPooledObject<WaterDebugRendererLayer> memoryPooledObject2 = WaterDebugPools.layerPool;
		if (memoryPooledObject2 != null)
		{
			memoryPooledObject2.Cleanup();
		}
		WaterDebugPools.layerPool = null;
	}

	// Token: 0x04004EE7 RID: 20199
	[PublicizedFrom(EAccessModifier.Private)]
	public const int maxActiveChunks = 250;

	// Token: 0x04004EE8 RID: 20200
	[PublicizedFrom(EAccessModifier.Private)]
	public const int numLayers = 16;

	// Token: 0x04004EE9 RID: 20201
	public static MemoryPooledObject<WaterDebugRenderer> rendererPool;

	// Token: 0x04004EEA RID: 20202
	public static MemoryPooledObject<WaterDebugRendererLayer> layerPool;
}
