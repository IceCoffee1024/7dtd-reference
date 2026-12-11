using System;
using UnityEngine;

// Token: 0x02000649 RID: 1609
public class MarchingCubes : IMarchingCubes
{
	// Token: 0x0600345D RID: 13405 RVA: 0x000027FC File Offset: 0x000009FC
	public void Polygonize(INeighborBlockCache _nBlocks, Vector3i _localPos, Vector3 _offsetPos, byte _sunLight, byte _blockLight, VoxelMesh _mesh)
	{
	}

	// Token: 0x0600345E RID: 13406 RVA: 0x0014F16C File Offset: 0x0014D36C
	public static float GetDecorationOffsetY(sbyte _densY, sbyte _densYm1)
	{
		float num = (float)(_densY + _densYm1);
		return Utils.FastClamp(-0.0035f * num, -0.4f, 0.4f);
	}

	// Token: 0x04002936 RID: 10550
	public static readonly sbyte DensityAir = sbyte.MaxValue;

	// Token: 0x04002937 RID: 10551
	public static readonly sbyte DensityAirHi = 100;

	// Token: 0x04002938 RID: 10552
	public static readonly sbyte DensityTerrain = sbyte.MinValue;

	// Token: 0x04002939 RID: 10553
	public static readonly sbyte DensityTerrainHi = -100;
}
