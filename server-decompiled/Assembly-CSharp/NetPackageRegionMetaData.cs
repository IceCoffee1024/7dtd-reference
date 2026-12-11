using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000394 RID: 916
[Preserve]
public class NetPackageRegionMetaData : DynamicMeshServerData
{
	// Token: 0x06001B2D RID: 6957 RVA: 0x000A1623 File Offset: 0x0009F823
	public NetPackageRegionMetaData()
	{
	}

	// Token: 0x06001B2E RID: 6958 RVA: 0x000A1636 File Offset: 0x0009F836
	public NetPackageRegionMetaData(DynamicMeshRegion region)
	{
		this.X = region.WorldPosition.x;
		this.Z = region.WorldPosition.z;
	}

	// Token: 0x06001B2F RID: 6959 RVA: 0x000A166C File Offset: 0x0009F86C
	public override bool Prechecks()
	{
		if (DynamicMeshManager.DoLog)
		{
			DynamicMeshManager.LogMsg(string.Concat(new string[]
			{
				"Sending region data: ",
				this.X.ToString(),
				",",
				this.Z.ToString(),
				"  Items: ",
				this.ChunksWithData.Count.ToString()
			}));
		}
		return true;
	}

	// Token: 0x06001B30 RID: 6960 RVA: 0x000A16DC File Offset: 0x0009F8DC
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (!DynamicMeshManager.CONTENT_ENABLED)
		{
			return;
		}
		if (DynamicMeshManager.Instance == null)
		{
			return;
		}
		DynamicMeshRegion region = DynamicMeshManager.Instance.GetRegion(this.X, this.Z);
		if (DynamicMeshManager.DoLog)
		{
			string text = "Recieved Region meta data ";
			Vector3i worldPosition = region.WorldPosition;
			DynamicMeshManager.LogMsg(text + worldPosition.ToString() + " items: " + this.ChunksWithData.Count.ToString());
		}
		foreach (Vector2i vector2i in this.ChunksWithData)
		{
			DynamicMeshManager.Instance.AddChunk(DynamicMeshUnity.GetItemKey(vector2i.x, vector2i.y), false, false, null);
		}
	}

	// Token: 0x06001B31 RID: 6961 RVA: 0x000A17BC File Offset: 0x0009F9BC
	public override void read(PooledBinaryReader reader)
	{
		this.X = reader.ReadInt32();
		this.Z = reader.ReadInt32();
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			this.ChunksWithData.Add(new Vector2i(reader.ReadInt32(), reader.ReadInt32()));
		}
	}

	// Token: 0x1700032C RID: 812
	// (get) Token: 0x06001B32 RID: 6962 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool FlushQueue
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001B33 RID: 6963 RVA: 0x000A1810 File Offset: 0x0009FA10
	public override void write(PooledBinaryWriter writer)
	{
		base.write(writer);
		writer.Write(this.X);
		writer.Write(this.Z);
		writer.Write(this.ChunksWithData.Count);
		for (int i = 0; i < this.ChunksWithData.Count; i++)
		{
			writer.Write(this.ChunksWithData[i].x);
			writer.Write(this.ChunksWithData[i].y);
		}
	}

	// Token: 0x04001189 RID: 4489
	public List<Vector2i> ChunksWithData = new List<Vector2i>();
}
