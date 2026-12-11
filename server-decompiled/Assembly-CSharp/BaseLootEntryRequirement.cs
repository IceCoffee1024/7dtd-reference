using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x0200062A RID: 1578
[Preserve]
public class BaseLootEntryRequirement
{
	// Token: 0x0600336F RID: 13167 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Init(XElement e)
	{
	}

	// Token: 0x06003370 RID: 13168 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool CheckRequirement(EntityPlayer player)
	{
		return true;
	}
}
