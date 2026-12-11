using System;
using UnityEngine.Scripting;

// Token: 0x02000304 RID: 772
[Preserve]
public class DialogResponseEntry : BaseResponseEntry
{
	// Token: 0x060015D6 RID: 5590 RVA: 0x00081E71 File Offset: 0x00080071
	public DialogResponseEntry(string _ID)
	{
		base.ID = _ID;
		base.ResponseType = BaseResponseEntry.ResponseTypes.Response;
	}
}
