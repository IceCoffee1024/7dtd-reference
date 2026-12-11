using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000CBE RID: 3262
[Preserve]
public class VPSeat : VehiclePart
{
	// Token: 0x0600637D RID: 25469 RVA: 0x00275B80 File Offset: 0x00273D80
	public override void InitPrefabConnections()
	{
		base.InitIKTarget(AvatarIKGoal.LeftHand, null);
		base.InitIKTarget(AvatarIKGoal.RightHand, null);
		base.InitIKTarget(AvatarIKGoal.LeftFoot, null);
		base.InitIKTarget(AvatarIKGoal.RightFoot, null);
	}
}
