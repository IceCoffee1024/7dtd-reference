using System;
using UnityEngine.Scripting;

// Token: 0x02000682 RID: 1666
[Preserve]
public class IsAlly : TargetedCompareRequirementBase
{
	// Token: 0x06003563 RID: 13667 RVA: 0x00161304 File Offset: 0x0015F504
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
		bool flag = entityPlayer.IsFriendOfLocalPlayer && !(this.target is EntityPlayerLocal);
		if (!this.invert)
		{
			return flag;
		}
		return !flag;
	}
}
