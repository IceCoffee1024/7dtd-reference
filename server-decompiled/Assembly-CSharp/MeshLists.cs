using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020003B7 RID: 951
public class MeshLists
{
	// Token: 0x06001C6B RID: 7275 RVA: 0x000A8A06 File Offset: 0x000A6C06
	public static MeshLists GetList()
	{
		if (MeshLists.MeshListCache.Count == 0)
		{
			return new MeshLists();
		}
		return MeshLists.MeshListCache.Pop();
	}

	// Token: 0x06001C6C RID: 7276 RVA: 0x000A8A24 File Offset: 0x000A6C24
	public static void ReturnList(MeshLists list)
	{
		list.Reset();
		MeshLists.MeshListCache.Push(list);
		if (MeshLists.MeshListCache.Count > MeshLists.LastLargest)
		{
			MeshLists.LastLargest = MeshLists.MeshListCache.Count;
			Log.Out("Meshlist count is now " + MeshLists.MeshListCache.Count.ToString());
		}
	}

	// Token: 0x06001C6D RID: 7277 RVA: 0x000A8A84 File Offset: 0x000A6C84
	public void Reset()
	{
		this.Vertices.Clear();
		this.Uvs.Clear();
		this.Uvs2.Clear();
		this.Uvs3.Clear();
		this.Uvs4.Clear();
		this.Triangles.Clear();
		foreach (List<int> list in this.TerrainTriangles)
		{
			list.Clear();
		}
		this.TerrainTriangles.Clear();
		this.Colours.Clear();
		this.Normals.Clear();
		this.Tangents.Clear();
	}

	// Token: 0x0400126B RID: 4715
	public static Stack<MeshLists> MeshListCache = new Stack<MeshLists>();

	// Token: 0x0400126C RID: 4716
	public static int LastLargest = 0;

	// Token: 0x0400126D RID: 4717
	public List<Vector3> Vertices = new List<Vector3>();

	// Token: 0x0400126E RID: 4718
	public List<Vector2> Uvs = new List<Vector2>();

	// Token: 0x0400126F RID: 4719
	public List<Vector2> Uvs2 = new List<Vector2>();

	// Token: 0x04001270 RID: 4720
	public List<Vector2> Uvs3 = new List<Vector2>();

	// Token: 0x04001271 RID: 4721
	public List<Vector2> Uvs4 = new List<Vector2>();

	// Token: 0x04001272 RID: 4722
	public List<int> Triangles = new List<int>();

	// Token: 0x04001273 RID: 4723
	public List<List<int>> TerrainTriangles = new List<List<int>>();

	// Token: 0x04001274 RID: 4724
	public List<Color> Colours = new List<Color>();

	// Token: 0x04001275 RID: 4725
	public List<Vector3> Normals = new List<Vector3>();

	// Token: 0x04001276 RID: 4726
	public List<Vector4> Tangents = new List<Vector4>();
}
