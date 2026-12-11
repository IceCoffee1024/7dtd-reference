using System;
using UnityEngine.Scripting;

// Token: 0x02000302 RID: 770
[Preserve]
public class BaseResponseEntry
{
	// Token: 0x1700026F RID: 623
	// (get) Token: 0x060015D1 RID: 5585 RVA: 0x00081E3C File Offset: 0x0008003C
	// (set) Token: 0x060015D2 RID: 5586 RVA: 0x00081E44 File Offset: 0x00080044
	public string ID { get; set; }

	// Token: 0x17000270 RID: 624
	// (get) Token: 0x060015D3 RID: 5587 RVA: 0x00081E4D File Offset: 0x0008004D
	// (set) Token: 0x060015D4 RID: 5588 RVA: 0x00081E55 File Offset: 0x00080055
	public BaseResponseEntry.ResponseTypes ResponseType { get; set; }

	// Token: 0x04000EAA RID: 3754
	public string UniqueID = "";

	// Token: 0x04000EAD RID: 3757
	public DialogResponse Response;

	// Token: 0x02000303 RID: 771
	public enum ResponseTypes
	{
		// Token: 0x04000EAF RID: 3759
		Response,
		// Token: 0x04000EB0 RID: 3760
		QuestAdd
	}
}
