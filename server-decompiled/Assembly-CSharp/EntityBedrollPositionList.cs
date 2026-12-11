using System;

// Token: 0x0200050C RID: 1292
public class EntityBedrollPositionList
{
	// Token: 0x06002A2D RID: 10797 RVA: 0x00108C49 File Offset: 0x00106E49
	public EntityBedrollPositionList(EntityAlive _e)
	{
		this.theEntity = _e;
	}

	// Token: 0x06002A2E RID: 10798 RVA: 0x00108C58 File Offset: 0x00106E58
	public Vector3i GetPos()
	{
		PersistentPlayerData data = this.GetData();
		if (data != null)
		{
			return data.BedrollPos;
		}
		return new Vector3i(0, int.MaxValue, 0);
	}

	// Token: 0x06002A2F RID: 10799 RVA: 0x00108C84 File Offset: 0x00106E84
	public void Set(Vector3i _pos)
	{
		PersistentPlayerData data = this.GetData();
		if (data != null)
		{
			data.BedrollPos = _pos;
			data.ShowBedrollOnMap();
		}
	}

	// Token: 0x06002A30 RID: 10800 RVA: 0x00108CA8 File Offset: 0x00106EA8
	public void Clear()
	{
		PersistentPlayerData data = this.GetData();
		if (data != null)
		{
			data.ClearBedroll();
		}
	}

	// Token: 0x1700048F RID: 1167
	// (get) Token: 0x06002A31 RID: 10801 RVA: 0x00108CC5 File Offset: 0x00106EC5
	public int Count
	{
		get
		{
			if (this.GetPos().y == 2147483647)
			{
				return 0;
			}
			return 1;
		}
	}

	// Token: 0x17000490 RID: 1168
	public Vector3i this[int _idx]
	{
		get
		{
			return this.GetPos();
		}
	}

	// Token: 0x06002A33 RID: 10803 RVA: 0x00108CE4 File Offset: 0x00106EE4
	[PublicizedFrom(EAccessModifier.Private)]
	public PersistentPlayerData GetData()
	{
		return GameManager.Instance.GetPersistentPlayerList().GetPlayerDataFromEntityID(this.theEntity.entityId);
	}

	// Token: 0x0400200E RID: 8206
	[PublicizedFrom(EAccessModifier.Private)]
	public EntityAlive theEntity;
}
