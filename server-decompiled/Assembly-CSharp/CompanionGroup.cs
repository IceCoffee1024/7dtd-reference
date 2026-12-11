using System;
using System.Collections.Generic;

// Token: 0x020008B6 RID: 2230
public class CompanionGroup
{
	// Token: 0x170006D3 RID: 1747
	public EntityAlive this[int index]
	{
		get
		{
			return this.MemberList[index];
		}
	}

	// Token: 0x170006D4 RID: 1748
	// (get) Token: 0x06004027 RID: 16423 RVA: 0x00193A37 File Offset: 0x00191C37
	public int Count
	{
		get
		{
			return this.MemberList.Count;
		}
	}

	// Token: 0x06004028 RID: 16424 RVA: 0x00193A44 File Offset: 0x00191C44
	public void Add(EntityAlive entity)
	{
		this.MemberList.Add(entity);
		OnCompanionGroupChanged onGroupChanged = this.OnGroupChanged;
		if (onGroupChanged == null)
		{
			return;
		}
		onGroupChanged();
	}

	// Token: 0x06004029 RID: 16425 RVA: 0x00193A62 File Offset: 0x00191C62
	public void Remove(EntityAlive entity)
	{
		this.MemberList.Remove(entity);
		OnCompanionGroupChanged onGroupChanged = this.OnGroupChanged;
		if (onGroupChanged == null)
		{
			return;
		}
		onGroupChanged();
	}

	// Token: 0x0600402A RID: 16426 RVA: 0x00193A81 File Offset: 0x00191C81
	public int IndexOf(EntityAlive entity)
	{
		return this.MemberList.IndexOf(entity);
	}

	// Token: 0x04003404 RID: 13316
	public OnCompanionGroupChanged OnGroupChanged;

	// Token: 0x04003405 RID: 13317
	[PublicizedFrom(EAccessModifier.Private)]
	public List<EntityAlive> MemberList = new List<EntityAlive>();
}
