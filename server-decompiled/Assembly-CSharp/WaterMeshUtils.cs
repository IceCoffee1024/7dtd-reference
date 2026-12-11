using System;
using UnityEngine;

// Token: 0x02000CF1 RID: 3313
public static class WaterMeshUtils
{
	// Token: 0x06006511 RID: 25873 RVA: 0x0027D047 File Offset: 0x0027B247
	public static void RenderFace(Vector3[] _vertices, LightingAround _lightingAround, long _textureFull, VoxelMesh[] _meshes, Vector2 UVdata, bool _alternateWinding = false)
	{
		_meshes[1].AddBasicQuad(_vertices, Color.white, UVdata, true, _alternateWinding);
	}
}
