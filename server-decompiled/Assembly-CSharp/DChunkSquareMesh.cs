using System;
using UnityEngine;

// Token: 0x02000C43 RID: 3139
public class DChunkSquareMesh
{
	// Token: 0x06005F2D RID: 24365 RVA: 0x00255310 File Offset: 0x00253510
	public DChunkSquareMesh(DistantChunkMap DCMap, int LODLevel)
	{
		DistantChunkMapInfo distantChunkMapInfo = DCMap.ChunkMapInfoArray[LODLevel];
		this.Init(distantChunkMapInfo.BaseMesh.Vertices.Length, LODLevel, distantChunkMapInfo.ChunkResolution, distantChunkMapInfo.ColliderResolution, DCMap.NbResLevel, distantChunkMapInfo.BaseMesh.Triangles.Length);
	}

	// Token: 0x06005F2E RID: 24366 RVA: 0x00255370 File Offset: 0x00253570
	public void Init(int NbVertices, int ResLevel, int Resolution, int ColliderResolution, int MaxNbResLevel, int NbTriangles)
	{
		this.Normals = new Vector3[NbVertices];
		this.Tangents = new Vector4[NbVertices];
		this.EdgeCorNormals = new Vector3[Resolution * 4];
		this.Colors = new Color[NbVertices];
		this.TextureId = new int[NbVertices];
		this.IsWater = new bool[NbVertices];
		this.ChunkBound = default(Bounds);
		this.ColVertices = new Vector3[ColliderResolution * ColliderResolution];
		this.ColVerticesHeight = new float[ColliderResolution * ColliderResolution];
	}

	// Token: 0x04004A2C RID: 18988
	public Vector3[] Normals;

	// Token: 0x04004A2D RID: 18989
	public Vector4[] Tangents;

	// Token: 0x04004A2E RID: 18990
	public Vector3[] EdgeCorNormals;

	// Token: 0x04004A2F RID: 18991
	public Color[] Colors;

	// Token: 0x04004A30 RID: 18992
	public int[] TextureId;

	// Token: 0x04004A31 RID: 18993
	public Bounds ChunkBound;

	// Token: 0x04004A32 RID: 18994
	public int WaterPlaneBlockId;

	// Token: 0x04004A33 RID: 18995
	public Vector3[] ColVertices;

	// Token: 0x04004A34 RID: 18996
	public float[] ColVerticesHeight;

	// Token: 0x04004A35 RID: 18997
	public VoxelMeshTerrain VoxelMesh = new VoxelMeshTerrain(0, 500);

	// Token: 0x04004A36 RID: 18998
	public bool[] IsWater;
}
