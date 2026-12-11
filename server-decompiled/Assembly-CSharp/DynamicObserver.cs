using System;
using UnityEngine;

// Token: 0x02000390 RID: 912
public class DynamicObserver
{
	// Token: 0x06001B25 RID: 6949 RVA: 0x000A1428 File Offset: 0x0009F628
	public void Start(Vector3 pos)
	{
		this.Position = pos;
		if (GameManager.Instance.World == null)
		{
			return;
		}
		if (this.Observer == null)
		{
			this.Observer = GameManager.Instance.AddChunkObserver(pos, false, DynamicObserver.ViewSize, GameManager.Instance.World.GetPrimaryPlayerId());
		}
		this.Observer.SetPosition(this.Position);
		this.StopTime = float.MaxValue;
	}

	// Token: 0x06001B26 RID: 6950 RVA: 0x000A1494 File Offset: 0x0009F694
	public bool ContainsPoint(Vector3i pos)
	{
		int num = DynamicObserver.ViewSize * 16;
		return (float)pos.x >= this.Position.x - (float)num && (float)pos.x <= this.Position.x + (float)num && (float)pos.z >= this.Position.z - (float)num && (float)pos.z <= this.Position.z + (float)num;
	}

	// Token: 0x06001B27 RID: 6951 RVA: 0x000A150C File Offset: 0x0009F70C
	public bool HasFallingBlocks()
	{
		foreach (long num in this.Observer.chunksLoaded)
		{
			if (GameManager.Instance == null)
			{
				return false;
			}
			if (GameManager.Instance.World == null)
			{
				return false;
			}
			if ((Chunk)GameManager.Instance.World.GetChunkSync(num) == null)
			{
				DynamicMeshManager.LogMsg("Observer couldn't load chunk so assuming falling");
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001B28 RID: 6952 RVA: 0x000A15A8 File Offset: 0x0009F7A8
	public void Stop()
	{
		if (this.Observer == null)
		{
			return;
		}
		try
		{
			GameManager.Instance.RemoveChunkObserver(this.Observer);
		}
		catch (Exception ex)
		{
			if (DynamicMeshManager.DoLog)
			{
				DynamicMeshManager.LogMsg("Observer already destroyed: " + ex.Message);
			}
		}
		this.Observer = null;
	}

	// Token: 0x04001179 RID: 4473
	public static int ViewSize = 3;

	// Token: 0x0400117A RID: 4474
	public Vector3 Position;

	// Token: 0x0400117B RID: 4475
	public ChunkManager.ChunkObserver Observer;

	// Token: 0x0400117C RID: 4476
	public float StopTime = float.MaxValue;
}
