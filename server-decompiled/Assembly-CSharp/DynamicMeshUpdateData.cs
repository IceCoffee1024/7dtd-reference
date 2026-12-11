using System;

// Token: 0x0200038F RID: 911
public class DynamicMeshUpdateData
{
	// Token: 0x06001B23 RID: 6947 RVA: 0x000A13FB File Offset: 0x0009F5FB
	public string ToDebugLocation()
	{
		return this.ChunkPosition.x.ToString() + "," + this.ChunkPosition.z.ToString();
	}

	// Token: 0x04001173 RID: 4467
	public Vector3i ChunkPosition;

	// Token: 0x04001174 RID: 4468
	public long Key;

	// Token: 0x04001175 RID: 4469
	public float MaxTime;

	// Token: 0x04001176 RID: 4470
	public float UpdateTime;

	// Token: 0x04001177 RID: 4471
	public bool IsUrgent;

	// Token: 0x04001178 RID: 4472
	public bool AddToThread;
}
