using System;

// Token: 0x020003AA RID: 938
public class DynamicMeshSyncRequest
{
	// Token: 0x17000344 RID: 836
	// (get) Token: 0x06001BDA RID: 7130 RVA: 0x000A5460 File Offset: 0x000A3660
	public int SecondsAlive
	{
		get
		{
			return (int)(DateTime.Now - this.Created).TotalSeconds;
		}
	}

	// Token: 0x17000345 RID: 837
	// (get) Token: 0x06001BDB RID: 7131 RVA: 0x000A5488 File Offset: 0x000A3688
	public int SecondsAttempted
	{
		get
		{
			if (this.Initiated != null)
			{
				return (int)(DateTime.Now - this.Initiated.Value).TotalSeconds;
			}
			return 0;
		}
	}

	// Token: 0x06001BDC RID: 7132 RVA: 0x000A54C2 File Offset: 0x000A36C2
	public static DynamicMeshSyncRequest Create(DynamicMeshItem item, bool isDelete)
	{
		return new DynamicMeshSyncRequest
		{
			Item = item,
			IsDelete = isDelete
		};
	}

	// Token: 0x06001BDD RID: 7133 RVA: 0x000A54D7 File Offset: 0x000A36D7
	public static DynamicMeshSyncRequest Create(DynamicMeshItem item, bool isDelete, int clientId)
	{
		return new DynamicMeshSyncRequest
		{
			Item = item,
			IsDelete = isDelete,
			ClientId = clientId
		};
	}

	// Token: 0x06001BDE RID: 7134 RVA: 0x000A54F3 File Offset: 0x000A36F3
	public bool TryGetData()
	{
		if (DynamicMeshThread.ChunkDataQueue.CollectBytes(this.Item.Key, out this.Data, out this.Length))
		{
			this.HasData = true;
			return true;
		}
		return false;
	}

	// Token: 0x040011FE RID: 4606
	public DynamicMeshItem Item;

	// Token: 0x040011FF RID: 4607
	public bool IsDelete;

	// Token: 0x04001200 RID: 4608
	public bool SyncComplete;

	// Token: 0x04001201 RID: 4609
	public byte[] Data;

	// Token: 0x04001202 RID: 4610
	public bool HasData;

	// Token: 0x04001203 RID: 4611
	public int Length;

	// Token: 0x04001204 RID: 4612
	public int ClientId = -1;

	// Token: 0x04001205 RID: 4613
	public DateTime? Initiated;

	// Token: 0x04001206 RID: 4614
	public DateTime Created;
}
