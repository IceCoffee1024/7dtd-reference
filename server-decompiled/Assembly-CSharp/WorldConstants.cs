using System;
using UnityEngine;

// Token: 0x02000C27 RID: 3111
public class WorldConstants
{
	// Token: 0x06005E64 RID: 24164 RVA: 0x0024DF68 File Offset: 0x0024C168
	public static Rect MapBlockToUVRect(int _meshIndex, BlockValue _blockValue, BlockFace _blockFace)
	{
		int sideTextureId = _blockValue.Block.GetSideTextureId(_blockValue, _blockFace, 0);
		if (sideTextureId >= 0 && sideTextureId < MeshDescription.meshes[_meshIndex].textureAtlas.uvMapping.Length)
		{
			return MeshDescription.meshes[_meshIndex].textureAtlas.uvMapping[sideTextureId].uv;
		}
		return WorldConstants.uvRectZero;
	}

	// Token: 0x06005E65 RID: 24165 RVA: 0x0024DFC4 File Offset: 0x0024C1C4
	public static Rect MapDamageToUVRect(BlockValue _blockValue)
	{
		if (_blockValue.hasdecal || _blockValue.ischild || _blockValue.damage == 0)
		{
			return WorldConstants.uvRectZero;
		}
		return WorldConstants.rectCracks[Mathf.Min((int)((float)_blockValue.damage * 10f / (float)_blockValue.Block.MaxDamage), WorldConstants.rectCracks.Length - 1)];
	}

	// Token: 0x04004929 RID: 18729
	public const int ChunkBlockXPow = 4;

	// Token: 0x0400492A RID: 18730
	public const int ChunkBlockYPow = 8;

	// Token: 0x0400492B RID: 18731
	public const int ChunkBlockZPow = 4;

	// Token: 0x0400492C RID: 18732
	public const int ChunkBlockLayerHeight = 4;

	// Token: 0x0400492D RID: 18733
	public const int ChunkBlockLayerHeightPow = 2;

	// Token: 0x0400492E RID: 18734
	public const int ChunkBlockLayerHeightMask = 3;

	// Token: 0x0400492F RID: 18735
	public const int ChunkBlockLayers = 64;

	// Token: 0x04004930 RID: 18736
	public const int ChunkBlockXDim = 16;

	// Token: 0x04004931 RID: 18737
	public const int ChunkBlockYDim = 256;

	// Token: 0x04004932 RID: 18738
	public const int ChunkBlockZDim = 16;

	// Token: 0x04004933 RID: 18739
	public const int ChunkBlockXDimM1 = 15;

	// Token: 0x04004934 RID: 18740
	public const int ChunkBlockYDimM1 = 255;

	// Token: 0x04004935 RID: 18741
	public const int ChunkBlockZDimM1 = 15;

	// Token: 0x04004936 RID: 18742
	public const int ChunkAreaDim = 256;

	// Token: 0x04004937 RID: 18743
	public const int ChunkVolumeDim = 65536;

	// Token: 0x04004938 RID: 18744
	public const int ChunkBlockXMask = 15;

	// Token: 0x04004939 RID: 18745
	public const int ChunkBlockYMask = 255;

	// Token: 0x0400493A RID: 18746
	public const int ChunkBlockZMask = 15;

	// Token: 0x0400493B RID: 18747
	public const int ChunkMeshLayerHeight = 16;

	// Token: 0x0400493C RID: 18748
	public const int ChunkMeshLayerShift = 4;

	// Token: 0x0400493D RID: 18749
	public const int ChunkMeshLayerHeightMask = 65535;

	// Token: 0x0400493E RID: 18750
	public const int ChunkDensityXPow = 4;

	// Token: 0x0400493F RID: 18751
	public const int ChunkDensityYPow = 8;

	// Token: 0x04004940 RID: 18752
	public const int ChunkDensityZPow = 4;

	// Token: 0x04004941 RID: 18753
	public const int ChunkDensityXDim = 16;

	// Token: 0x04004942 RID: 18754
	public const int ChunkDensityYDim = 256;

	// Token: 0x04004943 RID: 18755
	public const int ChunkDensityZDim = 16;

	// Token: 0x04004944 RID: 18756
	public const int ChunkDensityXMask = 15;

	// Token: 0x04004945 RID: 18757
	public const int ChunkDensityYMask = 255;

	// Token: 0x04004946 RID: 18758
	public const int ChunkDensityZMask = 15;

	// Token: 0x04004947 RID: 18759
	public const int NumberOfLightShades = 16;

	// Token: 0x04004948 RID: 18760
	public const int MaxDarkness = 16;

	// Token: 0x04004949 RID: 18761
	public const int cTimePerHour = 1000;

	// Token: 0x0400494A RID: 18762
	public const int cTimePerDay = 24000;

	// Token: 0x0400494B RID: 18763
	public const int cDuskHour = 22;

	// Token: 0x0400494C RID: 18764
	public static float WaterLevel = Block.cWaterLevel;

	// Token: 0x0400494D RID: 18765
	public static Rect uvRectZero = new Rect(0f, 0f, 0f, 0f);

	// Token: 0x0400494E RID: 18766
	[PublicizedFrom(EAccessModifier.Private)]
	public static Rect[] rectCracks = new Rect[]
	{
		new Rect(0f, 0f, 0.1f, 1f),
		new Rect(0.1f, 0f, 0.1f, 1f),
		new Rect(0.2f, 0f, 0.1f, 1f),
		new Rect(0.3f, 0f, 0.1f, 1f),
		new Rect(0.4f, 0f, 0.1f, 1f),
		new Rect(0.5f, 0f, 0.1f, 1f),
		new Rect(0.6f, 0f, 0.1f, 1f),
		new Rect(0.7f, 0f, 0.1f, 1f),
		new Rect(0.8f, 0f, 0.1f, 1f),
		new Rect(0.9f, 0f, 0.1f, 1f)
	};
}
