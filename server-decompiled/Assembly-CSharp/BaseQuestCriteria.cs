using System;
using UnityEngine.Scripting;

// Token: 0x02000984 RID: 2436
[Preserve]
public class BaseQuestCriteria
{
	// Token: 0x060046B0 RID: 18096 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void HandleVariables()
	{
	}

	// Token: 0x060046B1 RID: 18097 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool CheckForQuestGiver(EntityNPC entity)
	{
		return true;
	}

	// Token: 0x060046B2 RID: 18098 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool CheckForPlayer(EntityPlayer player)
	{
		return true;
	}

	// Token: 0x04003916 RID: 14614
	public string ID;

	// Token: 0x04003917 RID: 14615
	public string Value;

	// Token: 0x04003918 RID: 14616
	public QuestClass OwnerQuestClass;

	// Token: 0x04003919 RID: 14617
	public BaseQuestCriteria.CriteriaTypes CriteriaType;

	// Token: 0x02000985 RID: 2437
	public enum CriteriaTypes
	{
		// Token: 0x0400391B RID: 14619
		QuestGiver,
		// Token: 0x0400391C RID: 14620
		Player
	}
}
