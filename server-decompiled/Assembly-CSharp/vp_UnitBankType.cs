using System;
using UnityEngine;

// Token: 0x020015F2 RID: 5618
[Serializable]
public class vp_UnitBankType : vp_ItemType
{
	// Token: 0x04008272 RID: 33394
	[SerializeField]
	public vp_UnitType Unit;

	// Token: 0x04008273 RID: 33395
	[SerializeField]
	public int Capacity = 10;

	// Token: 0x04008274 RID: 33396
	[SerializeField]
	public bool Reloadable = true;

	// Token: 0x04008275 RID: 33397
	[SerializeField]
	public bool RemoveWhenDepleted;
}
