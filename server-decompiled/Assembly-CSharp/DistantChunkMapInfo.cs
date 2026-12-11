using System;
using UnityEngine;

// Token: 0x02000C49 RID: 3145
public class DistantChunkMapInfo
{
	// Token: 0x04004A93 RID: 19091
	public Vector4[] ChunkTriggerArea;

	// Token: 0x04004A94 RID: 19092
	public Vector2i[][] ChunkToDelete;

	// Token: 0x04004A95 RID: 19093
	public Vector2i[][] ChunkToAdd;

	// Token: 0x04004A96 RID: 19094
	public Vector2i[][] ChunkToConvDel;

	// Token: 0x04004A97 RID: 19095
	public Vector2i[][] ChunkToConvAdd;

	// Token: 0x04004A98 RID: 19096
	public Vector4[][] ChunkToConvAddEdgeFactor;

	// Token: 0x04004A99 RID: 19097
	public Vector4[][] ChunkToAddEdgeFactor;

	// Token: 0x04004A9A RID: 19098
	public Vector2i[][][] ChunkEdgeToOwnResLevel;

	// Token: 0x04004A9B RID: 19099
	public int[][][] ChunkEdgeToOwnRLEdgeId;

	// Token: 0x04004A9C RID: 19100
	public Vector2i[][][] ChunkEdgeToNextResLevel;

	// Token: 0x04004A9D RID: 19101
	public int[][][] ChunkEdgeToNextRLEdgeId;

	// Token: 0x04004A9E RID: 19102
	public Vector2i[] ChunkLLIntPos;

	// Token: 0x04004A9F RID: 19103
	public Vector2[] ChunkLLPos;

	// Token: 0x04004AA0 RID: 19104
	public int[][] NeighbResLevel;

	// Token: 0x04004AA1 RID: 19105
	public float[][] EdgeResFactor;

	// Token: 0x04004AA2 RID: 19106
	public float NextResLevelEdgeFactor;

	// Token: 0x04004AA3 RID: 19107
	public int NbChunk;

	// Token: 0x04004AA4 RID: 19108
	public int NbCurChunkInOneNextLevelChunk;

	// Token: 0x04004AA5 RID: 19109
	public int ResLevel;

	// Token: 0x04004AA6 RID: 19110
	public int LayerId = 28;

	// Token: 0x04004AA7 RID: 19111
	public int ChunkDataListResLevel;

	// Token: 0x04004AA8 RID: 19112
	public int ChunkResolution;

	// Token: 0x04004AA9 RID: 19113
	public int ColliderResolution;

	// Token: 0x04004AAA RID: 19114
	public bool IsColliderEnabled;

	// Token: 0x04004AAB RID: 19115
	public float ResRadius;

	// Token: 0x04004AAC RID: 19116
	public int IntResRadius;

	// Token: 0x04004AAD RID: 19117
	public Vector2i LLIntArea;

	// Token: 0x04004AAE RID: 19118
	public float ChunkWidth;

	// Token: 0x04004AAF RID: 19119
	public float UnitStep;

	// Token: 0x04004AB0 RID: 19120
	public Vector2 ShiftVec;

	// Token: 0x04004AB1 RID: 19121
	public Vector3 ChunkExtraShiftVector;

	// Token: 0x04004AB2 RID: 19122
	public DistantChunkBasicMesh BaseMesh;

	// Token: 0x04004AB3 RID: 19123
	public int[][] EdgeMap;

	// Token: 0x04004AB4 RID: 19124
	public int[] SouthMap;

	// Token: 0x04004AB5 RID: 19125
	public int[] WestMap;

	// Token: 0x04004AB6 RID: 19126
	public int[] NorthMap;

	// Token: 0x04004AB7 RID: 19127
	public int[] EastMap;
}
