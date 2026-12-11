using System;
using System.Collections.Generic;

// Token: 0x02000988 RID: 2440
public class BaseQuestData
{
	// Token: 0x060046B8 RID: 18104 RVA: 0x001C0E94 File Offset: 0x001BF094
	public void AddSharedQuester(int _entityID)
	{
		if (!this.entityList.Contains(_entityID))
		{
			this.entityList.Add(_entityID);
			EntityPlayer entityPlayer = GameManager.Instance.World.GetEntity(_entityID) as EntityPlayer;
			if (entityPlayer != null)
			{
				this.OnAdd(entityPlayer);
			}
		}
	}

	// Token: 0x060046B9 RID: 18105 RVA: 0x001C0EDC File Offset: 0x001BF0DC
	public void RemoveSharedQuester(EntityPlayer _player)
	{
		if (this.entityList.Contains(_player.entityId))
		{
			this.entityList.Remove(_player.entityId);
		}
		if (this.entityList.Count == 0)
		{
			this.OnRemove(_player);
			this.RemoveFromDictionary();
		}
	}

	// Token: 0x060046BA RID: 18106 RVA: 0x001C0F28 File Offset: 0x001BF128
	public bool ContainsEntity(int _entityID)
	{
		return this.entityList.Contains(_entityID);
	}

	// Token: 0x060046BB RID: 18107 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void SetModifier(string _name)
	{
	}

	// Token: 0x060046BC RID: 18108 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void RemoveFromDictionary()
	{
	}

	// Token: 0x060046BD RID: 18109 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnCreated()
	{
	}

	// Token: 0x060046BE RID: 18110 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnAdd(EntityPlayer player)
	{
	}

	// Token: 0x060046BF RID: 18111 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnRemove(EntityPlayer player)
	{
	}

	// Token: 0x060046C0 RID: 18112 RVA: 0x001C0F36 File Offset: 0x001BF136
	public void Remove()
	{
		this.entityList.Clear();
		this.OnRemove(null);
	}

	// Token: 0x0400391D RID: 14621
	[PublicizedFrom(EAccessModifier.Protected)]
	public int questCode;

	// Token: 0x0400391E RID: 14622
	[PublicizedFrom(EAccessModifier.Protected)]
	public List<int> entityList = new List<int>();
}
