using System;
using UnityEngine.Scripting;

// Token: 0x0200045D RID: 1117
[Preserve]
public class EAITaskEntry
{
	// Token: 0x060021EF RID: 8687 RVA: 0x000CD95C File Offset: 0x000CBB5C
	public EAITaskEntry(int _priority, EAIBase _action)
	{
		this.priority = _priority;
		this.action = _action;
	}

	// Token: 0x0400177E RID: 6014
	public EAIBase action;

	// Token: 0x0400177F RID: 6015
	public int priority;

	// Token: 0x04001780 RID: 6016
	public bool isExecuting;

	// Token: 0x04001781 RID: 6017
	public float executeTime;
}
