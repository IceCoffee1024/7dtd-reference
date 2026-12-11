using System;
using UnityEngine.Scripting;

// Token: 0x02000305 RID: 773
[Preserve]
public class DialogQuestResponseEntry : BaseResponseEntry
{
	// Token: 0x060015D7 RID: 5591 RVA: 0x00081E88 File Offset: 0x00080088
	public DialogQuestResponseEntry(string _questID, string _type, string _returnStatementID, int _listIndex, int _tier)
	{
		base.ID = _questID;
		this.ListIndex = _listIndex;
		base.ResponseType = BaseResponseEntry.ResponseTypes.QuestAdd;
		this.questType = _type;
		this.Tier = _tier;
		this.ReturnStatementID = _returnStatementID;
	}

	// Token: 0x04000EB1 RID: 3761
	public int ListIndex = -1;

	// Token: 0x04000EB2 RID: 3762
	public string ReturnStatementID = "";

	// Token: 0x04000EB3 RID: 3763
	public string questType = "";

	// Token: 0x04000EB4 RID: 3764
	public int Tier = -1;
}
