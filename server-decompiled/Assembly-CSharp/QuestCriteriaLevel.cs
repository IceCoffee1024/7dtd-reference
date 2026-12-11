using System;

// Token: 0x02000987 RID: 2439
public class QuestCriteriaLevel : BaseQuestCriteria
{
	// Token: 0x060046B6 RID: 18102 RVA: 0x001C0E60 File Offset: 0x001BF060
	public override bool CheckForPlayer(EntityPlayer player)
	{
		int num = 0;
		return int.TryParse(this.Value, out num) && player.Progression.Level >= num;
	}
}
