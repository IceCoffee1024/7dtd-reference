using System;
using UnityEngine;

// Token: 0x020015FB RID: 5627
public class vp_ItemIdentifier : MonoBehaviour
{
	// Token: 0x0600AF84 RID: 44932 RVA: 0x00418410 File Offset: 0x00416610
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnEnable()
	{
		vp_TargetEventReturn<vp_ItemType>.Register(base.transform, "GetItemType", new Func<vp_ItemType>(this.GetItemType));
		vp_TargetEventReturn<int>.Register(base.transform, "GetItemID", new Func<int>(this.GetItemID));
	}

	// Token: 0x0600AF85 RID: 44933 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnDisable()
	{
	}

	// Token: 0x0600AF86 RID: 44934 RVA: 0x0041844C File Offset: 0x0041664C
	public virtual vp_ItemType GetItemType()
	{
		return this.Type;
	}

	// Token: 0x0600AF87 RID: 44935 RVA: 0x00418454 File Offset: 0x00416654
	public virtual int GetItemID()
	{
		return this.ID;
	}

	// Token: 0x04008297 RID: 33431
	public vp_ItemType Type;

	// Token: 0x04008298 RID: 33432
	public int ID;
}
