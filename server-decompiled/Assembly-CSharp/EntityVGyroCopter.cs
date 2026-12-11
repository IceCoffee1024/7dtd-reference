using System;
using UnityEngine.Scripting;

// Token: 0x020004F7 RID: 1271
[Preserve]
public class EntityVGyroCopter : EntityDriveable
{
	// Token: 0x0600297B RID: 10619 RVA: 0x00100010 File Offset: 0x000FE210
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void UpdateWheelsSteering()
	{
		this.wheels[0].wheelC.steerAngle = this.wheelDir;
	}
}
