using System;
using UnityEngine;

// Token: 0x020015FC RID: 5628
[Serializable]
public class vp_ItemInstance
{
	// Token: 0x0600AF89 RID: 44937 RVA: 0x0041845C File Offset: 0x0041665C
	public vp_ItemInstance(vp_ItemType type, int id)
	{
		this.ID = id;
		this.Type = type;
	}

	// Token: 0x0600AF8A RID: 44938 RVA: 0x00418472 File Offset: 0x00416672
	public virtual void SetUniqueID()
	{
		this.ID = vp_Utility.UniqueID;
	}

	// Token: 0x04008299 RID: 33433
	[SerializeField]
	public vp_ItemType Type;

	// Token: 0x0400829A RID: 33434
	[SerializeField]
	public int ID;
}
