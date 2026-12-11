using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02001483 RID: 5251
public static class MeshUnsafeCopyHelper
{
	// Token: 0x0600A469 RID: 42089 RVA: 0x003D95D8 File Offset: 0x003D77D8
	public static void CopyVertices(ArrayListMP<Vector3> _source, Mesh _mesh)
	{
		IndexFormat indexFormat = ((_source.Count <= 65535) ? IndexFormat.UInt16 : IndexFormat.UInt32);
		_mesh.indexFormat = indexFormat;
		_mesh.SetVertices(_source.Items, 0, _source.Count);
	}

	// Token: 0x0600A46A RID: 42090 RVA: 0x003D9611 File Offset: 0x003D7811
	public static void CopyUV(ArrayListMP<Vector2> _source, Mesh _mesh)
	{
		_mesh.SetUVs(0, _source.Items, 0, _source.Count);
	}

	// Token: 0x0600A46B RID: 42091 RVA: 0x003D9627 File Offset: 0x003D7827
	public static void CopyUV2(ArrayListMP<Vector2> _source, Mesh _mesh)
	{
		_mesh.SetUVs(1, _source.Items, 0, _source.Count);
	}

	// Token: 0x0600A46C RID: 42092 RVA: 0x003D963D File Offset: 0x003D783D
	public static void CopyUV3(ArrayListMP<Vector2> _source, Mesh _mesh)
	{
		_mesh.SetUVs(2, _source.Items, 0, _source.Count);
	}

	// Token: 0x0600A46D RID: 42093 RVA: 0x003D9653 File Offset: 0x003D7853
	public static void CopyUV4(ArrayListMP<Vector2> _source, Mesh _mesh)
	{
		_mesh.SetUVs(3, _source.Items, 0, _source.Count);
	}

	// Token: 0x0600A46E RID: 42094 RVA: 0x003D9669 File Offset: 0x003D7869
	public static void CopyNormals(ArrayListMP<Vector3> _source, Mesh _mesh)
	{
		_mesh.SetNormals(_source.Items, 0, _source.Count);
	}

	// Token: 0x0600A46F RID: 42095 RVA: 0x003D967E File Offset: 0x003D787E
	public static void CopyTangents(ArrayListMP<Vector4> _source, Mesh _mesh)
	{
		_mesh.SetTangents(_source.Items, 0, _source.Count);
	}

	// Token: 0x0600A470 RID: 42096 RVA: 0x003D9693 File Offset: 0x003D7893
	public static void CopyTriangles(ArrayListMP<int> _source, Mesh _mesh)
	{
		_mesh.SetTriangles(_source.Items, 0, _source.Count, 0, true, 0);
	}

	// Token: 0x0600A471 RID: 42097 RVA: 0x003D96AB File Offset: 0x003D78AB
	public static void CopyTriangles(ArrayListMP<int> _source, Mesh _mesh, int _subMeshIdx)
	{
		_mesh.SetTriangles(_source.Items, 0, _source.Count, _subMeshIdx, true, 0);
	}

	// Token: 0x0600A472 RID: 42098 RVA: 0x003D96C3 File Offset: 0x003D78C3
	public static void CopyColors(ArrayListMP<Color> _source, Mesh _mesh)
	{
		_mesh.SetColors(_source.Items, 0, _source.Count);
	}
}
