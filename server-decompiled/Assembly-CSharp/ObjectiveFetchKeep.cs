using System;
using UnityEngine.Scripting;

// Token: 0x020009A4 RID: 2468
[Preserve]
public class ObjectiveFetchKeep : ObjectiveFetch
{
	// Token: 0x060047DC RID: 18396 RVA: 0x001C478E File Offset: 0x001C298E
	public ObjectiveFetchKeep()
	{
		this.KeepItems = true;
	}

	// Token: 0x060047DD RID: 18397 RVA: 0x001C47A0 File Offset: 0x001C29A0
	public override BaseObjective Clone()
	{
		ObjectiveFetchKeep objectiveFetchKeep = new ObjectiveFetchKeep();
		this.CopyValues(objectiveFetchKeep);
		objectiveFetchKeep.KeepItems = this.KeepItems;
		return objectiveFetchKeep;
	}
}
