using System;
using System.Collections.Generic;

// Token: 0x020009FA RID: 2554
public class QuestLockInstance
{
	// Token: 0x06004B6B RID: 19307 RVA: 0x001D6C05 File Offset: 0x001D4E05
	public QuestLockInstance(int lockedByEntityID)
	{
		this.AddQuester(lockedByEntityID);
		this.LockedOutUntil = 0UL;
		this.IsLocked = true;
	}

	// Token: 0x06004B6C RID: 19308 RVA: 0x001D6C35 File Offset: 0x001D4E35
	public void AddQuester(int entityID)
	{
		if (!this.LockedByEntities.Contains(entityID))
		{
			this.LockedByEntities.Add(entityID);
		}
	}

	// Token: 0x06004B6D RID: 19309 RVA: 0x001D6C54 File Offset: 0x001D4E54
	public void AddQuesters(int[] entityIDs)
	{
		for (int i = 0; i < entityIDs.Length; i++)
		{
			if (!this.LockedByEntities.Contains(entityIDs[i]))
			{
				this.LockedByEntities.Add(entityIDs[i]);
			}
		}
	}

	// Token: 0x06004B6E RID: 19310 RVA: 0x001D6C8D File Offset: 0x001D4E8D
	public void RemoveQuester(int entityID)
	{
		if (this.LockedByEntities.Contains(entityID))
		{
			this.LockedByEntities.Remove(entityID);
		}
		if (this.LockedByEntities.Count == 0)
		{
			this.SetUnlocked();
		}
	}

	// Token: 0x06004B6F RID: 19311 RVA: 0x001D6CBD File Offset: 0x001D4EBD
	public void SetUnlocked()
	{
		if (this.IsLocked)
		{
			this.IsLocked = false;
			if (!GameUtils.IsPlaytesting())
			{
				this.LockedOutUntil = GameManager.Instance.World.GetWorldTime() + 2000UL;
			}
		}
	}

	// Token: 0x06004B70 RID: 19312 RVA: 0x001D6CF1 File Offset: 0x001D4EF1
	public bool CheckQuestLock()
	{
		return !this.IsLocked && GameManager.Instance.World.GetWorldTime() > this.LockedOutUntil;
	}

	// Token: 0x04003BB7 RID: 15287
	public bool IsLocked = true;

	// Token: 0x04003BB8 RID: 15288
	public List<int> LockedByEntities = new List<int>();

	// Token: 0x04003BB9 RID: 15289
	public ulong LockedOutUntil;
}
