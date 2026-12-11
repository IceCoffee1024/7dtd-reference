using System;

// Token: 0x02000986 RID: 2438
public class QuestCriteriaPOIWithinDistance : BaseQuestCriteria
{
	// Token: 0x060046B4 RID: 18100 RVA: 0x001C0E38 File Offset: 0x001BF038
	public override bool CheckForQuestGiver(EntityNPC entity)
	{
		int num = 0;
		int.TryParse(this.Value, out num);
		return false;
	}
}
