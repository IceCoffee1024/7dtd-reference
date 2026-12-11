using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x020006BB RID: 1723
[Preserve]
public class InSafeZone : TargetedCompareRequirementBase
{
	// Token: 0x06003618 RID: 13848 RVA: 0x00163B98 File Offset: 0x00161D98
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		EntityPlayer entityPlayer = this.target as EntityPlayer;
		if (entityPlayer == null)
		{
			return false;
		}
		if (!this.invert)
		{
			return entityPlayer.TwitchSafe;
		}
		return !entityPlayer.TwitchSafe;
	}

	// Token: 0x06003619 RID: 13849 RVA: 0x00163BD9 File Offset: 0x00161DD9
	public override void GetInfoStrings(ref List<string> list)
	{
		list.Add(string.Format("Is {0} In Safe Zone", this.invert ? "NOT " : ""));
	}
}
