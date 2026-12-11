using System;
using UnityEngine;
using WorldGenerationEngineFinal;

// Token: 0x02001E1D RID: 7709
[PublicizedFrom(EAccessModifier.Internal)]
public static class $BurstDirectCallInitializer
{
	// Token: 0x0600E1E7 RID: 57831 RVA: 0x005078DC File Offset: 0x00505ADC
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	[PublicizedFrom(EAccessModifier.Private)]
	public static void Initialize()
	{
		ChunkProviderGenerateWorldFromRaw.RoadSmooth_00005759$BurstDirectCall.Initialize();
		PathingUtils.FindDetailedPath_0000BA6E$BurstDirectCall.Initialize();
		PathingUtils.FindDetailedPath_0000BA70$BurstDirectCall.Initialize();
		PathingUtils.CalcPathBounds_0000BA71$BurstDirectCall.Initialize();
		PathingUtils.FindClosestPathPoint_0000BA72$BurstDirectCall.Initialize();
		PathingUtils.FindClosestPathPoint_0000BA73$BurstDirectCall.Initialize();
		PathingUtils.IsPointOnPath_0000BA74$BurstDirectCall.Initialize();
		RawStamp.SmoothAlpha_0000BABD$BurstDirectCall.Initialize();
		StampManager.DrawStamp_0000BAE0$BurstDirectCall.Initialize();
		StampManager.DrawWaterStamp_0000BAE3$BurstDirectCall.Initialize();
		WorldBuilder.ClearWaterUnderTerrain_0000BBA4$BurstDirectCall.Initialize();
		WorldBuilder.FinalizeWater_0000BBA7$BurstDirectCall.Initialize();
		WorldBuilder.SmoothRoadTerrainTask_0000BBAE$BurstDirectCall.Initialize();
		WorldBuilder.AdjustHeights_0000BBC1$BurstDirectCall.Initialize();
	}
}
